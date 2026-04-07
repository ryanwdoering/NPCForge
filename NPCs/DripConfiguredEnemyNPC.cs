using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.Rendering;
using NPCForge.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NPCForge.NPCs;

public class DripConfiguredEnemyNPC : ModNPC
{
	private const int DeathAnimationDuration = 20;
	private const int PersistentEnemyTimeLeft = 7200;
	private const int NearbyEnemyTimeLeft = 1800;
	private const int MidrangeEnemyTimeLeft = 900;
	private const int RemoteEnemyTimeLeft = 300;
	internal const float PersistentSpawnFlag = 1f;
	private int attackVisualTimer;
	private int casterTeleportCooldown;
	private int deathAnimationTimer;
	private int extraAttackCooldown;
	private int lastAppliedVanillaNpcId;
	private string profileId = string.Empty;
	private bool finalizingDeath;

	protected virtual int FixedPackagedSlotIndex => 0;

	private bool UsesPackagedSlot => FixedPackagedSlotIndex > 0;

	public override string Texture => $"Terraria/Images/NPC_{NPCID.Zombie}";

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[Type] = 1;
		NPCID.Sets.TrailCacheLength[Type] = 0;
		NPCID.Sets.TrailingMode[Type] = 0;
		NPCID.Sets.DoesntDespawnToInactivityAndCountsNPCSlots[Type] = true;
	}

	public override void SetDefaults()
	{
		NPC.width = 18;
		NPC.height = 40;
		NPC.damage = 18;
		NPC.defense = 8;
		NPC.lifeMax = 120;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		NPC.value = 180f;
		NPC.knockBackResist = 0.3f;
		NPC.aiStyle = NPCAIStyleID.Fighter;
		NPC.npcSlots = 1f;
		NPC.noGravity = false;
		NPC.noTileCollide = false;
		NPC.lavaImmune = false;
		AIType = NPCID.Zombie;
		lastAppliedVanillaNpcId = 0;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		if (UsesPackagedSlot)
			return DripSavedNpcRuntimeSystem.GetEnemySpawnWeight(spawnInfo.Player, spawnInfo.Player.Center, GetProfile());

		return DripSavedNpcRuntimeSystem.GetRuntimeEnemySpawnWeight(spawnInfo.Player, spawnInfo.Player.Center);
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;

			if (UsesPackagedSlot)
			{
				profileId = string.Empty;
				lastAppliedVanillaNpcId = 0;
				casterTeleportCooldown = Main.rand.Next(120, 181);
				EnsureProfileApplied();
				NPC.TargetClosest(faceTarget: true);
				NPC.netUpdate = true;
			PlayConfiguredSound(GetProfile(), DripAudioTrigger.Spawn);
			return;
		}

			Player closestPlayer = DripSavedNpcRuntimeSystem.FindClosestPlayer(NPC.Center);
			int runtimeIndex = DripSavedNpcRuntimeSystem.ChooseEnemyProfileIndex(closestPlayer, NPC.Center, Main.rand);
			NPC.ai[0] = runtimeIndex;
			profileId = DripSavedNpcRuntimeSystem.GetProfileByRuntimeIndex(runtimeIndex)?.Id ?? string.Empty;
			casterTeleportCooldown = Main.rand.Next(120, 181);
			PlayConfiguredSound(GetProfile(), DripAudioTrigger.Spawn);
			NPC.netUpdate = true;
		}

	public override bool PreAI()
	{
		EnsureProfileApplied();

		DripSavedNpcProfile? profile = GetProfile();
		if (profile != null && Main.netMode != NetmodeID.MultiplayerClient)
			RefreshDespawnTimer(profile);

		if (profile != null && DripSavedNpcRuntimeSystem.ShouldSuppressInheritedTrails(profile))
			CollapseInheritedTrailState();

		if (deathAnimationTimer > 0)
		{
			UpdateDeathAnimation();
			return false;
		}

		if (attackVisualTimer > 0)
			attackVisualTimer--;

		return true;
	}

	public override void AI()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		if (Main.player.IndexInRange(NPC.target))
			DripSavedNpcRuntimeSystem.UpdateHumanoidFacing(NPC, Main.player[NPC.target]);
		else
			DripSavedNpcRuntimeSystem.UpdateHumanoidFacing(NPC);

		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;

		RunCasterTeleportLogic(profile);
		RunVisualAttackLogic(profile);
	}

	public override void FindFrame(int frameHeight)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
		{
			NPC.frame.Y = 0;
			return;
		}

		if (deathAnimationTimer > 0)
		{
			UpdateDeathFrame(profile);
			return;
		}

		bool moving = DripSavedNpcRuntimeSystem.IsVisuallyMoving(NPC, profile);
		bool attacking = attackVisualTimer > 0;
		DripSavedNpcRuntimeSystem.UpdateAnimatedFrame(NPC, profile, moving, attacking);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile != null)
			DripSavedNpcRuntimeSystem.DrawProfile(spriteBatch, NPC, profile, screenPos, drawColor);

		return false;
	}

	public override void ModifyTypeName(ref string typeName)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile != null)
			typeName = profile.DisplayName;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(profileId ?? string.Empty);
		writer.Write((short)attackVisualTimer);
		writer.Write((short)casterTeleportCooldown);
		writer.Write((short)extraAttackCooldown);
		writer.Write((short)deathAnimationTimer);
		writer.Write(finalizingDeath);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		profileId = reader.ReadString();
		attackVisualTimer = reader.ReadInt16();
		casterTeleportCooldown = reader.ReadInt16();
		extraAttackCooldown = reader.ReadInt16();
		deathAnimationTimer = reader.ReadInt16();
		finalizingDeath = reader.ReadBoolean();
	}

	public override void SaveData(TagCompound tag)
	{
		if (!string.IsNullOrWhiteSpace(profileId))
			tag["ProfileId"] = profileId;
	}

	public override void LoadData(TagCompound tag)
	{
		profileId = tag.GetString("ProfileId");
	}

	public override bool CheckDead()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null || finalizingDeath || deathAnimationTimer > 0)
			return true;

		deathAnimationTimer = DeathAnimationDuration;
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		NPC.chaseable = false;
		NPC.netUpdate = true;
		return false;
	}

	public override void HitEffect(NPC.HitInfo hit)
	{
		if (Main.dedServ)
			return;

		int dustCount = NPC.life <= 0 || deathAnimationTimer > 0 ? 12 : 4;
		for (int index = 0; index < dustCount; index++)
		{
			Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Smoke, NPC.velocity.X * 0.2f, NPC.velocity.Y * 0.2f);
			dust.scale = NPC.life <= 0 || deathAnimationTimer > 0 ? 1.2f : 0.9f;
		}
	}

	public override void OnKill()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null || Main.netMode == NetmodeID.MultiplayerClient)
			return;

		SpawnConfiguredDrops(profile);
	}

	public void ConfigureProfile(DripSavedNpcProfile profile, int runtimeIndex)
	{
		if (profile == null)
			return;

		NPC.ai[0] = runtimeIndex;
		profileId = profile.Id;
		lastAppliedVanillaNpcId = 0;
		casterTeleportCooldown = Main.rand.Next(120, 181);
		EnsureProfileApplied();
		NPC.TargetClosest(faceTarget: true);
		NPC.netUpdate = true;
	}

	private DripSavedNpcProfile? GetProfile()
	{
		if (UsesPackagedSlot)
			return DripSavedNpcRuntimeSystem.GetEnemyProfileByPackagedSlot(FixedPackagedSlotIndex);

		return DripSavedNpcRuntimeSystem.ResolveProfile(profileId, (int)NPC.ai[0]);
	}

	private void EnsureProfileApplied()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		profileId = profile.Id;
		int vanillaNpcId = GetEffectiveEnemyNpcId(profile);
		if (lastAppliedVanillaNpcId != vanillaNpcId)
		{
			NPC.CloneDefaults(vanillaNpcId);
			AIType = vanillaNpcId;
			lastAppliedVanillaNpcId = vanillaNpcId;
		}

		NPC.townNPC = false;
		NPC.friendly = false;
		NPC.type = Type;
		NPC.width = Math.Max(12, profile.RuntimeDefaults.Width);
		NPC.height = Math.Max(24, profile.RuntimeDefaults.Height);
		NPC.npcSlots = Math.Clamp(profile.RuntimeDefaults.NpcSlots, 0.5f, 4f);
		NPC.scale = Math.Clamp(profile.RuntimeDefaults.SpriteScale, 0.5f, 2.5f);
		NPC.noGravity = profile.RuntimeDefaults.NoGravity;
		NPC.noTileCollide = profile.RuntimeDefaults.NoTileCollide;
		NPC.lavaImmune = profile.RuntimeDefaults.LavaImmune;
		NPC.lifeMax = Math.Max(5, profile.MaxLife);
		if (deathAnimationTimer <= 0)
		{
			NPC.life = Math.Min(NPC.life, NPC.lifeMax);
			if (NPC.life <= 0)
				NPC.life = NPC.lifeMax;
		}

		NPC.damage = Math.Max(0, profile.Damage);
		NPC.defense = Math.Max(0, profile.Defense);
		NPC.knockBackResist = Math.Clamp(profile.KnockBackResist, 0f, 1f);
		NPC.value = Math.Max(0, profile.LootSettings.Money > 0 ? profile.LootSettings.Money : profile.Value);
		NPC.HitSound = DripSoundCatalog.GetSoundStyle(profile.AudioSettings.HitSoundKey) ?? SoundID.NPCHit1;
		NPC.DeathSound = DripSoundCatalog.GetSoundStyle(profile.AudioSettings.DeathSoundKey) ?? SoundID.NPCDeath1;
		DripSavedNpcRuntimeSystem.UpdateHumanoidFacing(NPC, Main.player.IndexInRange(NPC.target) ? Main.player[NPC.target] : null);
		DripSavedNpcRuntimeSystem.ApplyFrameRect(NPC, profile);
	}

	internal DripSavedNpcProfile? GetConfiguredProfile()
	{
		return GetProfile();
	}

	internal string GetConfiguredProfileId()
	{
		return GetProfile()?.Id ?? profileId;
	}

	internal void ForceProfileRefresh()
	{
		lastAppliedVanillaNpcId = 0;
		attackVisualTimer = 0;
		casterTeleportCooldown = Main.rand.Next(120, 181);
		extraAttackCooldown = 0;
		NPC.frameCounter = 0d;
		EnsureProfileApplied();
		NPC.TargetClosest(faceTarget: true);
		NPC.netUpdate = true;
	}

	internal void SafeDespawnForProfileRefresh()
	{
		attackVisualTimer = 0;
		casterTeleportCooldown = 0;
		extraAttackCooldown = 0;
		deathAnimationTimer = 0;
		finalizingDeath = false;
		NPC.active = false;
		NPC.netUpdate = true;
	}

	internal void NotifyVanillaAttackTriggered(DripNpcEnemyAttackOverride attack)
	{
		attackVisualTimer = Math.Max(attackVisualTimer, Math.Max(0, attack.VisualTime));
		NPC.netUpdate = true;
	}

	internal void PlayConfiguredAttackSound()
	{
		PlayConfiguredSound(GetProfile(), DripAudioTrigger.Attack);
	}

	private void RunVisualAttackLogic(DripSavedNpcProfile profile)
	{
		if (!DripNpcEnemyAttackCatalog.HasMeleeAttack(profile.Template))
			return;

		if (extraAttackCooldown > 0)
		{
			extraAttackCooldown--;
			return;
		}

		NPC.TargetClosest(faceTarget: true);
		Player target = Main.player[NPC.target];
		if (!target.active || target.dead)
			return;

		DripNpcEnemyAttackOverride meleeAttack = FindFirstMeleeAttack(profile);
		if (string.IsNullOrWhiteSpace(meleeAttack.Key))
			return;

		float distance = Vector2.Distance(NPC.Center, target.Center);
		float maxAttackDistance = 76f;
		if (distance > maxAttackDistance)
			return;

		attackVisualTimer = Math.Max(0, meleeAttack.VisualTime);
		if (!string.IsNullOrWhiteSpace(profile.AudioSettings.AttackSoundKey))
			PlayConfiguredSound(profile, DripAudioTrigger.Attack);

		extraAttackCooldown = Math.Max(0, meleeAttack.Cooldown);
		NPC.netUpdate = true;
	}

	private void RunCasterTeleportLogic(DripSavedNpcProfile profile)
	{
		if (DripNpcTemplateCatalog.GetDefinition(profile.Template).Family != DripNpcTemplateFamily.Caster)
			return;

		NPC.TargetClosest(faceTarget: true);
		Player target = Main.player[NPC.target];
		if (!target.active || target.dead)
			return;

		if (casterTeleportCooldown > 0)
			casterTeleportCooldown--;

		bool blockedLineOfSight = !Collision.CanHitLine(NPC.position, NPC.width, NPC.height, target.position, target.width, target.height);
		bool tooClose = Vector2.Distance(NPC.Center, target.Center) < 140f;
		bool shouldTeleport = NPC.justHit || blockedLineOfSight || tooClose || casterTeleportCooldown <= 0;
		if (!shouldTeleport)
			return;

		if (!TryTeleportNearTarget(target))
			return;

		// Vanilla casters are picky about where they can blink. We stripped those hard biome/wall
		// ties out of drip NPCs, so this fallback keeps the teleport behavior without sneaking the
		// Dungeon/event rules back in.
		casterTeleportCooldown = Main.rand.Next(150, 241);
		NPC.netUpdate = true;
	}

	private bool TryTeleportNearTarget(Player target)
	{
		const int attempts = 40;
		const int minDistanceTiles = 5;
		const int maxDistanceTiles = 14;

		Vector2 oldCenter = NPC.Center;

		for (int attempt = 0; attempt < attempts; attempt++)
		{
			int horizontalTiles = Main.rand.Next(minDistanceTiles, maxDistanceTiles + 1) * (Main.rand.NextBool() ? 1 : -1);
			int baseTileX = (int)(target.Center.X / 16f) + horizontalTiles;
			int baseTileY = (int)(target.Bottom.Y / 16f) + Main.rand.Next(-6, 5);
			Point? landingTile = FindOpenGround(baseTileX, baseTileY);
			if (!landingTile.HasValue)
				continue;

			Vector2 candidatePosition = new Vector2(
				landingTile.Value.X * 16f - NPC.width * 0.5f,
				landingTile.Value.Y * 16f - NPC.height);

			if (Collision.SolidCollision(candidatePosition, NPC.width, NPC.height))
				continue;

			Vector2 candidateCenter = candidatePosition + new Vector2(NPC.width * 0.5f, NPC.height * 0.5f);
			if (Vector2.Distance(candidateCenter, target.Center) < 96f)
				continue;

			if (!Collision.CanHitLine(candidatePosition, NPC.width, NPC.height, target.position, target.width, target.height))
				continue;

			SpawnTeleportDust(oldCenter);
			NPC.position = candidatePosition;
			NPC.velocity = Vector2.Zero;
			NPC.TargetClosest(faceTarget: true);
			SpawnTeleportDust(NPC.Center);
			return true;
		}

		return false;
	}

	private Point? FindOpenGround(int baseTileX, int baseTileY)
	{
		int tileX = Math.Clamp(baseTileX, 10, Main.maxTilesX - 10);

		for (int offset = -8; offset <= 8; offset++)
		{
			int tileY = Math.Clamp(baseTileY + offset, 10, Main.maxTilesY - 10);
			if (!HasSolidGroundBelow(tileX, tileY))
				continue;

			if (AreaIsClear(tileX, tileY))
				return new Point(tileX, tileY);
		}

		return null;
	}

	private static bool HasSolidGroundBelow(int tileX, int tileY)
	{
		Tile floorTile = Framing.GetTileSafely(tileX, tileY + 1);
		return floorTile.HasTile && Main.tileSolid[floorTile.TileType] && !Main.tileSolidTop[floorTile.TileType];
	}

	private static bool AreaIsClear(int tileX, int tileY)
	{
		for (int x = tileX - 1; x <= tileX + 1; x++)
		{
			for (int y = tileY - 3; y <= tileY; y++)
			{
				Tile tile = Framing.GetTileSafely(x, y);
				if (!tile.HasTile)
					continue;

				if (Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
					return false;
			}
		}

		return true;
	}

	private void SpawnTeleportDust(Vector2 center)
	{
		if (Main.dedServ)
			return;

		for (int index = 0; index < 16; index++)
		{
			Dust dust = Dust.NewDustDirect(center - new Vector2(12f, 20f), 24, 40, DustID.MagicMirror);
			dust.velocity *= 1.35f;
			dust.scale = 1.1f;
			dust.noGravity = true;
		}
	}

	private void RefreshDespawnTimer(DripSavedNpcProfile profile)
	{
		if (IsPersistentSpawn())
		{
			// Manual test summons should stay put until we actually kill them.
			NPC.timeLeft = Math.Max(NPC.timeLeft, PersistentEnemyTimeLeft);
			return;
		}

		Player closestPlayer = DripSavedNpcRuntimeSystem.FindClosestPlayer(NPC.Center);
		if (!closestPlayer.active || closestPlayer.dead)
		{
			NPC.timeLeft = Math.Min(NPC.timeLeft, RemoteEnemyTimeLeft);
			return;
		}

		float distance = Vector2.Distance(closestPlayer.Center, NPC.Center);
		int desiredTimeLeft = distance switch
		{
			<= 1600f => NearbyEnemyTimeLeft,
			<= 3200f => MidrangeEnemyTimeLeft,
			_ => RemoteEnemyTimeLeft,
		};

		NPC.timeLeft = Math.Max(NPC.timeLeft, desiredTimeLeft);

		if (attackVisualTimer > 0 || NPC.justHit)
			NPC.timeLeft = Math.Max(NPC.timeLeft, NearbyEnemyTimeLeft * 2);
	}

	private bool IsPersistentSpawn()
	{
		return NPC.localAI.Length > 3 && NPC.localAI[3] >= PersistentSpawnFlag;
	}

	private static DripNpcEnemyAttackOverride FindFirstMeleeAttack(DripSavedNpcProfile profile)
	{
		IReadOnlyList<DripNpcEnemyAttackOverride> attacks = profile.EnemyAttacks;
		for (int index = 0; index < attacks.Count; index++)
		{
			if (!attacks[index].UsesProjectile)
				return attacks[index];
		}

		return new DripNpcEnemyAttackOverride();
	}

	private static int GetEffectiveEnemyNpcId(DripSavedNpcProfile profile)
	{
		return profile.Template == DripNpcTemplateId.Guide ? NPCID.Zombie : profile.InheritVanillaNpcId;
	}

	private void UpdateDeathAnimation()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		deathAnimationTimer = Math.Max(0, deathAnimationTimer - 1);
		float progress = 1f - deathAnimationTimer / (float)DeathAnimationDuration;
		NPC.velocity.X *= 0.86f;
		NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.18f, 4f);
		NPC.rotation = MathHelper.Lerp(0f, 0.45f * NPC.direction, progress);
		NPC.alpha = (int)MathHelper.Lerp(0f, 220f, progress);
		NPC.scale = Math.Clamp(profile.RuntimeDefaults.SpriteScale, 0.5f, 2.5f) * MathHelper.Lerp(1f, 0.86f, progress);
		NPC.dontTakeDamage = true;
		NPC.chaseable = false;
		UpdateDeathFrame(profile);

		if (deathAnimationTimer > 0 || Main.netMode == NetmodeID.MultiplayerClient)
			return;

		finalizingDeath = true;
		NPC.life = 0;
		NPC.checkDead();
	}

	private void UpdateDeathFrame(DripSavedNpcProfile profile)
	{
		DripNpcSheetLayout layout = DripNpcSheetCatalog.GetLayout(profile.Template, profile.AttackStyle);
		int frameCount = Math.Max(1, profile.FrameCount);
		int startFrame = Math.Clamp(layout.DeathStart, 0, frameCount - 1);
		int deathFrameCount = Math.Clamp(layout.DeathCount, 1, Math.Max(1, frameCount - startFrame));
		float progress = 1f - deathAnimationTimer / (float)Math.Max(1, DeathAnimationDuration);
		int frameOffset = Math.Min(deathFrameCount - 1, (int)(progress * deathFrameCount));
		NPC.frame.Y = (startFrame + frameOffset) * profile.FrameHeight;
		DripSavedNpcRuntimeSystem.ApplyFrameRect(NPC, profile);
	}

	private void SpawnConfiguredDrops(DripSavedNpcProfile profile)
	{
		if (profile.LootSettings.ItemDrops == null)
			return;

		for (int index = 0; index < profile.LootSettings.ItemDrops.Count; index++)
		{
			DripNpcDropEntry entry = profile.LootSettings.ItemDrops[index];
			if (entry.ItemType <= 0)
				continue;

			int chanceDenominator = Math.Max(1, entry.ChanceDenominator);
			if (chanceDenominator > 1 && !Main.rand.NextBool(chanceDenominator))
				continue;

			int minStack = Math.Max(1, entry.MinStack);
			int maxStack = Math.Max(minStack, entry.MaxStack);
			int stack = Main.rand.Next(minStack, maxStack + 1);
			Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), entry.ItemType, stack, noBroadcast: false);
		}
	}

	private void CollapseInheritedTrailState()
	{
		if (NPC.oldPos != null)
		{
			for (int index = 0; index < NPC.oldPos.Length; index++)
				NPC.oldPos[index] = NPC.position;
		}

		if (NPC.oldRot != null)
		{
			for (int index = 0; index < NPC.oldRot.Length; index++)
				NPC.oldRot[index] = NPC.rotation;
		}
	}

	private void PlayConfiguredSound(DripSavedNpcProfile? profile, DripAudioTrigger trigger)
	{
		if (profile == null || Main.dedServ)
			return;

		string key = trigger switch
		{
			DripAudioTrigger.Hit => profile.AudioSettings.HitSoundKey,
			DripAudioTrigger.Death => profile.AudioSettings.DeathSoundKey,
			DripAudioTrigger.Spawn => profile.AudioSettings.SpawnSoundKey,
			DripAudioTrigger.Attack => profile.AudioSettings.AttackSoundKey,
			_ => string.Empty,
		};

		SoundStyle? style = DripSoundCatalog.GetSoundStyle(key);
		if (style.HasValue)
			SoundEngine.PlaySound(style.Value, NPC.Center);
	}
}
