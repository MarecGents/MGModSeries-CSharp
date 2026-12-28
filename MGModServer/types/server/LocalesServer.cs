using System.Reflection;
using _MGMod.types.models.EFT.locales;
using _MGMod.types.services;
using _MGMod.types.utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Utils.Json;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class LocalesServer(
    DatabaseServices databaseServices,
    ServerLocalisationService serverLocalisationService
    )
{
    
    private List<string> _itemDescList = new () { "Name", "ShortName", "Description" };
    private List<string> _questDescList = new () 
    {
        "name",
        "description",
        "failMessageText",
        "successMessageText",
        "acceptPlayerMessage",
        "declinePlayerMessage",
        "completePlayerMessage"
    };
    private List<string> _traderDescList = new () 
    {
        "FullName",
        "FirstName",
        "Nickname",
        "Location",
        "Description"
    };
    
    public LocaleTable GetLocales()
    {
        return databaseServices.GetLocales();
    }

    public Dictionary<string, LazyLoad<GlobalLocaleDictionary>> GetLocalesGlobal()
    {
        return GetLocales().Global;
    }
    
    public Dictionary<string, LazyLoad<Dictionary<string, string>>> GetLoadedLocales()
    {
        // 触发 EnsureLocalesLoaded()：只读加载 SPT_Data/database/locales/server/*.json
        serverLocalisationService.GetLocaleKeys();

        // LoadedLocales 定义在 AbstractLocalisationService<T> 中是 protected 属性
        var property = typeof(AbstractLocalisationService<ServerLocalisationService>)
                           .GetProperty("LoadedLocales", BindingFlags.Instance | BindingFlags.NonPublic)
                       ?? throw new InvalidOperationException(
                           "SPT 5.0 ServerLocalisationService.LoadedLocales not found");

        return (Dictionary<string, LazyLoad<Dictionary<string, string>>>?)property.GetValue(serverLocalisationService)
               ?? throw new InvalidOperationException(
                   "ServerLocalisationService.LoadedLocales is null");
    }

    /// <summary>
    /// 取指定语言的服务器端内存词典；该语言没有 server locale 时返回 null。
    /// 返回的 Dictionary 被修改后，ServerLocalisationService 后续读取会直接使用内存值。
    /// </summary>
    public Dictionary<string, string>? GetLocaleDictionary(string language)
    {
        var locales = GetLoadedLocales();
        if (!locales.TryGetValue(language, out var lazyLoad)) return null;
        return lazyLoad.Value;
    }

    public string GetLocale(string lang)
    {
        var global = GetLocalesGlobal()[lang].Value;

        if (global != null) return global[lang];
        
        return "null";
    }
    
    /// <summary>
    /// 给所有已加载语言的服务器端 locale 写入同一个 key。
    /// 用于独立存档描述，等价于原来往 30 个 server locale 文件里 TryAdd。
    /// </summary>
    public void SetAllLanguages(string key, string value)
    {
        var locales = GetLoadedLocales();
        foreach (var lazyLoad in locales.Values)
        {
            var localeData = lazyLoad.Value;
            if (localeData != null)
            {
                localeData[key] = value;
            }
            
        }
    }
    
    public string GetInfoByKey(string key, string lang = "ch")
    {
        var global = GetLocales().Global[lang].Value;
        if (global.ContainsKey(key))
        {
            return global[key];
        }
        return "";
    }
    
    public ItemsDesc GetItemInfoByLang(string id, string lang = "ch")
    {
        var global = GetLocales().Global[lang].Value;
        
        ItemsDesc itemsDesc = new()
        {
            Name = "",
            ShortName = "",
            Description = "",
        };

        foreach (var key in _itemDescList)
        {
            string keyDesc = $"{id} {key}";
            if(!global.ContainsKey(keyDesc)) continue;
            //itemsDesc[key] = global[keyDesc];
            // 通过反射给 itemsDesc 对应属性赋值
            var prop = typeof(ItemsDesc).GetProperty(key);
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(itemsDesc, global[keyDesc]);
            }
        }
        
        return itemsDesc;
    }

    public string GetTraderNicknameByLang(string id, string lang="ch")
    {
        var global = GetLocales().Global[lang].Value;

        if (global.ContainsKey($"{id} Nickname"))
        {
            return global[$"{id} Nickname"];
        }
        
        return "";                                 
    }

    public void SetInfo(GeneralInfo info)
    {
        var global = GetLocales().Global;

        foreach (var lang in global.Keys)
        {
            
            if (global.TryGetValue(lang, out var lazyLoad))
            {
                lazyLoad.AddTransformer(localeData =>
                {
                    if (!localeData.ContainsKey(info.Id)) return localeData;
                    localeData[info.Id] = info.Desc;
                    return localeData;
                });
            }
        }
    }

    /// <summary>
    /// 给所有客户端语言中已有的同名描述追加前缀；某语言缺少该 key 时直接创建。
    /// 用于子弹数据等功能：保留各语言原始描述，而不是把中文描述复制到所有语言。
    /// </summary>
    public void PrependInfo(string key, string prefix)
    {
        var global = GetLocales().Global;

        foreach (var lang in global.Keys)
        {
            if (global.TryGetValue(lang, out var lazyLoad))
            {
                lazyLoad.AddTransformer(localeData =>
                {
                    localeData.TryGetValue(key, out var original);
                    localeData[key] = prefix + original;
                    return localeData;
                });
            }
        }
    }

    public void AddInfo(GeneralInfo info)
    {
        var global = GetLocales().Global;
        
        foreach (var lang in global.Keys) 
        {
            if(global.TryGetValue(lang, out var lazyLoad))
            {
                lazyLoad.AddTransformer(localeData =>
                {
                    if (localeData.ContainsKey(info.Id)) return localeData;
                    localeData[info.Id] = info.Desc;
                    return localeData;
                });
            }
        }
    }
    
    public void AddItemInfo(ItemsInfo info)
    {
        var global = GetLocales().Global;

        foreach (var lang in global.Keys)
        {
            foreach (var desc in _itemDescList)
            {
                if (global.TryGetValue(lang, out var lazyLoad))
                {
                    lazyLoad.AddTransformer(localeData =>
                    {
                        string key = $"{info.Id} {desc}";
                        if (localeData.ContainsKey($"{info.Id} {desc}")) return localeData;
                        var prop = info.Desc.GetType().GetProperty(desc);
                        if (prop != null)
                        {
                            var value = prop.GetValue(info.Desc)?.ToString() ?? "";
                            localeData[key] = value;
                        }
                        return localeData;
                    });
                }
            }
        }
    }

    public void AddQuestInfo(QuestInfo info)
    {
        var global = GetLocales().Global;
        
        foreach(var lang  in global.Keys)
        {
            foreach (var desc in _questDescList)
            {
                if (global.TryGetValue(lang, out var lazyLoad))
                {
                    lazyLoad.AddTransformer(localeData =>
                    {
                        string key = $"{info.Id} {desc}";
                        if (localeData.ContainsKey($"{info.Id} {desc}")) return localeData;
                        var prop = info.Desc.GetType().GetProperty(desc);
                        if (prop != null)
                        {
                            var value = prop.GetValue(info.Desc)?.ToString() ?? "";
                            localeData[key] = value;
                        }
                        return localeData;
                    });
                }
            }
            if(info.Desc.other != null && info.Desc.other.Keys.Count != 0)
            {
                foreach(var key in info.Desc.other.Keys)
                {
                    if (global.TryGetValue(lang, out var lazyLoad))
                    {
                        lazyLoad.AddTransformer(localeData =>
                        {
                            if (localeData.ContainsKey(key)) return localeData;
                            localeData[key] = info.Desc.other[key];
                            return localeData;
                        });
                    }
                }
            }
        }
    }

    public void AddTraderInfo(TraderInfo info)
    {
        var global = GetLocales().Global;

        foreach (var lang in global.Keys)
        {
            foreach (var desc in _traderDescList)
            {
                if (global.TryGetValue(lang, out var lazyLoad))
                {
                    lazyLoad.AddTransformer(localeData =>
                    {
                        string key = $"{info.Id} {desc}";
                        if (localeData.ContainsKey($"{info.Id} {desc}")) return localeData;
                        var prop = info.Desc.GetType().GetProperty(desc);
                        if (prop != null)
                        {
                            var value = prop.GetValue(info.Desc)?.ToString() ?? "";
                            localeData[key] = value;
                        }
                        return localeData;
                    });
                }
            }
        }
    }
    
}
