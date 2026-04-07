using System;
using Microsoft.Xna.Framework;
using NPCForge.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NPCForge.NPCs;

public sealed class DripEnemyAttackProjectileGlobal : GlobalProjectile
{
	private static bool suppressOverride;

	public override bool InstancePerEntity => false;

	public override void OnSpawn(Projectile projectile, IEntitySource source)
	{
		if (suppressOverride || Main.netMode == NetmodeID.MultiplayerClient)
			return;

		DripConfiguredEnemyNPC? enemyNpc = ResolveSourceEnemy(projectile.Center, projectile.type, source);
		if (enemyNpc == null)
			return;

		DripSavedNpcProfile? profile = enemyNpc.GetConfiguredProfile();
		if (profile == null)
			return;

		int attackIndex = DripNpcEnemyAttackCatalog.FindAttackIndexForProjectile(profile.Template, projectile.type);
		if (attackIndex < 0 || attackIndex >= profile.EnemyAttacks.Count)
			return;

		DripNpcEnemyAttackOverride attack = profile.EnemyAttacks[attackIndex];
		enemyNpc.NotifyVanillaAttackTriggered(attack);
		if (!string.IsNullOrWhiteSpace(profile.AudioSettings.AttackSoundKey))
			enemyNpc.PlayConfiguredAttackSound();
		ApplyAttackOverride(projectile, enemyNpc.NPC, attack);
	}

	private static DripConfiguredEnemyNPC? ResolveSourceEnemy(Vector2 spawnPosition, int projectileType, IEntitySource source)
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
			if (profile == null || DripNpcEnemyAttackCatalog.FindAttackIndexForProjectile(profile.Template, projectileType) < 0)
				continue;

			float distance = Vector2.Distance(npc.Center, spawnPosition);
			if (distance > bestDistance)
				continue;

			bestDistance = distance;
			bestMatch = candidate;
		}

		return bestMatch;
	}

	private static void ApplyAttackOverride(Projectile projectile, NPC sourceNpc, DripNpcEnemyAttackOverride attack)
	{
		if (!attack.UsesProjectile)
		{
			projectile.Kill();
			return;
		}

		float speed = attack.ProjectileSpeed > 0f ? attack.ProjectileSpeed : projectile.velocity.Length();
		Vector2 velocity = projectile.velocity.LengthSquared() > 0.001f
			? projectile.velocity.SafeNormalize(Vector2.UnitX * sourceNpc.direction) * speed
			: Vector2.UnitX * sourceNpc.direction * speed;

		int projectileType = attack.ProjectileType > ProjectileID.None ? attack.ProjectileType : projectile.type;
		if (projectileType != projectile.type)
		{
			suppressOverride = true;
			try
			{
				int newIndex = Projectile.NewProjectile(sourceNpc.GetSource_FromAI(), projectile.Center, velocity, projectileType, Math.Max(1, attack.Damage), projectile.knockBack);
				if (Main.projectile.IndexInRange(newIndex))
				{
					Projectile replacement = Main.projectile[newIndex];
					replacement.hostile = true;
					replacement.friendly = false;
					replacement.timeLeft = projectile.timeLeft;
					replacement.scale = MathHelper.Clamp(attack.ProjectileScale, 0.25f, 4f);
					replacement.damage = Math.Max(1, attack.Damage);
					replacement.netUpdate = true;
				}
			}
			finally
			{
				suppressOverride = false;
			}

			projectile.Kill();
			return;
		}

		projectile.velocity = velocity;
		projectile.damage = Math.Max(1, attack.Damage);
		projectile.scale = MathHelper.Clamp(attack.ProjectileScale, 0.25f, 4f);
		projectile.hostile = true;
		projectile.friendly = false;
		projectile.netUpdate = true;
	}
}
