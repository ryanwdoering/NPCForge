using System;
using Microsoft.Xna.Framework;
using NPCForge.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NPCForge.NPCs;

public sealed class DripEnemyAttackNpcGlobal : GlobalNPC
{
	private static bool suppressOverride;

	public override bool InstancePerEntity => false;

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if (suppressOverride || Main.netMode == NetmodeID.MultiplayerClient)
			return;

		DripConfiguredEnemyNPC? enemyNpc = ResolveSourceEnemy(npc.Center, npc.type, source);
		if (enemyNpc == null)
			return;

		DripSavedNpcProfile? profile = enemyNpc.GetConfiguredProfile();
		if (profile == null)
			return;

		int attackIndex = DripNpcEnemyAttackCatalog.FindAttackIndexForSpawnedNpc(profile.Template, npc.type);
		if (attackIndex < 0 || attackIndex >= profile.EnemyAttacks.Count)
			return;

		DripNpcEnemyAttackOverride attack = profile.EnemyAttacks[attackIndex];
		enemyNpc.NotifyVanillaAttackTriggered(attack);
		if (!string.IsNullOrWhiteSpace(profile.AudioSettings.AttackSoundKey))
			enemyNpc.PlayConfiguredAttackSound();

		ApplyAttackOverride(npc, enemyNpc.NPC, attack);
	}

	private static DripConfiguredEnemyNPC? ResolveSourceEnemy(Vector2 spawnPosition, int spawnedNpcType, IEntitySource source)
	{
		if (source is EntitySource_Parent parentSource && parentSource.Entity is NPC sourceNpc && sourceNpc.ModNPC is DripConfiguredEnemyNPC directEnemy)
			return directEnemy;

		DripConfiguredEnemyNPC? bestMatch = null;
		float bestDistance = 220f;
		for (int index = 0; index < Main.maxNPCs; index++)
		{
			NPC npc = Main.npc[index];
			if (npc == null || !npc.active || npc.ModNPC is not DripConfiguredEnemyNPC candidate)
				continue;

			DripSavedNpcProfile? profile = candidate.GetConfiguredProfile();
			if (profile == null || DripNpcEnemyAttackCatalog.FindAttackIndexForSpawnedNpc(profile.Template, spawnedNpcType) < 0)
				continue;

			float distance = Vector2.Distance(npc.Center, spawnPosition);
			if (distance > bestDistance)
				continue;

			bestDistance = distance;
			bestMatch = candidate;
		}

		return bestMatch;
	}

	private static void ApplyAttackOverride(NPC attackNpc, NPC sourceNpc, DripNpcEnemyAttackOverride attack)
	{
		if (!attack.UsesProjectile)
		{
			attackNpc.active = false;
			attackNpc.netUpdate = true;
			return;
		}

		float speed = attack.ProjectileSpeed > 0f ? attack.ProjectileSpeed : attackNpc.velocity.Length();
		Vector2 velocity = attackNpc.velocity.LengthSquared() > 0.001f
			? attackNpc.velocity.SafeNormalize(Vector2.UnitX * sourceNpc.direction) * speed
			: Vector2.UnitX * sourceNpc.direction * speed;

		if (attack.ProjectileType > ProjectileID.None)
		{
			suppressOverride = true;
			try
			{
				int newIndex = Projectile.NewProjectile(sourceNpc.GetSource_FromAI(), attackNpc.Center, velocity, attack.ProjectileType, Math.Max(1, attack.Damage), 0f);
				if (Main.projectile.IndexInRange(newIndex))
				{
					Projectile replacement = Main.projectile[newIndex];
					replacement.hostile = true;
					replacement.friendly = false;
					replacement.damage = Math.Max(1, attack.Damage);
					replacement.scale = MathHelper.Clamp(attack.ProjectileScale, 0.25f, 4f);
					replacement.netUpdate = true;
				}
			}
			finally
			{
				suppressOverride = false;
			}

			attackNpc.active = false;
			attackNpc.netUpdate = true;
			return;
		}

		attackNpc.velocity = velocity;
		attackNpc.damage = Math.Max(1, attack.Damage);
		attackNpc.scale = MathHelper.Clamp(attack.ProjectileScale, 0.25f, 4f);
		attackNpc.netUpdate = true;
	}
}
