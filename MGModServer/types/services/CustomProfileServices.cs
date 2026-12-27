using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using _MGMod.types.server;
using SPTarkov.Common.Logger;
using SPTarkov.Server.Core.Models.Eft.Profile;
using Color = Spectre.Console.Color;

namespace _MGMod.types.services;
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]

public class CustomProfileServices(
	TemplatesServer templatesServer,
	LocalesServer localesServer,
	MGUtils mGUtils
	)
{

	public void Start()
	{
		List<MGProfile> MGProfiles = mGUtils.GetJsonDataFromFile<List<MGProfile>>(Paths.ProfileJson);
		AddProfileToServer(MGProfiles);
		AddProfileToDB(MGProfiles);
        Log("已开启。", Color.Yellow);
		return;
	}

	private void AddProfileToServer(List<MGProfile> mgProfiles)
	{
		foreach (var mgProfile in mgProfiles)
		{
			string key = mgProfile.profileSides.DescriptionLocaleKey;
			if (string.IsNullOrWhiteSpace(key)) continue;

			localesServer.SetAllLanguages(key, mgProfile.description ?? string.Empty);
		}
	}

	private void AddProfileToDB(List<MGProfile> mgProfiles)
	{
		List<WeaponBuild> GunSmith = mGUtils.GetJsonDataFromFile<List<WeaponBuild>>(Paths.GunSmithJson);
		foreach (var mgProfile in mgProfiles)
		{
			Dictionary<string, WeaponBuild> weaponBuilds = new Dictionary<string, WeaponBuild>();
			foreach (var gunSmith in GunSmith)
			{
				weaponBuilds.TryAdd(gunSmith.Name, gunSmith);
			}
			mgProfile.profileSides.Bear.WeaponBuilds = weaponBuilds;
			mgProfile.profileSides.Usec.WeaponBuilds = weaponBuilds;

			mgProfile.profileSides.Bear.UserBuilds = new UserBuilds();
			mgProfile.profileSides.Bear.UserBuilds.WeaponBuilds = new List<WeaponBuild>();
			mgProfile.profileSides.Bear.UserBuilds.WeaponBuilds.AddRange(GunSmith);
			mgProfile.profileSides.Usec.UserBuilds = new UserBuilds();
			mgProfile.profileSides.Usec.UserBuilds.WeaponBuilds = new List<WeaponBuild>();
			mgProfile.profileSides.Usec.UserBuilds.WeaponBuilds.AddRange(GunSmith);
			templatesServer.AddProfile(mgProfile);
		}
	}

	private void Log(string data, Color textColor)
	{
		mGUtils.Log("独立存档", data, textColor);
	}
}
