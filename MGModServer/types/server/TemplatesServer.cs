using _MGMod.types.models.Custom;
using _MGMod.types.models.EFT.locales;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.services;
using _MGMod.types.utils;
using SPTarkov.Common.Logger;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using SPTarkov.Server.Core.Utils.Json;
using Color = Spectre.Console.Color;
using Path = System.IO.Path;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class TemplatesServer(
    SptLogger<TemplatesServer> logger,
    DatabaseServices databaseServices,
    LocalesServer localesServer,
    CustomItemService customItemService,
    MGUtils mGUtils
)
{
    public TemplateTable GetTemplates()
    {
        return databaseServices.GetTemplates();
    }

    // Item.json
    public Dictionary<MongoId, TemplateItem> GetItems()
    {
        return GetTemplates().Items;
    }

    public bool IsItemExists(string ItemId)
    {
        return GetItems().ContainsKey(ItemId);
    }

    public string FindItemParentIdById(string ItemId)
    {
        var Items = GetItems();
        if (Items.ContainsKey(ItemId))
        {
            return Items[ItemId].Parent;
        }

        return "null";
    }

    public List<string> FindItemParentsIdById(string ItemId)
    {
        var Items = GetItems();
        if (!Items.ContainsKey(ItemId)) return null; // 或返回空列表

        List<string> ParentList = new();
        string NowId = ItemId;
        // while (Items.ContainsKey(NowId))
        while (Items.TryGetValue(NowId, out var NowItem))
        {
            string Temp = NowItem.Parent;
            if (string.IsNullOrEmpty(Temp))
            {
                break;
            }

            ParentList.Add(Temp);
            NowId = Temp;
        }

        return ParentList;
    }

    public bool AddItemToDB(TemplateItem item)
    {
        var Items = GetItems();
        var flag = Items.TryAdd(item.Id, item);
        return flag;
    }

    public void AddFilters(Dictionary<string, string> _filterList)
    {
        var itemsDB = GetItems();
        List<string> filterList = new() { "StackSlots", "Slots", "Chambers", "Cartridges", "Grids" };
        foreach (var itemId in itemsDB.Keys)
        {
            var itemProp = itemsDB[itemId].Properties ?? null;
            if (itemProp == null) continue;
            var StackSlots = itemProp.StackSlots ?? null;
            var Slots = itemProp.Slots ?? null;
            var Chambers = itemProp.Chambers ?? null;
            var Cartridges = itemProp.Cartridges ?? null;
            var Grids = itemProp.Grids ?? null;
            if (StackSlots != null)
            {
                foreach (var slot in StackSlots)
                {
                    if (slot.Properties == null || slot.Properties.Filters == null ||
                        !slot.Properties.Filters.Any())
                        continue;
                    foreach (var filter in slot.Properties.Filters)
                    {
                        if (filter.Filter == null || filter.Filter.Count == 0) continue;
                        foreach (var fL in _filterList)
                        {
                            if (!filter.Filter.Contains(fL.Value) || filter.Filter.Contains(fL.Key)) continue;
                            filter.Filter.Add(fL.Key);
                        }
                    }
                }
            }

            if (Slots != null)
            {
                foreach (var slot in Slots)
                {
                    if (slot.Properties == null || slot.Properties.Filters == null ||
                        !slot.Properties.Filters.Any())
                        continue;
                    foreach (var filter in slot.Properties.Filters)
                    {
                        if (filter.Filter == null || filter.Filter.Count == 0) continue;
                        foreach (var fL in _filterList)
                        {
                            if (!filter.Filter.Contains(fL.Value) || filter.Filter.Contains(fL.Key)) continue;
                            filter.Filter.Add(fL.Key);
                        }
                    }
                }
            }

            if (Chambers != null)
            {
                foreach (var chamber in Chambers)
                {
                    if (chamber.Properties == null || chamber.Properties.Filters == null ||
                        !chamber.Properties.Filters.Any())
                        continue;
                    foreach (var filter in chamber.Properties.Filters)
                    {
                        if (filter.Filter == null || filter.Filter.Count == 0) continue;
                        foreach (var fL in _filterList)
                        {
                            if (!filter.Filter.Contains(fL.Value) || filter.Filter.Contains(fL.Key)) continue;
                            filter.Filter.Add(fL.Key);
                        }
                    }
                }
            }

            if (Cartridges != null)
            {
                foreach (var cartridge in Cartridges)
                {
                    if (cartridge.Properties == null || cartridge.Properties.Filters == null ||
                        !cartridge.Properties.Filters.Any())
                        continue;
                    foreach (var filter in cartridge.Properties.Filters)
                    {
                        if (filter.Filter == null || filter.Filter.Count == 0) continue;
                        foreach (var fL in _filterList)
                        {
                            if (!filter.Filter.Contains(fL.Value) || filter.Filter.Contains(fL.Key)) continue;
                            filter.Filter.Add(fL.Key);
                        }
                    }
                }
            }

            if (Grids != null)
            {
                foreach (var grid in Grids)
                {
                    if (grid.Properties == null || grid.Properties.Filters == null ||
                        !grid.Properties.Filters.Any())
                        continue;
                    foreach (var filter in grid.Properties.Filters)
                    {
                        if (filter.Filter == null || filter.Filter.Count == 0) continue;
                        foreach (var fL in _filterList)
                        {
                            if (!filter.Filter.Contains(fL.Value) || filter.Filter.Contains(fL.Key)) continue;
                            filter.Filter.Add(fL.Key);
                        }
                    }
                }
            }
        }
    }

    // handbook.json
    public HandbookBase GetHandbook()
    {
        return GetTemplates().Handbook;
    }

    public string FindHBItemParentId(string ItemId)
    {
        var Templates = GetTemplates();
        foreach (var item in Templates.Handbook.Items)
        {
            if (item.Id == ItemId)
            {
                return item.ParentId;
            }
        }

        return "null";
    }

    public void AddHbCategory(HandbookCategory HbCategory)
    {
        var Templates = GetTemplates();
        if (!MongoId.IsValidMongoId(HbCategory.Id)) return;

        if (HbCategory.ParentId == null)
        {
            Templates.Handbook.Categories.Add(HbCategory);
            return;
        }

        int v = 0;
        foreach (var Categories in Templates.Handbook.Categories)
        {
            if (Categories.Id == HbCategory.ParentId)
            {
                v = 1;
                break;
            }
        }

        if (v == 0) return;
        Templates.Handbook.Categories.Add(HbCategory);
    }

    // prices.json
    public Dictionary<MongoId, double> GetPrices()
    {
        return GetTemplates().Prices;
    }

    // profile.json
    public Dictionary<string, ProfileSides> GetProfiles()
    {
        return GetTemplates().Profiles;
    }

    public void AddProfile(MGProfile mGProfile)
    {
        Dictionary<string, ProfileSides> Profiles = GetProfiles();
        Profiles.TryAdd(mGProfile.profileName, mGProfile.profileSides);
    }

    public void AddTraderInitLoyaltyLevel(MongoId Id, int Level = 1)
    {
        var profiles = GetProfiles();
        foreach (var profile in profiles)
        {
            profile.Value.Bear.Trader.InitialLoyaltyLevel.TryAdd(Id, Level);
            profile.Value.Usec.Trader.InitialLoyaltyLevel.TryAdd(Id, Level);
        }
    }

    // quests.json
    public Dictionary<MongoId, Quest> GetQuests()
    {
        return GetTemplates().Quests;
    }

    public void AddCustomItem(NewItemFromCloneDetails item)
    {
        customItemService.CreateItemFromClone(item);
    }

    public void AddCustomItems(List<NewItemFromCloneDetails> itemList)
    {
        foreach (var item in itemList)
        {
            AddCustomItem(item);
        }
    }

    public void AddMGItemsToDB(MGItem item)
    {
        if (!IsItemExists(item.items.cloneId))
        {
            logger.LogWithColor($"MG独立物品id为{item.items.newId}的\"cloneId\"未能在items.json找到，无法添加到游戏中，请检查\"cloneId\"是否正确！",
                Color.Cyan);
            return;
        }

        /*
        if (FindHBItemParentId(item.items.cloneId) == "null")
        {
            logger.LogWithColor($"MG独立物品id为{item.items.newId}的\"cloneId\"未能在handbook.json中找到，无法添加到游戏中，请检查\"cloneId\"是否正确", LogTextColor.Yellow);
            return;
        }
        */
        if (!mGUtils.IsMongoId(item.items.newId))
        {
            logger.Warning(
                $"MG独立物品id为{item.items.newId}的\"newId\"不符合MongoId格式，建议修改newId，否则游戏内会报错。如果你安装了解除MongoId限制的mod，请忽视此警告消息。");
        }

        var newItemDetails = new NewItemFromCloneDetails()
        {
            NewItemName = item.description.Name,
            FleaPriceRoubles = item.price,
            HandbookParentId = item.HandbookId ?? "5b47574386f77428ca22b2f4",
            HandbookPriceRoubles = item.price,
            ItemTplToClone = item.items.cloneId,
            Locales = new Dictionary<string, LocaleDetails>()
            {
                { "ch", item.description }
            },
            NewId = item.items.newId,
            OverrideProperties = item.items._props,
            ParentId = FindItemParentIdById(item.items.cloneId),
        };
        AddCustomItem(newItemDetails); //!!!!!
        var filterList = new Dictionary<string, string>()
            { { item.items.newId, item.items.cloneId } };
        AddFilters(filterList);
    }

    public bool AddCustomTraderItemsToDB(CustomTraderItems item)
    {
        var flag = AddItemToDB(item.item);
        return flag;
    }

    public void MGmodTemplates(MGModConfig_Templates TemplatesSetting)
    {
        MGmodServers(TemplatesSetting);
        MGmodItems(TemplatesSetting);
        MGmodQuests(TemplatesSetting);
    }

    private void MGmodItems(MGModConfig_Templates TemplatesSetting)
    {
        string[] AmmoBlacklist =
        [
            "5656eb674bdc2d35148b457c",
            "5ede474b0c226a66f5402622",
            "5ede475b549eed7c6d5c18fb",
            "5ede4739e0350d05467f73e8",
            "5ede47405b097655935d7d16",
            "5ede475339ee016e8c534742",
            "5f0c892565703e5c461894e9",
            "62389aaba63f32501b1b444f",
            "62389ba9a63f32501b1b4451",
            "62389bc9423ed1685422dc57",
            "62389be94d5d474bf712e709",
            "635267f063651329f75a4ee8"
        ];
        var ContainerExpand = TemplatesSetting.ContainerExpand;
        string[] MedcParent =
        [
            "5448f39d4bdc2d0a728b4568", "5448f3a14bdc2d27728b4569", "5448f3a64bdc2d60728b456a",
            "5448f3ac4bdc2dce718b4569"
        ];
        string[] WeaponFilter = ["FirstPrimaryWeapon", "SecondPrimaryWeapon", "Holster"];
        HashSet<MongoId> ArmorVestList = new HashSet<MongoId>
            { "5448e5284bdc2dcb718b4567", "5448e54d4bdc2dcc718b4568", "57bef4c42459772e8d35a53b" };
        var ItemDB = GetItems();
        foreach (var Item in ItemDB)
        {
            string ItemId = Item.Value.Id;
            string ItemParent = Item.Value.Parent;
            var ItemProps = Item.Value.Properties;
            if (ItemParent == "") continue;
            if (ItemProps == null) continue;
            // 物品全检视 Examined
            if (TemplatesSetting.Examined)
            {
                ItemProps.ExaminedByDefault = true;
            }

            // 武器栏可放全部武器 WeaponFilter
            if (ItemId == "55d7217a4bdc2d86028b456d" && TemplatesSetting.WeaponFilter)
            {
                foreach (var item in ItemProps.Slots)
                {
                    if (WeaponFilter.Contains(item.Name))
                    {
                        item.Properties.Filters.ElementAtOrDefault(0).Filter = ["5422acb9af1c889c16000029"];
                    }
                    else if (item.Name == "Scabbard")
                    {
                        item.Properties.Filters.ElementAtOrDefault(0).Filter =
                            ["5422acb9af1c889c16000029", "5447e1d04bdc2dff2f8b4567"];
                    }
                }
            }

            // 子弹
            if (ItemParent == "5485a8684bdc2da71d8b4567")
            {
                // 功能：子弹堆叠 AmmoStack
                if (TemplatesSetting.AmmoStack != 1)
                {
                    // 功能：子弹堆叠 AmmoStack
                    ItemProps.StackMaxSize *= TemplatesSetting.AmmoStack;
                    ItemProps.Weight = 0;
                    int StackMaxRandom = ItemProps.StackMaxSize;
                    if (TemplatesSetting.AmmoStack > 5)
                    {
                        StackMaxRandom = 300;
                    }

                    if (TemplatesSetting.AmmoStack > 10)
                    {
                        StackMaxRandom = 600;
                    }

                    if (AmmoBlacklist.Contains(ItemId))
                    {
                        ItemProps.StackMinRandom = 1;
                        ItemProps.StackMaxRandom = 20;
                    }
                    else
                    {
                        ItemProps.StackMinRandom = 30;
                        ItemProps.StackMaxRandom = StackMaxRandom;
                    }
                }

                // 功能：子弹数据 AmmoInfo
                if (TemplatesSetting.AmmoInfo)
                {
                    string retStr_ammo = "<color=#00cccc><b>肉伤：" + ItemProps.Damage + "     甲伤：" +
                                         ItemProps.ArmorDamage + "     穿甲：" + ItemProps.PenetrationPower + "     穿透率：" +
                                         ItemProps.PenetrationChanceObstacle + "     跳弹率：" + ItemProps.RicochetChance +
                                         "     碎弹率：" + ItemProps.FragmentationChance + "</b></color>\r\n";
                    string newDesc = retStr_ammo + localesServer.GetInfoByKey(ItemId + " Description");
                    localesServer.SetInfo(new GeneralInfo
                    {
                        Id = ItemId + " Description",
                        Desc = newDesc,
                    });
                }
            }

            // 容器扩容 ContainerExpand
            if (ContainerExpand.ContainsKey(ItemId))
            {
                // 容器扩容
                if (ContainerExpand[ItemId].enable)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsH = ContainerExpand[ItemId].cellsH;
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsV = ContainerExpand[ItemId].cellsV;
                }

                // 容器兼容
                if (ContainerExpand[ItemId].Filter)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.Filters =
                    [
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        }
                    ];
                }

                // 无负重
                if (ContainerExpand[ItemId].Weight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 保险箱 Safes
            if (ItemParent == "5448bf274bdc2dfc2f8b456a")
            {
                // 容量格子调整为：宽6高8
                if (TemplatesSetting.Safes.SizeExpand)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsH = 6;
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsV = 8;
                }

                // 去除安全箱物品存放限制
                if (TemplatesSetting.Safes.Filter)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.Filters =
                    [
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        },
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        }
                    ];
                }

                // 安全箱重量(可以实现负重)
                if (TemplatesSetting.Safes.NoWeight)
                {
                    ItemProps.Weight = -20;
                }
            }

            // 钱堆叠 MoneyStack
            if (ItemParent == "543be5dd4bdc2deb348b4569" && TemplatesSetting.MoneyStack != 1)
            {
                // 每个堆叠最大数量
                ItemProps.StackMaxSize *= TemplatesSetting.MoneyStack;
                ItemProps.Weight = 0;
                // 每个堆叠的最小和最大随机数量(影响战局内刷到的数量)
                if (ItemId == "5449016a4bdc2d6f028b456f")
                {
                    ItemProps.StackMinRandom = 1000;
                    ItemProps.StackMaxRandom = 10000;
                }

                if (ItemId == "569668774bdc2da2298b4568")
                {
                    ItemProps.StackMinRandom = 100;
                    ItemProps.StackMaxRandom = 500;
                }

                if (ItemId == "5696686a4bdc2da3298b456a")
                {
                    ItemProps.StackMinRandom = 100;
                    ItemProps.StackMaxRandom = 500;
                }
            }

            // 背包、盲盒 Backpack
            if (ItemParent == "5448e53e4bdc2d60728b4567")
            {
                // 去除物品限制
                if (TemplatesSetting.Backpack.Filter)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.Filters =
                    [
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        }
                    ];
                }

                // 背包折叠
                if (TemplatesSetting.Backpack.SmallSize)
                {
                    ItemProps.Width = ItemProps.Width / 2;
                    ItemProps.Height = ItemProps.Height / 2;
                }

                if (TemplatesSetting.Backpack.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                // 无负重
                if (TemplatesSetting.Backpack.NoWeight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 弹挂修改 护甲修改 Armor
            if (ArmorVestList.Contains(ItemParent))
            {
                if (TemplatesSetting.Armor.Filter)
                {
                    // 去除护甲穿戴冲突
                    ItemProps.BlocksArmorVest = false;
                }

                if (TemplatesSetting.Armor.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                // 重量
                if (TemplatesSetting.Armor.NoWeight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 防护装备耐久
            if (ItemParent == "644120aa86ffbe10ee032b6f"
                || ItemParent == "65649eb40bf0ed77b8044453")
            {
                if (TemplatesSetting.EquipmentPlate.Durability != 1)
                {
                    ItemProps.Durability = ItemProps.Durability * TemplatesSetting.EquipmentPlate.Durability;
                    ItemProps.MaxDurability = ItemProps.MaxDurability * TemplatesSetting.EquipmentPlate.Durability;
                }

                if (TemplatesSetting.EquipmentPlate.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                // 重量
                if (TemplatesSetting.EquipmentPlate.NoWeight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 头盔/面罩无视野遮蔽：面罩组件可能挂在 Headwear（头盔）或 ArmoredEquipment/FaceCover（独立面罩）上，
            // 因此按组件本身判断，而不是只看某个父分类。
            if (TemplatesSetting.Helmet.FaceCover && ItemProps.FaceShieldComponent == true)
            {
                // ItemProps.FaceShieldComponent = false;
                ItemProps.FaceShieldMask = "NoMask";
            }

            // 头盔修改 Helmet
            if (ItemParent == "5a341c4086f77401f2541505")
            {
                if (TemplatesSetting.Helmet.Filter)
                {
                    // 去除耳机佩戴冲突
                    ItemProps.BlocksEarpiece = false;
                    // 去除眼睛佩戴冲突
                    ItemProps.BlocksEyewear = false;
                    // 去除面罩佩戴冲突
                    ItemProps.BlocksFaceCover = false;
                    // 去除所有冲突物品
                    ItemProps.ConflictingItems.Clear();
                }

                if (TemplatesSetting.Helmet.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                if (TemplatesSetting.Helmet.NoWeight)
                {
                    // 重量
                    ItemProps.Weight = 0;
                }
            }

            // 钥匙和卡无限使用次数 KeysDurability
            if (ItemParent == "5c164d2286f774194c5e69fa"
                || ItemParent == "5c99f98d86f7745c314214b3")
            {
                if (TemplatesSetting.KeysDurability)
                {
                    ItemProps.MaximumNumberOfUsage = 0;
                }
            }

            // 医疗物品耐久调整 MedcDurability
            if (MedcParent.Contains(ItemParent)
                && TemplatesSetting.MedcDurability != 1)
            {
                if (ItemProps.MaxHpResource == 0)
                {
                    ItemProps.MaxHpResource = 1;
                }

                ItemProps.MaxHpResource *= TemplatesSetting.MedcDurability;
                ItemProps.HpResourceRate *= TemplatesSetting.MedcDurability;
            }

            // 武器无故障 WeaponNoLost
            if (FindItemParentsIdById(ItemId).Contains("5422acb9af1c889c16000029"))
            {
                if (ItemProps.BaseMalfunctionChance > 0 && TemplatesSetting.WeaponNoLost)
                {
                    ItemProps.BaseMalfunctionChance = 0;
                    //ItemProps.AllowFeed = false;
                    ItemProps.AllowJam = false;
                    ItemProps.AllowMisfire = true;
                    ItemProps.AllowOverheat = false;
                    ItemProps.AllowSlide = false;
                }

                // 武器维修无损耗 WeaponRepairPerfect
                if (TemplatesSetting.WeaponRepairPerfect)
                {
                    ItemProps.MaxRepairDegradation = 0; //商人
                    ItemProps.MaxRepairKitDegradation = 0; //维修包
                }
                /*
                // 武器不消耗耐久
                if (TemplatesSetting.DurabilityBurnModificator)
                {
                    ItemProps.DurabilityBurnModificator = 0;
                }
                */
            }

            //弹匣容量 MagazineCapacity
            if (ItemParent == "5448bc234bdc2d3c308b4569" && ItemProps.Cartridges != null
                                                         && TemplatesSetting.MagazineCapacity != 1)
            {
                foreach (var Cartridge in ItemProps.Cartridges)
                {
                    Cartridge.MaxCount *= TemplatesSetting.MagazineCapacity;
                }
            }

            // 优化 T7、夜视仪
            if (ItemParent == "5a2c3a9486f774688b05e574"
                && TemplatesSetting.T7ThermalImaging)
            {
                // var GPNVGJson = mGUtils.GetJsonDataFromFile<TemplateItem>(Paths.GPNVGJson);
                // ItemProps = mGUtils.AssignNonNullProps(GPNVGJson.Properties, ItemProps);
                ItemProps.Intensity = 2.0;
                ItemProps.Mask = "Anvis";
                ItemProps.MaskSize = 3;
                ItemProps.NoiseIntensity = 0;
                ItemProps.NoiseScale = 0;
                ItemProps.Color = new SPTarkov.Server.Core.Models.Eft.Common.Tables.Color()
                {
                    R = 0,
                    G = 200,
                    B = 200,
                    A = 255,
                };
                ItemProps.DiffuseIntensity = 0.1;
                ItemProps.HasHinge = true;
            }

            if (ItemParent == "5d21f59b6dbe99052b54ef83"
                && TemplatesSetting.T7ThermalImaging)
            {
                // var T7Json = mGUtils.GetJsonDataFromFile<TemplateItem>(Paths.T7Json);
                // ItemProps = mGUtils.AssignNonNullProps(T7Json.Properties, ItemProps);
                ItemProps.DepthFade = 0;
                ItemProps.RoughnessCoef = 0;
                ItemProps.SpecularCoef = 1.1;
                ItemProps.MainTexColorCoef = 0.25;
                ItemProps.MinimumTemperatureValue = 0.35;
                ItemProps.RampShift = 0;
                ItemProps.HeatMin = 0.55;
                ItemProps.ColdMax = 0.462;
                ItemProps.IsNoisy = false;
                ItemProps.NoiseIntensity = 0;
                ItemProps.IsFpsStuck = false;
                ItemProps.IsGlitch = false;
                ItemProps.IsMotionBlurred = false;
                ItemProps.Mask = "Thermal";
                ItemProps.MaskSize = 3;
                ItemProps.IsPixelated = false;
                ItemProps.PixelationBlockCount = 256;
            }
        }
    }

    private void MGmodQuests(MGModConfig_Templates TemplatesSetting)
    {
        // 功能：任务免费重置 ResetFree
        if (TemplatesSetting.ResetFree)
        {
            var RQT = GetTemplates().RepeatableQuests.Templates;
            RQT.Elimination.ChangeCost[0].Count = 0;
            RQT.Completion.ChangeCost[0].Count = 0;
            RQT.Exploration.ChangeCost[0].Count = 0;
            RQT.Pickup.ChangeCost[0].Count = 0;
        }

        var Quest = GetQuests();
        foreach (var quest in Quest)
        {
            var AForFinish = quest.Value.Conditions.AvailableForFinish;
            var AForStart = quest.Value.Conditions.AvailableForStart;
            var AForFail = quest.Value.Conditions.Fail;
            
            foreach (var Finish in AForFinish)
            {
                // 功能：任务要求数量 QuestValue (default[enable=false], 1[value=1], 0.5*[value=0.5], 2*[value=2])
                if (TemplatesSetting.QuestSystem.QuestValue.enable)
                {
                    if (TemplatesSetting.QuestSystem.QuestValue.value is 1.0)
                    {
                        Finish.Value = 1;
                    }
                    else if (Finish.Value is > 0)
                    {
                        Finish.Value = Math.Ceiling(Finish.Value.Value * TemplatesSetting.QuestSystem.QuestValue.value);
                    }
                }
                
                // 功能：上交物品无需带勾 QuestItemNoNeedFindInRaid (bool)
                if (TemplatesSetting.QuestSystem.QuestItemNoNeedFindInRaid)
                {
                    if (Finish.ConditionType is "FindItem" or "HandoverItem")
                    {
                        Finish.OnlyFoundInRaid = false;
                    }
                }

                if (Finish.ConditionType != "CounterCreator") continue;
                if (Finish.Counter?.Conditions is null || Finish.Counter.Conditions.All(s => s.ConditionType != "Kills")) 
                    continue;
                // 功能：击杀无视区域限制 QuestIgnoreKillZone (bool)
                if (TemplatesSetting.QuestSystem.QuestIgnoreKillZone)
                {
                    Finish.Counter?.Conditions.RemoveAll(s => s.ConditionType is "Location" or "InZone");
                }
                // 功能：击杀无视AI种类 QuestKillIgnoreAIType (bool)
                if (TemplatesSetting.QuestSystem.QuestKillIgnoreAIType)
                {
                    foreach (var kill in Finish.Counter?.Conditions.Where(s => s.ConditionType == "Kills"))
                    {
                        kill.Target = new ListOrT<string>(null, "Any");
                        kill.SavageRole = [];
                    }
                }
            }
            
            foreach (var Start in AForStart)
            {
                // 功能：任务间冷却时长 QuestCDTime (default, 0s, 30s ,5min, 10min, half)
                if (TemplatesSetting.QuestSystem.QuestCDTime.enable)
                {
                    if (Start.AvailableAfter is not > 0) continue;
                    
                    if (TemplatesSetting.QuestSystem.QuestCDTime.value is -2)
                    {
                        Start.AvailableAfter = (int)Math.Ceiling(Start.AvailableAfter.Value * 0.5);
                    }
                    else
                    {
                        Start.AvailableAfter = TemplatesSetting.QuestSystem.QuestCDTime.value;
                    }
                }
            }
            
        }

        // 功能：3X4任务标记 Quest3X4Marker
        if (TemplatesSetting.QuestSystem.Quest3X4Marker)
        {
            Dictionary<MongoId, string> quest3X4Json =
                mGUtils.GetJsonDataFromFile<Dictionary<MongoId, string>>(Paths.Quest3X4Json);
            var globalLocale = localesServer.GetLocalesGlobal();
            foreach (var lang in globalLocale.Keys)
            {
                if (globalLocale.TryGetValue(lang, out var lazyLoad))
                {
                    lazyLoad.AddTransformer(localeData =>
                    {
                        foreach (var quest in quest3X4Json)
                        {
                            if (!localeData.TryGetValue($"{quest.Key} name", out var questName) ||
                                string.IsNullOrEmpty(questName))
                            {
                                continue;
                            }

                            string newQuestName =
                                $"{questName}<color=#ff0000><b>【Road of 3X4】</b></color>";
                            localeData[$"{quest.Key} name"] = newQuestName;
                        }

                        return localeData;
                    });
                }
            }
        }
    }

    private void MGmodServers(MGModConfig_Templates TemplatesSetting)
    {
        // 功能：PMC怒吼 PMCRoar
        if (!TemplatesSetting.PMCRoar) return;
        List<string> pmcroarFiles = mGUtils.GetFiles(BotSystemPathsType.PmcRoarPath);
        foreach (var pmcroarFile in pmcroarFiles)
        {
            string lang = mGUtils.StripExtension(pmcroarFile);
            string fileName = $"{lang}.json";

            Dictionary<string, string>? server = localesServer.GetLocaleDictionary(lang);
            if (server == null) continue;
            
            PMCRoarMessageType? pmcroar = mGUtils.GetJsonDataFromFile<PMCRoarMessageType>(new PathType
            {
                FileName = fileName,
                Path = BotSystemPathsType.PmcRoarPath
            });
            
            int ModKeyStart = 100000;
            if (pmcroar?.killer != null)
            {
                foreach (var type in pmcroar.killer.Keys)
                {
                    string responseKey = $"pmcresponse-killer_{type}_";
                    foreach (var old in server.Keys
                                 .Where(k => k.StartsWith(responseKey)
                                             && int.TryParse(k.Substring(responseKey.Length), out var n)
                                             && n >= ModKeyStart).ToList())
                        server.Remove(old);
                    var responses = pmcroar.killer[type];
                    var septs = responses.Count;
                    for (int it = 0; it < septs; it++)
                    {
                        server.TryAdd(responseKey + (ModKeyStart + it), responses[it]);
                    }
                }
            }

            if (pmcroar?.victim != null)
            {
                foreach (var type in pmcroar.victim.Keys)
                {
                    string responseKey = $"pmcresponse-victim_{type}_";
                    foreach (var old in server.Keys
                                 .Where(k => k.StartsWith(responseKey)
                                             && int.TryParse(k.Substring(responseKey.Length), out var n)
                                             && n >= ModKeyStart).ToList())
                        server.Remove(old);
                    var responses = pmcroar.victim[type];
                    var septs = responses.Count;
                    for (int it = 0; it < septs; it++)
                    {
                        server.TryAdd(responseKey + (ModKeyStart + it), responses[it]);
                    }
                }
            }

            if (pmcroar?.suffix != null)
            {
                string response_suffix_Key = $"pmcresponse-suffix_";
                foreach (var old in server.Keys
                             .Where(k => k.StartsWith(response_suffix_Key)
                                         && int.TryParse(k.Substring(response_suffix_Key.Length), out var n)
                                         && n >= ModKeyStart).ToList())
                    server.Remove(old);
                var responses_suffix = pmcroar.suffix;
                var septs_suffix = responses_suffix.Count;
                for (int it = 0; it < septs_suffix; it++)
                {
                    server.TryAdd(response_suffix_Key + (it + ModKeyStart), responses_suffix[it]);
                }
            }
            
        }
    }
}