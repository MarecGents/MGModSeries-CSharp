using _MGGTmod.types.models.Custom;
using _MGGTmod.types.models.EFT.hideout;
using _MGGTmod.types.services;
using _MGGTmod.types.utils;
using Spectre.Console;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Enums.Hideout;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace _MGGTmod.types.server;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class HideoutServer(
    DatabaseServices databaseServices,
    MGUtils  mGUtils
    )
{

    public HideoutTable GetHideout()
    {
        return databaseServices.GetHideouts();
    }

    public void AddProductionToHideout(CustomProduction production)
    {
        if (IsProductionPresent(production.Id))
        {
            mGUtils.Log("HideoutServer.AddProductionToHideout", $"id为{production.Id}的配方已存在", Color.Blue);
            return;
        }
        HideoutProduction hideoutProduction = new HideoutProduction()
        {
            Id = production.Id,
            AreaType = (HideoutAreas)production.AreaType,
            Requirements = new List<Requirement>(),
            ProductionTime = production.ProductionTime,
            EndProduct = production.TargetProductId,
            IsEncoded = false,
            Locked = false,
            NeedFuelForAllProductionTime = false,
            Continuous = false,
            Count = production.Count,
            ProductionLimitCount = 0,
            IsCodeProduction = false
        };
        hideoutProduction.Requirements.Add(new Requirement()
        {
            AreaType = production.AreaType,
            RequiredLevel = production.RequiredLevel,
            Type = "Area"
        });

        foreach (var requirement in production.RequirementList
                     .Select(x => ConvertRequirement(x.Key, x.Value))
                     .Where(r => r is not null && r.Type != "Area"))
        {
            hideoutProduction.Requirements.Add(requirement!);
        }

        var hideout = GetHideout();
        hideout.Production.Recipes?.Add(hideoutProduction);
    }
    public void AddProductionToHideouts(List<CustomProduction>  productions)
    {
        foreach (var production in productions)
        {
            AddProductionToHideout(production);
        }
    }
    public Requirement ConvertRequirement(MongoId itemId,RequirementItemProperty requirementItem)
    {
        Requirement requirement = new Requirement();
        requirement.Type = requirementItem.Type;
        switch (requirementItem.Type)
        {
            case "Resource":
            {
                requirement.TemplateId = itemId;
                requirement.Resource = requirementItem.Count;
                break;
            }
            case "Item":
            {
                requirement.TemplateId = itemId;
                requirement.Count = requirementItem.Count;
                requirement.IsEncoded = false;
                requirement.IsFunctional = false;
                requirement.IsSpawnedInSession = false;
                break;
            }
            case "Tool":
            {
                requirement.TemplateId = itemId;
                break;
            }
            case "QuestComplete":
            {
                requirement.QuestId = itemId;
                break;
            }
            case "GameVersion":
            {
                requirement.GameVersions = requirementItem.GameVersions;
                break;
            }
            default:
            {
                mGUtils.Log("HideoutServer.ConvertRequirement", $"未知需求类型：{requirementItem.Type}，已跳过转换。", Color.Yellow);
                return null;
            }
        }
        return requirement;
    }

    public bool IsProductionPresent(MongoId productionId)
    {
        var hideout = GetHideout();
        foreach (var recipe in hideout.Production.Recipes)
        {
            if (recipe.Id == productionId)
            {
                return true;
            }
        }
        return false;
    }
    
    public void SetConstructionTime(double value)
    {
        var Hideout = databaseServices.GetHideouts();
        foreach(var area in Hideout.Areas)
        {
            foreach(var n in area.Stages.Keys)
            {
                if(area.Stages[n].ConstructionTime != 0)
                {
                    area.Stages[n].ConstructionTime = value;
                }
            }
        }
    }
    public void SetProductionTime(double value)
    {
        var Hideout = databaseServices.GetHideouts();
        foreach(var product in Hideout.Production.Recipes)
        {
            if(product.ProductionTime != 0)
            {
                product.ProductionTime = value;
            }
        }
    }
    public void SetScavecaseTime(double value)
    {
        var Hideout = databaseServices.GetHideouts();
        foreach(var scavcase in Hideout.Production.ScavRecipes)
        {
            if(scavcase.ProductionTime != 0)
            {
                scavcase.ProductionTime = value;
            }
        }
    }
    public void SetUpgradeNoLimit()
    {
        var Hideout = databaseServices.GetHideouts();
        foreach(var area in Hideout.Areas)
        {
            foreach(var n in area.Stages.Keys)
            {
                area.Stages[n].Requirements.Clear();
                foreach (var improvement in area.Stages[n].Improvements)
                {
                    improvement.Requirements.Clear();
                }
            }
            area.Requirements.Clear();
        }
    }
    public void SetBonusesLevel(int value)
    {
        var multiplier = value switch
        {
            1 => 1.0,
            2 => 2.0,
            3 => 5.0,
            _ => 10.0
        };

        if (multiplier == 1.0)
        {
            return;
        }
        
        // 只放大数值型加成；解锁类、TextBonus、AdditionalSlots 等保持原值
        var numericBonusTypes = new HashSet<string>
        {
            "EnergyRegeneration",
            "HydrationRegeneration",
            "HealthRegeneration",
            "ExperienceRate",
            "QuestMoneyReward",
            "ScavCooldownTimer",
            "SkillLevelingBoost",
            "SkillGroupLevelingBoost",
            "DebuffEndDelay",
            "RagfairCommission",
            "InsuranceReturnTime",
            "FuelConsumption",
            "RepairWeaponBonus",
            "RepairArmorBonus",
            "MaximumEnergyReserve",
            "StashSize",
            "StashRows"
        };
        
        double ScaleBonus(string? type, double originalValue)
        {
            // 只放大正向增益；负向减益保持原值，避免 x5/x10 倍率反而加重惩罚。
            if (type == null || !numericBonusTypes.Contains(type) || originalValue <= 0)
            {
                return originalValue;
            }

            return originalValue * multiplier;
        }
        
        var hideout = databaseServices.GetHideouts();

        foreach (var area in hideout.Areas)
        {
            foreach (var stage in area.Stages.Values)
            {
                // 阶段本身的加成
                if (stage.Bonuses != null)
                {
                    foreach (var bonus in stage.Bonuses)
                    {
                        if (bonus.Value is not double originalValue)
                        {
                            continue;
                        }

                        var type = bonus.Type?.ToString();
                        bonus.Value = ScaleBonus(type, originalValue);
                    }
                }

                // SPT 5.0 新增：Improvements 下的加成
                if (stage.Improvements != null)
                {
                    foreach (var improvement in stage.Improvements)
                    {
                        if (improvement.Bonuses == null)
                        {
                            continue;
                        }

                        foreach (var improvementBonus in improvement.Bonuses)
                        {
                            improvementBonus.Value = ScaleBonus(
                                improvementBonus.Type,
                                improvementBonus.Value);
                        }
                    }
                }
            }
        }
    }
    public void SetNoNeedsFuel()
    {
        var Hideout = databaseServices.GetHideouts();
        foreach(var area in Hideout.Areas)
        {
            area.NeedsFuel = false;
        }
    }
    public void SetQteSucess100()
    {
        var Hideout = databaseServices.GetHideouts();
        foreach (var qte in Hideout.Qte)
        {
            foreach (var quickTimeEvents in qte.QuickTimeEvents)
            {
                quickTimeEvents.Coordinates.X = 0.5f;
                quickTimeEvents.Coordinates.Y = 0.25f;
                quickTimeEvents.SuccessCoordinates.X = 0.5f;
                quickTimeEvents.SuccessCoordinates.Y = 0.25f;
                quickTimeEvents.MovementSpeed = 1;
            }
        }
    }
    public void SetQteNoPunish()
    {
        var Hideout = databaseServices.GetHideouts();
        foreach (var qte in Hideout.Qte)
        {
            foreach (var n in qte.Results.Keys)
            {
                qte.Results[n].Energy = 0;
                qte.Results[n].Hydration = 0;
                qte.Results[QteEffectType.finishEffect].RewardEffects[0].Time = 1;
                qte.Results[QteEffectType.singleFailEffect].RewardEffects = [];
            }
        }
    }
    public void SetQteRewardMultiple(int value)
    {
        var Hideout = databaseServices.GetHideouts();
        foreach (var qte in Hideout.Qte)
        {
            foreach (var rewardEffects in qte.Results[QteEffectType.singleSuccessEffect].RewardEffects)
            {
                foreach (var levelMultiplier in rewardEffects.LevelMultipliers)
                {
                    levelMultiplier.MultiplierValue *= value;
                }
            }
        }
    }
}
