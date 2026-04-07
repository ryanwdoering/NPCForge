using System;
using System.IO;
using Terraria;

namespace NPCForge.Core;

public static class NPCForgeDataPaths
{
	private const string CurrentDataDirectoryName = "NPCForge";
	private const string LegacyDataDirectoryName = "NPCDripLoader";
	private static bool migrationChecked;

	public static string DataDirectory
	{
		get
		{
			EnsureLegacyDataMigrated();
			return Path.Combine(Main.SavePath, "ModLoader", CurrentDataDirectoryName);
		}
	}

	public static string ExportDirectory => Path.Combine(DataDirectory, "Exports");

	public static string SavedNpcDirectory => Path.Combine(DataDirectory, "SavedNPCs");

	public static string ModSourceDirectory => Path.Combine(Main.SavePath, "ModSources", "NPCForge");

	public static string GeneratedTownHeadDirectory => Path.Combine(ModSourceDirectory, "GeneratedHeads");

	public static void EnsureLegacyDataMigrated()
	{
		if (migrationChecked)
			return;

		migrationChecked = true;
		string currentDataDirectory = Path.Combine(Main.SavePath, "ModLoader", CurrentDataDirectoryName);
		string legacyDataDirectory = Path.Combine(Main.SavePath, "ModLoader", LegacyDataDirectoryName);
		if (Directory.Exists(currentDataDirectory) || !Directory.Exists(legacyDataDirectory))
			return;

		try
		{
			Directory.CreateDirectory(Path.Combine(Main.SavePath, "ModLoader"));
			Directory.Move(legacyDataDirectory, currentDataDirectory);
		}
		catch (Exception exception)
		{
			NPCForge.Instance?.Logger.Warn($"Failed to migrate legacy NPC Drip Loader data from {legacyDataDirectory} to {currentDataDirectory}: {exception.Message}");
		}
	}
}
