using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace NPCForge.Core;

public static class DripNpcNameService
{
	public static string EnsureUniqueDisplayName(string? requestedName, DripNpcTemplateId template, string? profileId = null)
	{
		string candidate = SanitizeName(requestedName);
		if (string.IsNullOrWhiteSpace(candidate))
			candidate = DripNpcTemplateRuntimeCatalog.Get(template).DefaultDisplayName;

		var reservedNames = GetReservedNames(profileId, template);
		if (!reservedNames.Contains(candidate))
			return candidate;

		string dripBase = $"{candidate} (Drip)";
		if (!reservedNames.Contains(dripBase))
			return dripBase;

		for (int suffix = 2; suffix < 1000; suffix++)
		{
			string uniqueCandidate = $"{candidate} (Drip {suffix})";
			if (!reservedNames.Contains(uniqueCandidate))
				return uniqueCandidate;
		}

		return $"{candidate} ({Guid.NewGuid():N})";
	}

	private static HashSet<string> GetReservedNames(string? profileId, DripNpcTemplateId template)
	{
		var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		DripSavedNpcProfile? currentProfile = null;
		foreach (DripSavedNpcProfile profile in DripSavedNpcStore.LoadProfiles())
		{
			if (!string.IsNullOrWhiteSpace(profileId) && string.Equals(profile.Id, profileId, StringComparison.Ordinal))
			{
				currentProfile = profile;
				continue;
			}

			string existingName = SanitizeName(profile.DisplayName);
			if (!string.IsNullOrWhiteSpace(existingName))
				reserved.Add(existingName);
		}

		int ignoredNpcType = 0;
		if (currentProfile != null)
			DripNpcRegistrationService.TryGetRealNpcType(currentProfile, out ignoredNpcType);

		for (int type = 1; type < NPCLoader.NPCCount; type++)
		{
			if (type == ignoredNpcType)
				continue;

			string npcName = SanitizeName(Lang.GetNPCNameValue(type));
			if (!string.IsNullOrWhiteSpace(npcName))
				reserved.Add(npcName);
		}

		return reserved;
	}

	private static string SanitizeName(string? value)
	{
		return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
	}
}
