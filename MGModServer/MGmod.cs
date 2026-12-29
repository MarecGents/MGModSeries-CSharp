using _MGMod.types.patches;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using _MGMod.types.services;
using _MGMod.types.utils;
using HarmonyLib;
using SPTarkov.Common.Logger;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Services.Commerce;

namespace _MGMod;

public record ModMetadata : IModMetadata
{
	public string ModGuid { get; init; } = "com.marecgents.tarkovmod.mgmod";
	public string Name { get; init; } = "MGMod";
	public string Author { get; init; } = "MarecGents";
    public List<string>? Contributors { get; init; } = ["MarecGents"];
	public SemanticVersioning.Version Version { get; init; } = new("1.1.7");
	public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.1");
    public bool HasPrepatcher { get; init; } = false;
	public List<string>? Incompatibilities { get; init; }
	public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/MarecGents/MG-Mod/releases/latest";
	public string License { get; init; } = "CC BY-NC-ND 4.0";
}

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class MGmod(
    SptLogger<MGmod> logger,
    ModHelper modHelper,
    ConfigSettingServices configSettingServices,
    MGUtils  mGUtils
    ) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        // var modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        // logger.LogWithColor("This is MGmod", LogTextColor.Red);
        await configSettingServices.ModSetting();
        
        // BuffPatchState 由 ConfigSettingServices 根据最终有效配置赋值：
		// BuffsWeapon = Config.Buffs.BuffsWeapon && Globals.Buffs.BuffsWeapon;
		// BuffsArmor  = Config.Buffs.BuffsArmor  && Globals.Buffs.BuffsArmor;
		var configSetting = configSettingServices.GetConfigSetting();
		var globalsSetting = configSettingServices.GetGlobalsSetting();

		if (configSetting?.Buffs != null && globalsSetting?.Buffs != null)
		{
			BuffPatchState.BuffsWeapon =
				configSetting.Buffs.BuffsWeapon && globalsSetting.Buffs.BuffsWeapon;

			BuffPatchState.BuffsArmor =
				configSetting.Buffs.BuffsArmor && globalsSetting.Buffs.BuffsArmor;
		}

		if (BuffPatchState.BuffsWeapon || BuffPatchState.BuffsArmor)
		{
			var method = AccessTools.Method(typeof(RepairService), "ShouldBuffItem");
			if (method == null)
			{
				// 可选：记录错误，避免 SPT 更新后静默失效
				return;
			}

			var harmony = new Harmony("com.marecgents.tarkovmod.mgmod.buffprogress");
			harmony.Patch(
				method,
				transpiler: new HarmonyMethod(
					typeof(RepairServiceBuffProgressPatch),
					nameof(RepairServiceBuffProgressPatch.Transpiler)));
		}
    }
}

// [Injectable(TypePriority = OnLoadOrder.Preload + 1)]
// public class PreMGmodLoad(
//     SptLogger<PreMGmodLoad> logger
//     ) : IOnLoad
// {
//     public Task OnLoadAsync(CancellationToken cancellationToken)
//     {
//         // logger.LogWithColor("This is PreMGmodLoad", zLogTextColor.Red, LogBackgroundColor.Cyan);
//         return Task.CompletedTask;
//     }
// }