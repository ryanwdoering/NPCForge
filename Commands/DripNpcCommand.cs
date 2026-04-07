using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using NPCForge.Core;
using NPCForge.NPCs;
using NPCForge.Systems;
using Terraria;
using Terraria.ModLoader;

namespace NPCForge.Commands;

internal sealed class DripNpcCommand : ModCommand
{
	public override string Command => "dripnpc";

	public override CommandType Type => CommandType.Chat;

	public override string Usage => "/dripnpc list | /dripnpc town | /spawn town | /dripnpc <enemy profile name> [count]";

	public override string Description => "Summons saved NPC Forge profiles for testing.";

	public override void Action(CommandCaller caller, string input, string[] args)
	{
		if (caller.Player == null || !caller.Player.active)
		{
			caller.Reply("This command can only be used in-game by a player.", Color.OrangeRed);
			return;
		}

		DripSavedNpcRuntimeSystem.ReloadProfiles();

		if (args.Length == 0)
		{
			ReplyUsage(caller);
			return;
		}

		string mode = args[0].Trim();
		if (string.Equals(mode, "list", StringComparison.OrdinalIgnoreCase))
		{
			ReplyProfileList(caller);
			return;
		}

		if (string.Equals(mode, "town", StringComparison.OrdinalIgnoreCase))
		{
			SummonTown(caller);
			return;
		}

		ParseEnemyRequest(args, out string query, out int count);
		if (string.IsNullOrWhiteSpace(query))
		{
			ReplyUsage(caller);
			return;
		}

		SummonEnemyProfile(caller, query, count);
	}

	private static void ParseEnemyRequest(string[] args, out string query, out int count)
	{
		count = 1;
		query = string.Join(" ", args).Trim();
		if (args.Length <= 1 || !int.TryParse(args[^1], out int parsedCount))
			return;

		count = Math.Clamp(parsedCount, 1, 50);
		query = string.Join(" ", args[..^1]).Trim();
	}

	private static void ReplyUsage(CommandCaller caller)
	{
		caller.Reply("Usage: /dripnpc list | /dripnpc town | /spawn town | /dripnpc <enemy profile name> [count]", Color.LightBlue);
	}

	private static void ReplyProfileList(CommandCaller caller)
	{
		IReadOnlyList<DripSavedNpcProfile> profiles = DripSavedNpcRuntimeSystem.GetProfiles();
		if (profiles.Count == 0)
		{
			caller.Reply("No saved NPC Drip profiles were found yet.", Color.Orange);
			return;
		}

		int shown = 0;
		var lines = new List<string>();
		for (int index = 0; index < profiles.Count; index++)
		{
			DripSavedNpcProfile profile = profiles[index];
			string role = profile.IsTownProfile ? "town" : "enemy";
			string active = profile.IsTownProfile && profile.TownSpawn.ActiveTownProfile ? " active" : string.Empty;
			lines.Add($"{profile.DisplayName} [{role}{active}]");
			shown++;
			if (shown >= 8)
				break;
		}

		string suffix = profiles.Count > shown ? $" (+{profiles.Count - shown} more)" : string.Empty;
		caller.Reply($"Saved profiles: {string.Join(", ", lines)}{suffix}", Color.LightBlue);
	}

	internal static void SummonTown(CommandCaller caller)
	{
		DripSavedNpcProfile? profile = DripSavedNpcRuntimeSystem.GetActiveTownProfile();
		if (profile == null)
		{
			caller.Reply("No active Guide-town profile is enabled. Save a Guide sheet and turn on Active in NPC Setup.", Color.Orange);
			return;
		}

		int npcType = DripNpcRegistrationService.TryGetRealNpcType(profile, out int registeredType)
			? registeredType
			: ModContent.NPCType<DripConfiguredTownNPC>();
		int npcIndex = NPC.NewNPC(caller.Player.GetSource_FromThis(), (int)caller.Player.Center.X, (int)caller.Player.Center.Y, npcType);
		if (!Main.npc.IndexInRange(npcIndex))
		{
			caller.Reply("Failed to summon the active town profile.", Color.OrangeRed);
			return;
		}

		Main.npc[npcIndex].localAI[3] = DripConfiguredTownNPC.PersistentSpawnFlag;
		Main.npc[npcIndex].netUpdate = true;

		caller.Reply($"Summoned active town profile \"{profile.DisplayName}\".", Color.LightGreen);
	}

	private static void SummonEnemyProfile(CommandCaller caller, string query, int count)
	{
		IReadOnlyList<DripSavedNpcProfile> profiles = DripSavedNpcRuntimeSystem.GetProfiles();
		var matches = new List<(DripSavedNpcProfile Profile, int RuntimeIndex)>();
		(DripSavedNpcProfile Profile, int RuntimeIndex)? exactMatch = null;

		for (int index = 0; index < profiles.Count; index++)
		{
			DripSavedNpcProfile profile = profiles[index];
			if (profile.IsTownProfile)
				continue;

			int runtimeIndex = index + 1;
			if (string.Equals(profile.DisplayName, query, StringComparison.OrdinalIgnoreCase)
				|| string.Equals(profile.Id, query, StringComparison.OrdinalIgnoreCase))
			{
				exactMatch = (profile, runtimeIndex);
				break;
			}

			if (profile.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase)
				|| profile.Id.Contains(query, StringComparison.OrdinalIgnoreCase))
			{
				matches.Add((profile, runtimeIndex));
			}
		}

		if (exactMatch.HasValue)
		{
			SpawnEnemyCopies(caller, exactMatch.Value.Profile, exactMatch.Value.RuntimeIndex, count);
			return;
		}

		if (matches.Count == 0)
		{
			caller.Reply($"No saved enemy profile matched \"{query}\". Use /dripnpc list to see saved names.", Color.Orange);
			return;
		}

		if (matches.Count > 1)
		{
			var names = new List<string>();
			for (int index = 0; index < matches.Count && index < 6; index++)
				names.Add(matches[index].Profile.DisplayName);

			string suffix = matches.Count > 6 ? "..." : string.Empty;
			caller.Reply($"Multiple enemy profiles matched \"{query}\": {string.Join(", ", names)}{suffix}", Color.Orange);
			return;
		}

		SpawnEnemyCopies(caller, matches[0].Profile, matches[0].RuntimeIndex, count);
	}

	private static void SpawnEnemyCopies(CommandCaller caller, DripSavedNpcProfile profile, int runtimeIndex, int count)
	{
		int spawned = 0;
		bool useRegisteredType = DripNpcRegistrationService.TryGetRealNpcType(profile, out int registeredNpcType);
		for (int index = 0; index < count; index++)
		{
			Vector2 offset = new((index - (count - 1) * 0.5f) * 36f, -12f);
			Vector2 spawnPosition = caller.Player.Center + offset;
			int npcIndex = NPC.NewNPC(
				caller.Player.GetSource_FromThis(),
				(int)spawnPosition.X,
				(int)spawnPosition.Y,
				useRegisteredType ? registeredNpcType : ModContent.NPCType<DripConfiguredEnemyNPC>());
			if (!Main.npc.IndexInRange(npcIndex))
				continue;

			if (!useRegisteredType && Main.npc[npcIndex].ModNPC is DripConfiguredEnemyNPC dripNpc)
			{
				dripNpc.ConfigureProfile(profile, runtimeIndex);
				Main.npc[npcIndex].localAI[3] = DripConfiguredEnemyNPC.PersistentSpawnFlag;
				Main.npc[npcIndex].netUpdate = true;
				spawned++;
				continue;
			}

			if (useRegisteredType)
			{
				Main.npc[npcIndex].localAI[3] = DripConfiguredEnemyNPC.PersistentSpawnFlag;
				Main.npc[npcIndex].netUpdate = true;
				spawned++;
			}
		}

		if (spawned <= 0)
		{
			caller.Reply($"Failed to summon enemy profile \"{profile.DisplayName}\".", Color.OrangeRed);
			return;
		}

		string countLabel = spawned == 1 ? "1 copy" : $"{spawned} copies";
		caller.Reply($"Summoned {countLabel} of \"{profile.DisplayName}\".", Color.LightGreen);
	}
}
