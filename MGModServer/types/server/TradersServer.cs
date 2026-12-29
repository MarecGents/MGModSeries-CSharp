using _MGMod.types.models.EFT.traders;
using _MGMod.types.services;
using _MGMod.types.utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using Color = Spectre.Console.Color;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class TradersServer(
    DatabaseServices databaseServices,
    MGUtils mGUtils
    )
{
    public Dictionary<MongoId, Trader> GetTraders()
    {
        return databaseServices.GetTraders();
    }
    
    public Trader? GetTrader(MongoId traderId)
    {
        return databaseServices.GetTraders().GetTrader(traderId);
    }
    
    public bool AddAssortsToTrader(CustomItemAssorts assorts)
    {
        if (assorts is null) return false;

        var Traders = GetTraders();
        if (!Traders.ContainsKey(assorts.traderId))
        {
            assorts.traderId = SPTarkov.Server.Core.Models.Enums.Traders.THERAPIST; // 默认是Therapist
		}
        if (assorts.assort is not { Count: > 0 })
        {
            Log("Assort 为空，跳过添加。", Color.Yellow);
            return false;
        }
        var mainAssort = assorts.assort.Find(x => (x.ParentId == "hideout" && x.SlotId == "hideout"));
        if (mainAssort is null)
        {
            Log($"商人 {assorts.traderId} 的 Assort 缺少主物品(hideout/hideout)，已跳过。",
                Color.Red);
            return false;
        }
        var TraderAssort = Traders[assorts.traderId].Assort;
        TraderAssort.Items.AddRange(assorts.assort);
        var rId = mainAssort.Id;
        TraderAssort.BarterScheme[rId] = [[new BarterScheme() {
            Count = assorts.price,
            Template = assorts.currency
        }]];
        TraderAssort.LoyalLevelItems[rId] = assorts.loyal_level_items;
        return true;
    }

    private void Log(string data, Color textColor)
    {
        mGUtils.Log("TradersServer", data, textColor);
    }
}
