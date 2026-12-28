using System.Linq;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace _MGMod.types.utils;

public static class Quest3X4PrerequisiteCalculator
{
    // Collector / 收藏家
    private static readonly MongoId CollectorQuestId =
        new("5c51aac186f77432ea65c552");

    // false：只加入能贡献 TraderStanding 的任务
    // true ：再加该商人所有非剧情、非隐藏任务（找全率更高，但冗余也更多）
    private const bool IncludeAllTraderQuests = true;

    public static HashSet<MongoId> Calculate(TemplateTable templates)
    {
        var quests = templates.Quests;
        var result = new HashSet<MongoId>();
        var queue = new Queue<MongoId>();

        var variableProviders = BuildVariableProviders(templates);
        var (standingQuests, unlockQuests) = BuildTraderIndexes(templates);

        void Enqueue(MongoId id)
        {
            if (quests.ContainsKey(id) && result.Add(id))
            {
                queue.Enqueue(id);
            }
        }

        Enqueue(CollectorQuestId);

        while (queue.Count > 0)
        {
            var questId = queue.Dequeue();
            if (!quests.TryGetValue(questId, out var quest))
            {
                continue;
            }

            var start = quest.Conditions?.AvailableForStart ?? new List<QuestCondition>();
            var finish = quest.Conditions?.AvailableForFinish ?? new List<QuestCondition>();

            // 直接 Quest 条件
            foreach (var condition in start.Concat(finish))
            {
                if (condition.ConditionType != "Quest")
                {
                    continue;
                }

                foreach (var target in GetTargets(condition))
                {
                    Enqueue(target);
                }
            }

            // 起始条件中的全局变量和商人等级
            foreach (var condition in start)
            {
                if (condition.ConditionType == "GlobalVariableValue")
                {
                    foreach (var variableId in GetTargets(condition))
                    {
                        if (!variableProviders.TryGetValue(variableId, out var providers))
                        {
                            continue;
                        }

                        foreach (var providerQuestId in providers)
                        {
                            Enqueue(providerQuestId);
                        }
                    }
                }
                else if (condition.ConditionType is "TraderLoyalty" or "TraderStanding")
                {
                    foreach (var traderId in GetTargets(condition))
                    {
                        if (standingQuests.TryGetValue(traderId, out var standing))
                        {
                            foreach (var q in standing)
                            {
                                Enqueue(q);
                            }
                        }

                        if (unlockQuests.TryGetValue(traderId, out var unlocks))
                        {
                            foreach (var q in unlocks)
                            {
                                Enqueue(q);
                            }
                        }

                        if (IncludeAllTraderQuests)
                        {
                            foreach (var (otherId, otherQuest) in quests)
                            {
                                if (otherQuest.TraderId == traderId
                                    && otherQuest.IsStoryQuest != true
                                    && otherQuest.NotDisplayedQuest != true)
                                {
                                    Enqueue(otherId);
                                }
                            }
                        }
                    }
                }
            }
        }

        return result;
    }

    private static Dictionary<MongoId, HashSet<MongoId>> BuildVariableProviders(
        TemplateTable templates)
    {
        var map = new Dictionary<MongoId, HashSet<MongoId>>();

        foreach (var (groupId, group) in templates.QuestVariables)
        {
            var questIds = new HashSet<MongoId>();

            foreach (var q in group.Quests.Keys)
            {
                if (templates.Quests.ContainsKey(q))
                {
                    questIds.Add(q);
                }
            }

            foreach (var filler in group.Fillers)
            {
                foreach (var q in filler.Quests)
                {
                    if (templates.Quests.ContainsKey(q))
                    {
                        questIds.Add(q);
                    }
                }
            }

            foreach (var q in questIds)
            {
                AddTo(map, groupId, q);
            }

            // 变量组内的成员 ID 或组 ID 都可能是 GlobalVariableValue 的 target
            var members = new HashSet<MongoId>(group.Quests.Values);
            var variableGroup = templates.VariableGroups
                .FirstOrDefault(g => g.Id == group.Id);

            if (variableGroup != null)
            {
                members.UnionWith(variableGroup.Variables);
            }

            foreach (var member in members)
            {
                foreach (var q in questIds)
                {
                    AddTo(map, member, q);
                }
            }
        }

        // 直接通过 Reward.GlobalVariable 设置变量
        foreach (var (questId, quest) in templates.Quests)
        {
            foreach (var reward in GetSuccessRewards(quest))
            {
                if (reward.Type == RewardType.GlobalVariable
                    && !string.IsNullOrWhiteSpace(reward.Target)
                    && MongoId.IsValidMongoId(reward.Target))
                {
                    AddTo(map, new MongoId(reward.Target), questId);
                }
            }
        }

        return map;
    }

    private static (
        Dictionary<MongoId, HashSet<MongoId>> Standing,
        Dictionary<MongoId, HashSet<MongoId>> Unlock)
        BuildTraderIndexes(TemplateTable templates)
    {
        var standing = new Dictionary<MongoId, HashSet<MongoId>>();
        var unlock = new Dictionary<MongoId, HashSet<MongoId>>();

        foreach (var (questId, quest) in templates.Quests)
        {
            foreach (var reward in GetSuccessRewards(quest))
            {
                if (string.IsNullOrWhiteSpace(reward.Target)
                    || !MongoId.IsValidMongoId(reward.Target))
                {
                    continue;
                }

                var target = new MongoId(reward.Target);

                if (reward.Type == RewardType.TraderStanding)
                {
                    AddTo(standing, target, questId);
                }
                else if (reward.Type == RewardType.TraderUnlock
                         || reward.Type == RewardType.TraderDialogueUnlock)
                {
                    AddTo(unlock, target, questId);
                }
            }
        }

        return (standing, unlock);
    }

    private static IEnumerable<Reward> GetSuccessRewards(Quest quest)
    {
        if (quest.Rewards is null
            || !quest.Rewards.TryGetValue("Success", out var rewards)
            || rewards is null)
        {
            return Enumerable.Empty<Reward>();
        }

        return rewards;
    }

    private static IEnumerable<MongoId> GetTargets(QuestCondition condition)
    {
        if (condition.Target is null)
        {
            yield break;
        }

        if (condition.Target.IsList)
        {
            foreach (var value in condition.Target.List ?? new List<string>())
            {
                if (!string.IsNullOrWhiteSpace(value)
                    && MongoId.IsValidMongoId(value))
                {
                    yield return new MongoId(value);
                }
            }
        }
        else if (!string.IsNullOrWhiteSpace(condition.Target.Item)
                 && MongoId.IsValidMongoId(condition.Target.Item))
        {
            yield return new MongoId(condition.Target.Item);
        }
    }

    private static void AddTo(
        Dictionary<MongoId, HashSet<MongoId>> map,
        MongoId key,
        MongoId value)
    {
        if (!map.TryGetValue(key, out var set))
        {
            set = new HashSet<MongoId>();
            map[key] = set;
        }

        set.Add(value);
    }
}