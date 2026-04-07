using System;
using System.Collections.Generic;
using Terraria.ModLoader;

namespace NPCForge.Core;

public static class DripPackagedNpcSlotService
{
	public const int MaxEnemySlots = 24;
	public const int MaxTownSlots = 8;

	public static bool TryGetPackagedNpcType(DripSavedNpcProfile profile, out int npcType)
	{
		npcType = 0;
		if (profile.PackagedSlotIndex <= 0)
			return false;

		NPCForge? mod = NPCForge.Instance;
		if (mod == null)
			return false;

		string contentName = GetContentName(profile.IsTownProfile, profile.PackagedSlotIndex);
		if (string.IsNullOrWhiteSpace(contentName))
			return false;

		if (mod.TryFind<ModNPC>(contentName, out ModNPC modNpc))
		{
			npcType = modNpc.Type;
			return true;
		}

		return false;
	}

	public static bool IsPackagedSlotRegistered(DripSavedNpcProfile profile)
	{
		return TryGetPackagedNpcType(profile, out _);
	}

	public static void EnsureAssignedSlot(DripSavedNpcProfile profile)
	{
		if (profile == null)
			return;

		List<DripSavedNpcProfile> profiles = DripSavedNpcStore.LoadProfiles();
		profiles.RemoveAll(existing => string.Equals(existing.Id, profile.Id, StringComparison.Ordinal));
		profiles.Add(profile);
		NormalizeAssignedSlots(profiles);

		for (int index = 0; index < profiles.Count; index++)
		{
			if (string.Equals(profiles[index].Id, profile.Id, StringComparison.Ordinal))
			{
				profile.PackagedSlotIndex = profiles[index].PackagedSlotIndex;
				return;
			}
		}

		profile.PackagedSlotIndex = 0;
	}

	public static HashSet<string> NormalizeAssignedSlots(List<DripSavedNpcProfile> profiles)
	{
		var changed = new HashSet<string>(StringComparer.Ordinal);
		NormalizeRoleSlots(profiles, isTownProfile: false, MaxEnemySlots, changed);
		NormalizeRoleSlots(profiles, isTownProfile: true, MaxTownSlots, changed);
		return changed;
	}

	public static string GetContentName(bool isTownProfile, int slotIndex)
	{
		if (slotIndex <= 0)
			return string.Empty;

		int maxSlots = isTownProfile ? MaxTownSlots : MaxEnemySlots;
		if (slotIndex > maxSlots)
			return string.Empty;

		return isTownProfile
			? $"DripTownPackageSlot{slotIndex:00}"
			: $"DripEnemyPackageSlot{slotIndex:00}";
	}

	private static void NormalizeRoleSlots(List<DripSavedNpcProfile> profiles, bool isTownProfile, int maxSlots, HashSet<string> changed)
	{
		var matchingProfiles = new List<DripSavedNpcProfile>();
		for (int index = 0; index < profiles.Count; index++)
		{
			DripSavedNpcProfile profile = profiles[index];
			if (profile.IsTownProfile == isTownProfile)
				matchingProfiles.Add(profile);
		}

		matchingProfiles.Sort((left, right) =>
		{
			int timeComparison = left.SavedUtc.CompareTo(right.SavedUtc);
			return timeComparison != 0 ? timeComparison : string.Compare(left.Id, right.Id, StringComparison.Ordinal);
		});

		// keep slot ownership stable and boring. the gallery should feel predictable, not like it
		// is shuffling packages around every time saves reload.
		var usedSlots = new HashSet<int>();
		var unassignedProfiles = new List<DripSavedNpcProfile>();
		for (int index = 0; index < matchingProfiles.Count; index++)
		{
			DripSavedNpcProfile profile = matchingProfiles[index];
			int slotIndex = profile.PackagedSlotIndex;
			if (slotIndex <= 0 || slotIndex > maxSlots || !usedSlots.Add(slotIndex))
			{
				unassignedProfiles.Add(profile);
				continue;
			}
		}

		for (int index = 0; index < unassignedProfiles.Count; index++)
		{
			DripSavedNpcProfile profile = unassignedProfiles[index];
			int previousSlot = profile.PackagedSlotIndex;
			profile.PackagedSlotIndex = FindNextFreeSlot(usedSlots, maxSlots);
			if (profile.PackagedSlotIndex != previousSlot)
				changed.Add(profile.Id);
		}
	}

	private static int FindNextFreeSlot(HashSet<int> usedSlots, int maxSlots)
	{
		for (int slot = 1; slot <= maxSlots; slot++)
		{
			if (!usedSlots.Contains(slot))
			{
				usedSlots.Add(slot);
				return slot;
			}
		}

		return 0;
	}
}
