using _MGGTmod.types.models.EFT;
using _MGGTmod.types.models.EFT.locales;
using _MGGTmod.types.models.EFT.templetes;
using _MGGTmod.types.models.EFT.traders;
using _MGGTmod.types.models.Paths;
using _MGGTmod.types.server;
using _MGGTmod.types.utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Bundles;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using Color = Spectre.Console.Color;
using Path = System.IO.Path;

namespace _MGGTmod.types.services;
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class CustomTraderServices(
    MGUtils mGUtils,
    ImageRouter imageRouter,
    LocalesServer localesServer,
    ConfigsServer configsServer,
    TemplatesServer templatesServer,
    GlobalsServer globalsServer,
    LocationsServer locationsServer,
    TradersServer tradersServer
)
{

    public void Start()
    {
        var Bundles = AddTraders();
        AddBundles(Bundles);
    }

    public BundleManifest AddTraders()
    {
        var TradersDirectories = mGUtils.GetDirectories(Paths.Traders);
        BundleManifest Bundles = new BundleManifest
        {
            Manifest = []
        };
        CustomTraderPlugins Plugins = new CustomTraderPlugins
        {
            scope_allow_in_thermal = new List<MongoId>()
        };
        foreach (var traderPath in TradersDirectories)
        {
            var traderName = Path.GetFileName(traderPath);
            try
            {
                bool addFlag = AddTraderBaseToDB(traderPath);
                if (!addFlag) continue;
                AddImageToDB(traderPath);
                var plugin = AddTraderItemsToDB(traderPath);
                Plugins.scope_allow_in_thermal.AddRange(plugin.scope_allow_in_thermal ?? new List<MongoId>());
                AddTraderLocalesToDB(traderPath);
                AddTraderLocationToDB(traderPath);
                AddTraderTemplatesToDB(traderPath);
                AddTraderGlobalsToDB(traderPath);
                Log($"商人【{Path.GetFileName(traderPath)}】已添加。", Color.Yellow);
                BundleManifest bundles = mGUtils.GetJsonDataFromFile<BundleManifest>(new PathType
                {
                    FileName = TraderPathsType.TraderBundles,
                    Path = traderPath,
                }, false);
                if(bundles?.Manifest is {Count: >0}) Bundles.Manifest.AddRange(bundles.Manifest);
            }
            catch (Exception ex)
            {
                Log($"商人【{traderName}】加载异常，已跳过：{ex.GetType().Name}: {ex.Message}", Color.Red);
            }
        }
        UpdateCustomTraderItemsPlugins(Plugins);
        return Bundles;
    }

    public void AddBundles(BundleManifest Bundles)
    {
        BundleManifest mainBundles = mGUtils.GetJsonDataFromFile<BundleManifest>(Paths.BundlesJson)??
                                     new BundleManifest
                                     {
                                         Manifest = new ()
                                     };
        mainBundles.Manifest ??= new();
        mainBundles.Manifest.Clear();
        if (Bundles?.Manifest is { Count: > 0 })
        {
            mainBundles.Manifest.AddRange(Bundles.Manifest);
        }
        var json = mGUtils.Serialize(mainBundles);
        if (json == null) { Log("【警告】bundles.json 序列化失败，跳过写入。", Color.Cyan); return; }
        mGUtils.WriteFile(Paths.BundlesJson.FileName, json);
    }

    public bool AddTraderBaseToDB(string traderPath)
    {
        CustomTraderInfo traderInfo = mGUtils.GetJsonDataFromFile<CustomTraderInfo>(new PathType
        {
            FileName = TraderPathsType.TraderInfo,
            Path = traderPath,
        }, false);
        var returnFlag = 0;
        if (traderInfo is null)
        {
            Log($"商人{Path.GetFileName(traderPath)}不存在配置文件\"traderInfo.json\"，请检查商人文件完整性。",Color.Cyan);
            return false;
        }
        
        var Traders = tradersServer.GetTraders();
        if (Traders.ContainsKey(traderInfo._id))
        {
            Log($"商人{Path.GetFileName(traderPath)}的Id:{traderInfo._id}已存在于游戏中,请修改。",Color.Cyan);
            returnFlag = returnFlag + 1;
        }
        
        if (returnFlag != 0) return false;
        if (!MongoId.IsValidMongoId(traderInfo._id)) 
            Log($"商人{traderInfo.name}的Id:{traderInfo._id}不符合MongoId格式，请酌情修改。【如果你安装了无视MongoId限制的Mod，可忽视本条消息】",Color.Cyan);
        
        if (!traderInfo.enable) return false;

        TraderBase traderBase = mGUtils.GetJsonDataFromFile<TraderBase>(new PathType
        {
            FileName = "base.json",
            Path = Paths.TraderDB,
        });
        if (traderBase is null) return false;
        if (traderInfo.locales is null) return false;
        
        // base.json
        traderBase.Id = traderInfo._id;
        traderBase.Name = traderInfo.locales.FullName;
        traderBase.Surname = traderInfo.locales.FirstName;
        traderBase.Nickname = traderInfo.locales.Nickname;
        traderBase.Location = traderInfo.locales.Location;
        if (traderBase.Insurance is null || traderBase.Repair is null)
        {
            Log($"商人{Path.GetFileName(traderPath)}的 base.json 缺少 insurance 或 repair 节点，跳过加载。",
                Color.Red);
            return false;
        }
        traderBase.Insurance.Availability = traderInfo.insurance?.enable ?? traderBase.Insurance.Availability;
        traderBase.Insurance.MinPayment = traderInfo.insurance?.pay ?? traderBase.Insurance.MinPayment;
        traderBase.Insurance.MinReturnHour =  traderInfo.insurance?.minreturntime ?? traderBase.Insurance.MinReturnHour;
        traderBase.Insurance.MaxReturnHour = traderInfo.insurance?.maxreturntime ?? traderBase.Insurance.MaxReturnHour;
        traderBase.Insurance.MaxStorageTime = traderInfo.insurance?.storageTime ?? traderBase.Insurance.MaxStorageTime;
        traderBase.Repair.Availability = traderInfo.repair?.enable ?? traderBase.Repair.Availability;
        traderBase.Repair.CurrencyCoefficient = traderInfo.repair?.coefficient ?? traderBase.Repair.CurrencyCoefficient;
        traderBase.Repair.Quality = traderInfo.repair?.quality ?? traderBase.Repair.Quality;
        traderBase.Medic = traderInfo.medic;
        if (traderInfo.loyaltyLevels?.range is { Count: > 0 } loyaltyLevels)
        {
            traderBase.LoyaltyLevels = loyaltyLevels;
        }
        traderBase.Discount = traderInfo.discount;
        traderBase.UnlockedByDefault = traderInfo.unlockedDefault;
        
        // 收购配置（玩家出售物品给商人）：traderInfo.json 的 items_buy 未配置时给默认值
        // （覆盖商人物品类别 Vest/Armor/Stimulator/BuiltInInserts，保证护甲/弹挂甲等可出售给商人）
        traderBase.ItemsBuy = traderInfo.items_buy ?? new ItemBuyData
        {
            Category = new HashSet<MongoId>
            {
                new("5448e5284bdc2dcb718b4567"), // Vest 弹挂/胸挂
                new("5448e54d4bdc2dcc718b4568"), // Armor 护甲
                new("5448f3a64bdc2d60728b456a"), // Stimulator 针剂
                new("65649eb40bf0ed77b8044453"), // BuiltInInserts 内置插板
            },
            IdList = new HashSet<MongoId>(),
        };
        
        Trader newTrader = new Trader
        {
            Assort = new TraderAssort
            {
                Items = new(),
                BarterScheme = new(),
                LoyalLevelItems = new()
            },
            Base = traderBase,
            Dialogue = new Dictionary<string, List<string>?>
            {
                ["insuranceStart"] =[],
                ["insuranceFound"] = [],
                ["insuranceFailed"] = [],
                ["insuranceExpired"] = [],
                ["insuranceComplete"] = [],
                ["insuranceFailedLabs"] = []
                
            },
            QuestAssort = new Dictionary<string, Dictionary<MongoId, MongoId>>
            {
                ["started"] = new (){},
                ["success"] = new (){},
                ["fail"] = new (){},
            }
        };
        
        // dialogue.json
        if (traderInfo.insurance?.Message != null)
        {
            foreach (var dialogue in newTrader.Dialogue)
            {
                if (traderInfo.insurance.Message.TryGetValue(dialogue.Key, out var message))
                {
                    dialogue.Value?.AddRange(message);
                }
            }
        }
        // questassort.json  Dictionary<string, Dictionary<MongoId, MongoId>>
        Dictionary<string, Dictionary<string, string>> traderQuestAssort = mGUtils.GetJsonDataFromFile<Dictionary<string, Dictionary<string, string>>>(new PathType
        {
            FileName = "questassort.json",
            Path = Path.Combine(traderPath,TraderPathsType.TraderDataPath),
        }, false) ?? new Dictionary<string, Dictionary<string, string>>();
        // assort.json
        TraderAssortStringId traderAssortStringId = mGUtils.GetJsonDataFromFile<TraderAssortStringId>(new PathType
        {
            FileName = "assort.json",
            Path = Path.Combine(traderPath,TraderPathsType.TraderDataPath),
        }, false);
        if (traderAssortStringId?.items is { Count: > 0 })
        {
            foreach (var item in traderAssortStringId.items)
            {
                if(mGUtils.IsMongoId(item._id)) continue;
                MongoId newId = new MongoId();
                traderAssortStringId = mGUtils.ReplaceKey(traderAssortStringId, item._id, newId);
                traderQuestAssort = mGUtils.ReplaceKey(traderQuestAssort, item._id, newId);
            }
            TraderAssort traderAssort = mGUtils.Deserialize<TraderAssort>(mGUtils.Serialize(traderAssortStringId));
            if (traderAssort != null)
            {
                newTrader.Assort.Items.AddRange(traderAssort.Items);
                foreach (var item in traderAssort.BarterScheme)
                {
                    newTrader.Assort.BarterScheme.TryAdd(item.Key, item.Value);
                }
                foreach (var item in traderAssort.LoyalLevelItems)
                {
                    newTrader.Assort.LoyalLevelItems.TryAdd(item.Key, item.Value);
                }
            }

            foreach (var key in traderQuestAssort)
            {
                foreach (var key2 in key.Value)
                {
                    newTrader.QuestAssort[key.Key].TryAdd(key2.Key, key2.Value);
                }
            }
        }

        // image
        string traderImage = $"{traderInfo._id}.jpg";
        string imagePath = Path.Combine(traderPath,traderImage);
        if (mGUtils.FileExists(imagePath, false) && !string.IsNullOrEmpty(newTrader.Base.Avatar))
        {
            newTrader.Base.Avatar = newTrader.Base.Avatar.Replace("000000000000000000000000.jpg", traderImage);
            imageRouter.AddRoute(newTrader.Base.Avatar.Replace(".jpg",""), imagePath);
        }
        else Log($"{traderInfo.name}：混蛋，你把我的头像放哪了！快还给我！", Color.Cyan);

        if (!Traders.TryAdd(traderInfo._id, newTrader))
        {
            Log($"{traderInfo.name}：添加失败，发生了未知错误。", Color.Cyan);
            return false;
        }
        
        // locales
        localesServer.AddTraderInfo(new models.EFT.locales.TraderInfo
        {
            Id = traderInfo._id,
            Desc = traderInfo.locales
        });
        
        // insurance.json
        if (traderInfo.insurance?.enable is true) configsServer.AddTraderReturnChance(traderInfo._id, traderInfo.insurance.chance);
        // quest.json
        configsServer.AddRepeatableQuestTraderWhitelist(traderInfo._id, traderInfo.locales.Nickname);
        // ragfair.json
        configsServer.AddTraderRagfair(traderInfo._id);
        // traders.json
        if (traderInfo.updateTime != null)
            configsServer.SetTradersUpdateTime(traderInfo.updateTime.Min, traderInfo.updateTime.Max, traderInfo._id, traderInfo.locales.Nickname);

        templatesServer.AddTraderInitLoyaltyLevel(traderInfo._id);

        return true;
    }

    public void AddImageToDB(string traderPath)
    {
        // quests
        var questsPath =  Path.Combine(traderPath,TraderPathsType.TraderQuestImagesPath);
        if (mGUtils.DirectoryExists(questsPath,false))
        {
            var iconList = mGUtils.GetFiles(questsPath);
            foreach (var iconPath in iconList)
            {
                imageRouter.AddRoute($"/files/quest/icon/{mGUtils.StripExtension(iconPath)}", $"{Path.Combine(questsPath,iconPath)}");
            }
        }
        
    }

    public CustomTraderPlugins AddTraderItemsToDB(string traderPath)
    {
        CustomTraderPlugins plugins = new CustomTraderPlugins
        {
            scope_allow_in_thermal = new List<MongoId>()
        };
        Dictionary<string, string> filterList = new();
        string TraderItemsPath = Path.Combine(traderPath, TraderPathsType.TraderItemsPath);
        var itemList = mGUtils.GetFiles(TraderItemsPath);
        foreach (var itemFilePath in itemList)
        {
            CustomTraderItems traderItem = mGUtils.GetJsonDataFromFile<CustomTraderItems>(new()
            {
                FileName = Path.GetFileName(itemFilePath),
                Path = TraderItemsPath,
            }, false);
            if (traderItem?.item == null)
            {
                Log($"【警告】物品文件解析失败或缺少 item 节点，已跳过：{Path.GetFileName(itemFilePath)}", Color.Cyan);
                continue;
            }
            if (templatesServer.IsItemExists(traderItem.item.Id))
            {
                Log($"【警告】独立商人物品【id:{traderItem.item.Id}】已存在，请酌情修改id，本次不执行添加操作。", Color.Cyan);
                continue;
            }

            var flag = templatesServer.AddCustomTraderItemsToDB(traderItem);
            if(!flag) Log($"【警告】独立商人物品【id:{traderItem.item.Id}】添加失败，请检查物品文件是否正确。", Color.Cyan);
            else
            {
                if (!String.IsNullOrEmpty(traderItem.origin) && mGUtils.IsMongoId(traderItem.origin))
                    filterList.TryAdd(traderItem.item.Id, traderItem.origin);
                if (traderItem.plugin?.scope_allow_in_thermal is true)
                {
                    plugins.scope_allow_in_thermal.Add(traderItem.item.Id);
                }
            }
        }
        templatesServer.AddFilters(filterList);

        return plugins;
    }

    public void AddTraderLocalesToDB(string traderPath)
    {
        // itemsdescription.json
        Dictionary<MongoId, ItemsDesc> itemsDescs = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, ItemsDesc>>(new PathType
        {
            FileName = TraderPathsType.TraderItemDesc.FileName,
            Path = Path.Combine(traderPath,TraderPathsType.TraderItemDesc.Path),
        }, false) ?? new Dictionary<MongoId, ItemsDesc>();
        foreach (var item in itemsDescs)
        {
            localesServer.AddItemInfo(new ItemsInfo
            {
                Id = item.Key,
                Desc = item.Value
            });
        }
        
        // mail.json
        Dictionary<MongoId, QuestDesc> mails = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, QuestDesc>>(new PathType
        {
            FileName = TraderPathsType.TraderMail.FileName,
            Path = Path.Combine(traderPath, TraderPathsType.TraderMail.Path),
        }, false) ?? new Dictionary<MongoId, QuestDesc>();
        foreach (var quest in mails)
        {
            localesServer.AddQuestInfo(new QuestInfo
            {
                Id = quest.Key,
                Desc = quest.Value
            });
        }
    }

    public void AddTraderLocationToDB(string traderPath)
    {
        int num = locationsServer.AddLooseLoot(new PathType
        {
            FileName =  TraderPathsType.TraderLooseLoot.FileName,
            Path = Path.Combine($"./traders/{Path.GetFileName(traderPath)}",TraderPathsType.TraderLooseLoot.Path),
        });
        if (num > 0) Log($"商人{Path.GetFileName(traderPath)}已添加{num}个自定义物品刷新点",  Color.Blue);
    }

    public void AddTraderTemplatesToDB(string traderPath)
    {
        // handbook.json
        HandbookBase handbookBase = templatesServer.GetHandbook();
        List<HandbookItem> items = mGUtils.GetJsonDataFromFile<List<HandbookItem>>(new PathType
        {
            FileName = TraderPathsType.TraderHandbook.FileName,
            Path = Path.Combine(traderPath, TraderPathsType.TraderHandbook.Path),
        }, false);
        if (items is { Count: > 0 }) handbookBase.Items.AddRange(items);
        
        // quests.json
        Dictionary<MongoId, Quest> quests = templatesServer.GetQuests();
        Dictionary<MongoId, Quest> mGQuests = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, Quest>>(new PathType
        {
            FileName = TraderPathsType.TraderQuests.FileName,
            Path = Path.Combine(traderPath, TraderPathsType.TraderQuests.Path),
        }, false) ?? new Dictionary<MongoId, Quest>();
        foreach (var quest in mGQuests)
        {
            quests.TryAdd(quest.Key, quest.Value);
        }

    }

    public void AddTraderGlobalsToDB(string traderPath)
    {
        CustomGlobals mGGlobals = mGUtils.GetJsonDataFromFile<CustomGlobals>(new PathType
        {
            FileName = TraderPathsType.TraderGlobals,
            Path = traderPath,
        }, false);
        if (mGGlobals == null)
        {
            return;
        }

        GlobalTable globals = globalsServer.GetGlobals();
        
        // ItemPreset
        if (mGGlobals.ItemPresets != null)
        {
            foreach (var itemPreset in mGGlobals.ItemPresets)
            {
                globals.ItemPresets.Add(itemPreset.Key, itemPreset.Value);
            }
        }
        
        // Buffs
        if (mGGlobals.Buffs != null)
        {
            if (mGGlobals.Buffs?.Count > 0)
            {
                globalsServer.AddBuffs(mGGlobals.Buffs);
            }
        }
        
    }

    public void UpdateCustomTraderItemsPlugins(CustomTraderPlugins plugins)
    {
        List<MongoId> scope_allow_in_thermal = mGUtils.GetJsonDataFromFile<List<MongoId>>(Paths.TraderItemsSopeAllowInThermal)??
                                               new List<MongoId>();
        scope_allow_in_thermal.Clear();
        scope_allow_in_thermal.AddRange(plugins.scope_allow_in_thermal ?? new List<MongoId>());
        var json = mGUtils.Serialize(scope_allow_in_thermal);
        if (json == null) { Log("【警告】白名单序列化失败，跳过写入。", Color.Cyan); return; }
        mGUtils.WriteFile(mGUtils.PathCombine(Paths.TraderItemsSopeAllowInThermal), json);
    }

    public void Log(string data, Color textColor)
    {
        mGUtils.Log_GT("商人系统", data, textColor);
    }
}
