using Microsoft.Xna.Framework;
using NPCForge.Systems;
using Terraria;
using Terraria.ModLoader;

namespace NPCForge.Commands;

internal sealed class SpawnCommand : ModCommand
{
	public override string Command => "spawn";

	public override CommandType Type => CommandType.Chat;

	public override string Usage => "/spawn town";

	public override string Description => "Spawns the active NPC Forge town profile for testing.";

	public override void Action(CommandCaller caller, string input, string[] args)
	{
		if (caller.Player == null || !caller.Player.active)
		{
			caller.Reply("This command can only be used in-game by a player.", Color.OrangeRed);
			return;
		}

		if (args.Length != 1 || args[0].Trim() != "town")
		{
			caller.Reply("Usage: /spawn town", Color.LightBlue);
			return;
		}

		DripSavedNpcRuntimeSystem.ReloadProfiles();
		DripNpcCommand.SummonTown(caller);
	}
}
