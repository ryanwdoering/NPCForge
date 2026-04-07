using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Terraria;

namespace NPCForge.Core;

public static class DripSavedNpcStore
{
	private const string ProfileFileName = "profile.json";
	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		WriteIndented = true,
		Converters =
		{
			new JsonStringEnumConverter(),
		},
	};

	public static string BaseDirectory => NPCForgeDataPaths.SavedNpcDirectory;

	public static string CreateNewProfileId()
	{
		return $"drip-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
	}

	public static void DeleteProfile(string profileId)
	{
		string directory = GetProfileDirectory(profileId);
		if (Directory.Exists(directory))
			Directory.Delete(directory, true);
	}

	public static string GetProfileDirectory(string profileId)
	{
		return Path.Combine(BaseDirectory, profileId);
	}

	public static string GetProfileFilePath(string profileId)
	{
		return Path.Combine(GetProfileDirectory(profileId), ProfileFileName);
	}

	public static string GetSheetPath(string profileId, string sheetFileName)
	{
		return Path.Combine(GetProfileDirectory(profileId), string.IsNullOrWhiteSpace(sheetFileName) ? "sheet.png" : sheetFileName);
	}

	public static string GetHeadPath(string profileId, string headFileName)
	{
		return Path.Combine(GetProfileDirectory(profileId), string.IsNullOrWhiteSpace(headFileName) ? "head.png" : headFileName);
	}

	public static string GetGeneratedTownHeadAssetRelativePath(int slotIndex)
	{
		return $"GeneratedHeads/DripTownPackageSlot{Math.Max(1, slotIndex):00}_Head";
	}

	public static string GetGeneratedTownHeadSourcePath(int slotIndex)
	{
		return Path.Combine(NPCForgeDataPaths.ModSourceDirectory, $"{GetGeneratedTownHeadAssetRelativePath(slotIndex)}.png");
	}

	public static List<DripSavedNpcProfile> LoadProfiles()
	{
		Directory.CreateDirectory(BaseDirectory);
		var profiles = new List<DripSavedNpcProfile>();

		foreach (string profileDirectory in Directory.EnumerateDirectories(BaseDirectory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
		{
			string filePath = Path.Combine(profileDirectory, ProfileFileName);
			if (!File.Exists(filePath))
				continue;

			try
			{
				string json = File.ReadAllText(filePath);
				DripSavedNpcProfile? profile = JsonSerializer.Deserialize<DripSavedNpcProfile>(json, JsonOptions);
				if (profile == null || string.IsNullOrWhiteSpace(profile.Id))
					continue;

				profile.NormalizeRuntimeIdentity();
				profiles.Add(profile);
			}
			catch (Exception exception)
			{
				NPCForge.Instance?.Logger.Warn($"Failed to load saved NPC profile from {filePath}: {exception.Message}");
			}
		}

		HashSet<string> changedProfiles = DripPackagedNpcSlotService.NormalizeAssignedSlots(profiles);
		if (changedProfiles.Count > 0)
		{
			for (int index = 0; index < profiles.Count; index++)
			{
				DripSavedNpcProfile profile = profiles[index];
				if (!changedProfiles.Contains(profile.Id))
					continue;

				string filePath = GetProfileFilePath(profile.Id);
				File.WriteAllText(filePath, JsonSerializer.Serialize(profile, JsonOptions));
			}
		}

		return profiles;
	}

	public static void SaveProfile(DripSavedNpcProfile profile)
	{
		profile.NormalizeRuntimeIdentity();
		profile.DisplayName = DripNpcNameService.EnsureUniqueDisplayName(profile.DisplayName, profile.Template, profile.Id);
		// gallery-first flow means the slot should already be chosen. keep the save path honest too
		// so a package doesn't quietly drift into a different packaged NPC.
		DripPackagedNpcSlotService.EnsureAssignedSlot(profile);

		string directory = GetProfileDirectory(profile.Id);
		Directory.CreateDirectory(directory);

		if (profile.IsTownProfile && profile.TownSpawn.ActiveTownProfile)
			ClearOtherActiveTownProfiles(profile.Id);

		string filePath = GetProfileFilePath(profile.Id);
		File.WriteAllText(filePath, JsonSerializer.Serialize(profile, JsonOptions));
	}

	private static void ClearOtherActiveTownProfiles(string activeProfileId)
	{
		List<DripSavedNpcProfile> profiles = LoadProfiles();
		for (int index = 0; index < profiles.Count; index++)
		{
			DripSavedNpcProfile profile = profiles[index];
			if (profile.Id == activeProfileId || !profile.IsTownProfile || !profile.TownSpawn.ActiveTownProfile)
				continue;

			profile.TownSpawn.ActiveTownProfile = false;
			string filePath = GetProfileFilePath(profile.Id);
			File.WriteAllText(filePath, JsonSerializer.Serialize(profile, JsonOptions));
		}
	}
}
