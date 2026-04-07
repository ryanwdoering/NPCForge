using NPCForge.Core;
using Terraria.ModLoader;

namespace NPCForge;

public sealed class NPCForge : Mod
{
	public static NPCForge? Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		NPCForgeDataPaths.EnsureLegacyDataMigrated();
	}

	public override void Unload()
	{
		DripItemCatalog.ClearCache();
		DripSoundCatalog.ClearCache();
		DripProjectileCatalog.ClearCache();
		Instance = null;
	}
}
