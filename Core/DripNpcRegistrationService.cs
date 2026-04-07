namespace NPCForge.Core;

public static class DripNpcRegistrationService
{
	public static bool TryGetRealNpcType(DripSavedNpcProfile profile, out int npcType)
	{
		return DripPackagedNpcSlotService.TryGetPackagedNpcType(profile, out npcType);
	}

	public static bool IsRealNpcRegistered(DripSavedNpcProfile profile)
	{
		return TryGetRealNpcType(profile, out _);
	}
}
