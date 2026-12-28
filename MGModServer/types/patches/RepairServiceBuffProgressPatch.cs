using HarmonyLib;
using System.Linq;
using System.Reflection.Emit;
using SPTarkov.Server.Core.Services.Commerce;

namespace _MGMod.types.patches;

public static class BuffPatchState
{
    public static bool BuffsWeapon;
    public static bool BuffsArmor;
}


[HarmonyPatch(typeof(RepairService), "ShouldBuffItem")]
public static class RepairServiceBuffProgressPatch
{
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.ToList();
        int thresholdIndex = 0;

        for (int i = 0; i < codes.Count - 1; i++)
        {
            var instruction = codes[i];

            // SPT 5.0 ShouldBuffItem 实际生成的是：
            // ldc.i4 1000
            // conv.r8
            // 而不是 ldc.r8 1000.0
            if (instruction.opcode == OpCodes.Ldc_I4
                && instruction.operand is int value
                && value == 1000
                && codes[i + 1].opcode == OpCodes.Conv_R8)
            {
                // 第 1 个 1000 -> WeaponTreatment
                // 第 2 个 1000 -> LightVests / HeavyVests
                if ((thresholdIndex == 0 && BuffPatchState.BuffsWeapon)
                    || (thresholdIndex == 1 && BuffPatchState.BuffsArmor))
                {
                    // ldc.i4 -1 + conv.r8 => -1.0
                    // Progress < -1.0 对正常技能进度永远为 false
                    instruction.operand = -1;
                }

                thresholdIndex++;
            }
        }

        return codes;
    }
}