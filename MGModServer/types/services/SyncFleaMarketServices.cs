using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using System.Net;
using System.Text.Json;

using _MGMod.types.models.Paths;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.server;
using _MGMod.types.utils;
using Spectre.Console;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class SyncFleaMarketServices(
    MGUtils mGUtils,
    TemplatesServer templatesServer,
    ConfigsServer  configsServer
    )
{
    private PriceType? priceJson;


    public async Task Start()
    {
        configsServer.ApplyBaseFleaPrices();
        await Init();
    }

    public async Task Init()
    {
        if (!mGUtils.FileExists(Path.Combine(Paths.PriceJson.Path, Paths.PriceJson.FileName)))
        {
            DateTime date = (DateTime.Now).AddDays(-4);
            priceJson = new PriceType { date = [date.Year, date.Month, date.Day], prices = templatesServer.GetPrices() };
        }
        else
        {
            priceJson = mGUtils.GetJsonDataFromFile<PriceType>(Paths.PriceJson);
        }

        if (priceJson == null) return;

        DateTime nowDate = new DateTime(priceJson.date[0], priceJson.date[1], priceJson.date[2]);
        TimeSpan diff = DateTime.Now - nowDate;
        if (diff.TotalDays < 3)
        {
            LoadPrice();
        }
        else
        {
            Log("同步数据与当前日期差距过大，正在重新同步。", Color.Cyan);
            await GetPrices();
            if (priceJson != null) LoadPrice();
        }
    }

    /// <summary>
    /// 多级回退获取价格数据：
    /// ① jsDelivr CDN（中国大陆友好）→ ② raw.githubusercontent.com（官方源）→ ③ 使用本地缓存
    /// </summary>
    private async Task GetPrices()
    {
        string[] urls = GetPriceUrls();

        foreach (var url in urls)
        {
            if (await TryFetchPriceFromUrl(url)) return;
        }

        Log("所有外部源均不可用，已保留本地缓存数据。", Color.Cyan);
    }

    private string[] GetPriceUrls()
    {
        return
        [
            "https://cdn.jsdelivr.net/gh/MarecGents/MG-FleaMarket@main/res/price.json",
            "https://raw.githubusercontent.com/MarecGents/MG-FleaMarket/main/res/price.json"
        ];
    }

    private async Task<bool> TryFetchPriceFromUrl(string url)
    {
        try
        {
            using var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                AllowAutoRedirect = true
            };
            using var client = new HttpClient(handler);

            client.DefaultRequestHeaders.UserAgent.TryParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36"
            );
            client.Timeout = TimeSpan.FromSeconds(30);

            using var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                Log($"从 [{url}] 返回 HTTP {(int)response.StatusCode}", Color.Yellow);
                return false;
            }

            string json = await response.Content.ReadAsStringAsync();

            // 手动解析 JSON，跳过非 MongoId 的键（如 "customdogtags12345678910"）
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var date = new List<int>();
            foreach (var d in root.GetProperty("date").EnumerateArray())
                date.Add(d.GetInt32());

            var prices = new Dictionary<MongoId, double>();
            foreach (var item in root.GetProperty("prices").EnumerateObject())
            {
                if (MongoId.IsValidMongoId(item.Name))
                    prices[item.Name] = item.Value.GetDouble();
            }

            var fetched = new PriceType { date = date, prices = prices };
            if (fetched == null)
            {
                Log($"从 [{url}] 获取数据格式异常。", Color.Yellow);
                return false;
            }

            priceJson = fetched;
            SavePrice();
            Log($"已从 CDN 同步最新价格数据。", Color.Green);
            return true;
        }
        catch (Exception ex)
        {
            string detail = ex.InnerException != null
                ? $"{ex.Message} → {ex.InnerException.Message}"
                : ex.Message;
            Log($"从 [{url}] 获取失败: {detail}", Color.Yellow);
            return false;
        }
    }
    private void SavePrice()
    {
        if (priceJson == null) return;
        mGUtils.WriteFile(Path.Combine(Paths.PriceJson.Path, Paths.PriceJson.FileName), mGUtils.Serialize(priceJson));
    }

    private void LoadPrice()
    { 
        if (priceJson == null) return;
        var prices = templatesServer.GetPrices();
        // foreach (var id in prices.Keys)
        // {
        //     if (priceJson.prices.TryGetValue(id, out var price))
        //     {
        //         prices[id] = price;
        //     }
        // }
        foreach (var (id, price) in priceJson.prices)
        {
            if (price <= 0) continue;   // 跳过 0 价
            prices[id] = price;         // 已有覆盖，缺失补充
        }

        Log($"已同步至日期 {priceJson.date[0]}年{priceJson.date[1]}月{priceJson.date[2]}日。", Color.Yellow);
    }
    
    private void Log(string data, Color textColor)
    {
        mGUtils.Log("实时跳蚤", data, textColor);
    }
}
