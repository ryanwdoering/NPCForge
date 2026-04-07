using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.NPCs;
using NPCForge.Rendering;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace NPCForge.Systems;

public sealed class DripSavedNpcRuntimeSystem : ModSystem
{
	private static readonly List<DripSavedNpcProfile> Profiles = new();
	private static readonly Dictionary<string, Texture2D> TextureCache = new(StringComparer.Ordinal);

	public override void Load()
	{
		ReloadProfiles();
	}

	public override void OnWorldLoad()
	{
		ReloadProfiles();
	}

	public override void Unload()
	{
		ClearTextureCache();
		Profiles.Clear();
	}

	public static void ReloadProfiles()
	{
		List<DripSavedNpcProfile> loadedProfiles = DripSavedNpcStore.LoadProfiles();
		Profiles.Clear();
		Profiles.AddRange(loadedProfiles);
		PruneTextureCache();
	}

	public static void InvalidateTexture(string profileId)
	{
		if (string.IsNullOrWhiteSpace(profileId))
			return;

		if (!TextureCache.Remove(profileId, out Texture2D? texture))
			return;

		DisposeTexture(texture);
	}

	public static DripProfileSaveRefreshResult HandleProfileSaved(DripSavedNpcProfile? previousProfile, DripSavedNpcProfile savedProfile)
	{
		InvalidateTexture(savedProfile.Id);
		ReloadProfiles();

		bool structuralEnemyChange = RequiresEnemyRespawn(previousProfile, savedProfile);
		bool structuralTownChange = RequiresTownRespawn(previousProfile, savedProfile);
		int enemyRefreshed = 0;
		int enemyDespawned = 0;
		int townRefreshed = 0;
		int townDespawned = 0;

		for (int index = 0; index < Main.maxNPCs; index++)
		{
			NPC npc = Main.npc[index];
			if (npc == null || !npc.active || npc.ModNPC == null)
				continue;

			if (npc.ModNPC is DripConfiguredEnemyNPC enemyNpc && string.Equals(enemyNpc.GetConfiguredProfileId(), savedProfile.Id, StringComparison.Ordinal))
			{
				if (structuralEnemyChange)
				{
					enemyNpc.SafeDespawnForProfileRefresh();
					enemyDespawned++;
				}
				else
				{
					enemyNpc.ForceProfileRefresh();
					enemyRefreshed++;
				}

				continue;
			}

			if (npc.ModNPC is DripConfiguredTownNPC townNpc && string.Equals(townNpc.GetConfiguredProfileId(), savedProfile.Id, StringComparison.Ordinal))
			{
				if (structuralTownChange)
				{
					townNpc.SafeDespawnForProfileRefresh();
					townDespawned++;
				}
				else
				{
					townNpc.ForceProfileRefresh();
					townRefreshed++;
				}
			}
		}

		return new DripProfileSaveRefreshResult(enemyRefreshed, enemyDespawned, townRefreshed, townDespawned);
	}

	public static DripSavedNpcProfile? GetActiveTownProfile()
	{
		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (profile.IsTownProfile && profile.TownSpawn.Enabled && profile.TownSpawn.ActiveTownProfile)
				return profile;
		}

		return null;
	}

	public static DripSavedNpcProfile? GetActiveTownRuntimeProfile()
	{
		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (!profile.IsTownProfile || !profile.TownSpawn.Enabled || !profile.TownSpawn.ActiveTownProfile)
				continue;

			if (DripNpcRegistrationService.IsRealNpcRegistered(profile))
				continue;

			return profile;
		}

		return null;
	}

	public static DripSavedNpcProfile? GetProfileByRuntimeIndex(int runtimeIndex)
	{
		int zeroBased = runtimeIndex - 1;
		return zeroBased >= 0 && zeroBased < Profiles.Count ? Profiles[zeroBased] : null;
	}

	public static DripSavedNpcProfile? GetProfileById(string? profileId)
	{
		if (string.IsNullOrWhiteSpace(profileId))
			return null;

		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (string.Equals(profile.Id, profileId, StringComparison.Ordinal))
				return profile;
		}

		return null;
	}

	public static DripSavedNpcProfile? GetEnemyProfileByPackagedSlot(int slotIndex)
	{
		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (!profile.IsTownProfile && profile.PackagedSlotIndex == slotIndex)
				return profile;
		}

		return null;
	}

	public static DripSavedNpcProfile? GetTownProfileByPackagedSlot(int slotIndex)
	{
		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (profile.IsTownProfile && profile.PackagedSlotIndex == slotIndex)
				return profile;
		}

		return null;
	}

	public static DripSavedNpcProfile? ResolveProfile(string? profileId, int runtimeIndex = 0)
	{
		DripSavedNpcProfile? profile = GetProfileById(profileId);
		return profile ?? GetProfileByRuntimeIndex(runtimeIndex);
	}

	public static IReadOnlyList<DripSavedNpcProfile> GetProfiles()
	{
		return Profiles;
	}

	public static Texture2D? GetTexture(DripSavedNpcProfile profile)
	{
		if (Main.dedServ || Main.instance?.GraphicsDevice == null)
			return null;

		if (TextureCache.TryGetValue(profile.Id, out Texture2D? cachedTexture))
			return cachedTexture;

		string sheetPath = profile.GetSheetPath();
		if (!File.Exists(sheetPath))
			return null;

		try
		{
			using FileStream stream = File.OpenRead(sheetPath);
			Texture2D texture = Texture2D.FromStream(Main.instance.GraphicsDevice, stream);
			RepairLeadingBlankFrame(texture, profile);
			TextureCache[profile.Id] = texture;
			return texture;
		}
		catch (Exception exception)
		{
			NPCForge.Instance?.Logger.Warn($"Failed to load saved NPC texture from {sheetPath}: {exception.Message}");
			return null;
		}
	}

	public static int ChooseEnemyProfileIndex(Player player, Vector2 worldPosition, UnifiedRandom random)
	{
		var candidates = new List<(int RuntimeIndex, float Weight)>();
		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (DripNpcRegistrationService.IsRealNpcRegistered(profile))
				continue;

			if (!IsEligibleEnemyProfile(profile, player, worldPosition))
				continue;

			candidates.Add((index + 1, profile.EnemySpawn.SpawnWeight));
		}

		if (candidates.Count == 0)
			return 0;

		float totalWeight = 0f;
		for (int index = 0; index < candidates.Count; index++)
			totalWeight += Math.Max(0.001f, candidates[index].Weight);

		float roll = (float)random.NextDouble() * totalWeight;
		for (int index = 0; index < candidates.Count; index++)
		{
			float weight = Math.Max(0.001f, candidates[index].Weight);
			if (roll <= weight)
				return candidates[index].RuntimeIndex;

			roll -= weight;
		}

		return candidates[^1].RuntimeIndex;
	}

	public static float GetRuntimeEnemySpawnWeight(Player player, Vector2 worldPosition)
	{
		float totalWeight = 0f;
		for (int index = 0; index < Profiles.Count; index++)
		{
			DripSavedNpcProfile profile = Profiles[index];
			if (DripNpcRegistrationService.IsRealNpcRegistered(profile))
				continue;

			if (IsEligibleEnemyProfile(profile, player, worldPosition))
				totalWeight += profile.EnemySpawn.SpawnWeight;
		}

		return Math.Clamp(totalWeight, 0f, 1f);
	}

	public static float GetEnemySpawnWeight(Player player, Vector2 worldPosition, DripSavedNpcProfile? profile)
	{
		if (profile == null)
			return 0f;

		return IsEligibleEnemyProfile(profile, player, worldPosition)
			? Math.Clamp(profile.EnemySpawn.SpawnWeight, 0f, 1f)
			: 0f;
	}

	public static bool IsTownProfileEligible(DripSavedNpcProfile? profile, bool requireActiveTownProfile = false)
	{
		if (profile == null || !profile.IsTownProfile || !profile.TownSpawn.Enabled)
			return false;

		if (requireActiveTownProfile && !profile.TownSpawn.ActiveTownProfile)
			return false;

		if (profile.TownSpawn.RequireBoss1Defeated && !NPC.downedBoss1)
			return false;

		if (profile.TownSpawn.RequireBoss3Defeated && !NPC.downedBoss3)
			return false;

		if (profile.TownSpawn.RequireHardmode && !Main.hardMode)
			return false;

		return true;
	}

	public static Player FindClosestPlayer(Vector2 worldPosition)
	{
		Player? closestPlayer = null;
		float closestDistanceSquared = float.MaxValue;

		for (int index = 0; index < Main.maxPlayers; index++)
		{
			Player player = Main.player[index];
			if (player == null || !player.active || player.dead)
				continue;

			float distanceSquared = Vector2.DistanceSquared(player.Center, worldPosition);
			if (distanceSquared >= closestDistanceSquared)
				continue;

			closestDistanceSquared = distanceSquared;
			closestPlayer = player;
		}

		return closestPlayer ?? Main.player[Player.FindClosest(worldPosition, 16, 16)];
	}

	public static void UpdateAnimatedFrame(NPC npc, DripSavedNpcProfile profile, bool moving, bool attacking)
	{
		DripNpcSheetLayout layout = DripNpcSheetCatalog.GetLayout(profile.Template, profile.AttackStyle);
		int frameCount = Math.Max(1, profile.FrameCount);
		int idleFrame = Math.Clamp(layout.IdleFrame, 0, frameCount - 1);
		int walkStart = Math.Clamp(layout.WalkStart, 0, frameCount - 1);
		int walkCount = Math.Clamp(layout.WalkCount, 0, Math.Max(0, frameCount - walkStart));
		int attackStart = Math.Clamp(layout.AttackStart, 0, frameCount - 1);
		int attackCount = Math.Clamp(layout.AttackCount, 0, Math.Max(0, frameCount - attackStart));

		if (attacking && attackCount > 0)
		{
			npc.frameCounter += 0.25f;
			int attackIndex = attackStart + ((int)npc.frameCounter % attackCount);
			npc.frame.Y = attackIndex * profile.FrameHeight;
			ApplyFrameRect(npc, profile);
			return;
		}

		if (moving && walkCount > 0)
		{
			npc.frameCounter += 0.22f;
			int walkIndex = walkStart + ((int)npc.frameCounter % walkCount);
			npc.frame.Y = walkIndex * profile.FrameHeight;
			ApplyFrameRect(npc, profile);
			return;
		}

		npc.frameCounter = 0d;
		npc.frame.Y = idleFrame * profile.FrameHeight;
		ApplyFrameRect(npc, profile);
	}

	public static bool IsVisuallyMoving(NPC npc, DripSavedNpcProfile profile)
	{
		DripNpcTemplateFamily family = DripNpcTemplateCatalog.GetDefinition(profile.Template).Family;
		return family == DripNpcTemplateFamily.Caster
			? MathF.Abs(npc.velocity.X) > 0.08f
			: MathF.Abs(npc.velocity.X) > 0.08f || MathF.Abs(npc.velocity.Y) > 0.12f;
	}

	public static bool ShouldSuppressInheritedTrails(DripSavedNpcProfile profile)
	{
		return DripNpcTemplateCatalog.GetDefinition(profile.Template).Family == DripNpcTemplateFamily.Caster;
	}

	public static void ApplyFrameRect(NPC npc, DripSavedNpcProfile profile)
	{
		npc.frame.X = 0;
		npc.frame.Width = Math.Max(1, profile.FrameWidth);
		npc.frame.Height = Math.Max(1, profile.FrameHeight);

		int maxFrameY = Math.Max(0, (Math.Max(1, profile.FrameCount) - 1) * npc.frame.Height);
		npc.frame.Y = Math.Clamp(npc.frame.Y, 0, maxFrameY);
	}

	public static void DrawProfile(SpriteBatch spriteBatch, NPC npc, DripSavedNpcProfile profile, Vector2 screenPos, Color drawColor)
	{
		Texture2D? texture = GetTexture(profile);
		if (texture == null)
			return;

		int frameWidth = Math.Min(Math.Max(1, profile.FrameWidth), texture.Width);
		int frameHeight = Math.Min(Math.Max(1, profile.FrameHeight), texture.Height);
		int frameY = Math.Clamp(npc.frame.Y, 0, Math.Max(0, texture.Height - frameHeight));
		var sourceRectangle = new Rectangle(0, frameY, frameWidth, frameHeight);
		Vector2 drawPosition = npc.Bottom - screenPos + new Vector2(0f, npc.gfxOffY);
		Vector2 origin = new(sourceRectangle.Width * 0.5f, sourceRectangle.Height);
		int facingDirection = npc.direction != 0 ? npc.direction : (npc.spriteDirection != 0 ? npc.spriteDirection : 1);
		SpriteEffects effects = facingDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
		Color color = npc.GetAlpha(drawColor);
		float normalizedScale = UsesExpandedSheetCanvas(profile)
			? npc.scale
			: npc.scale * (DripNpcSheetCatalog.PlayerFrameHeight / (float)Math.Max(1, sourceRectangle.Height));

		spriteBatch.Draw(texture, drawPosition, sourceRectangle, color, npc.rotation, origin, normalizedScale, effects, 0f);
	}

	public static void UpdateHumanoidFacing(NPC npc, Player? target = null)
	{
		if (npc.velocity.X > 0.08f)
			npc.direction = 1;
		else if (npc.velocity.X < -0.08f)
			npc.direction = -1;
		else if (target != null && target.active && !target.dead)
			npc.direction = target.Center.X >= npc.Center.X ? 1 : -1;
		else if (npc.direction == 0)
			npc.direction = npc.spriteDirection != 0 ? npc.spriteDirection : 1;

		npc.spriteDirection = npc.direction >= 0 ? 1 : -1;
	}

	public static bool IsForestHousingRoom(int left, int right, int top, int bottom)
	{
		int centerX = (left + right) / 2;
		int centerY = (top + bottom) / 2;
		return centerY < Main.worldSurface
			&& centerX > Main.maxTilesX * 0.08
			&& centerX < Main.maxTilesX * 0.92;
	}

	private static bool IsEligibleEnemyProfile(DripSavedNpcProfile profile, Player player, Vector2 worldPosition)
	{
		if (profile.IsTownProfile || !profile.EnemySpawn.Enabled)
			return false;

		if (profile.EnemySpawn.RequireHardmode && !Main.hardMode)
			return false;

		if (Main.dayTime && !profile.EnemySpawn.AllowDay)
			return false;

		if (!Main.dayTime && !profile.EnemySpawn.AllowNight)
			return false;

		bool sky = player.ZoneSkyHeight;
		bool underworld = player.ZoneUnderworldHeight;
		bool surface = player.ZoneOverworldHeight && !sky;
		bool underground = (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight) && !underworld;
		if (!(profile.EnemySpawn.Surface && surface)
			&& !(profile.EnemySpawn.Sky && sky)
			&& !(profile.EnemySpawn.Underground && underground)
			&& !(profile.EnemySpawn.Underworld && underworld))
			return false;

		bool mushroom = player.ZoneGlowshroom;
		bool meteor = player.ZoneMeteor;
		bool granite = player.ZoneGranite;
		bool marble = player.ZoneMarble;
		bool hive = player.ZoneHive;
		bool graveyard = player.ZoneGraveyard;
		bool inForest = !sky
			&& !underworld
			&& !player.ZoneDesert
			&& !player.ZoneSnow
			&& !player.ZoneJungle
			&& !player.ZoneHallow
			&& !player.ZoneCorrupt
			&& !player.ZoneCrimson
			&& !player.ZoneDungeon
			&& !mushroom
			&& !meteor
			&& !granite
			&& !marble
			&& !hive
			&& !graveyard;
		if (!(profile.EnemySpawn.Forest && inForest)
			&& !(profile.EnemySpawn.Desert && player.ZoneDesert)
			&& !(profile.EnemySpawn.Snow && player.ZoneSnow)
			&& !(profile.EnemySpawn.Jungle && player.ZoneJungle)
			&& !(profile.EnemySpawn.Hallow && player.ZoneHallow)
			&& !(profile.EnemySpawn.Corruption && player.ZoneCorrupt)
			&& !(profile.EnemySpawn.Crimson && player.ZoneCrimson)
			&& !(profile.EnemySpawn.Dungeon && player.ZoneDungeon)
			&& !(profile.EnemySpawn.Mushroom && mushroom)
			&& !(profile.EnemySpawn.Meteor && meteor)
			&& !(profile.EnemySpawn.Granite && granite)
			&& !(profile.EnemySpawn.Marble && marble)
			&& !(profile.EnemySpawn.Hive && hive)
			&& !(profile.EnemySpawn.Graveyard && graveyard))
			return false;

		return true;
	}

	private static bool RequiresEnemyRespawn(DripSavedNpcProfile? previousProfile, DripSavedNpcProfile savedProfile)
	{
		if (previousProfile == null || savedProfile.IsTownProfile)
			return false;

		if (previousProfile.Template != savedProfile.Template
			|| previousProfile.InheritVanillaNpcId != savedProfile.InheritVanillaNpcId
			|| previousProfile.AttackStyle != savedProfile.AttackStyle
			|| previousProfile.PackagedSlotIndex != savedProfile.PackagedSlotIndex
			|| previousProfile.FrameCount != savedProfile.FrameCount
			|| previousProfile.FrameWidth != savedProfile.FrameWidth
			|| previousProfile.FrameHeight != savedProfile.FrameHeight)
			return true;

		if (previousProfile.RuntimeDefaults.Width != savedProfile.RuntimeDefaults.Width
			|| previousProfile.RuntimeDefaults.Height != savedProfile.RuntimeDefaults.Height
			|| previousProfile.RuntimeDefaults.NoGravity != savedProfile.RuntimeDefaults.NoGravity
			|| previousProfile.RuntimeDefaults.NoTileCollide != savedProfile.RuntimeDefaults.NoTileCollide
			|| previousProfile.RuntimeDefaults.LavaImmune != savedProfile.RuntimeDefaults.LavaImmune)
			return true;

		if (previousProfile.EnemyAttacks.Count != savedProfile.EnemyAttacks.Count)
			return true;

		for (int index = 0; index < previousProfile.EnemyAttacks.Count; index++)
		{
			DripNpcEnemyAttackOverride oldAttack = previousProfile.EnemyAttacks[index];
			DripNpcEnemyAttackOverride newAttack = savedProfile.EnemyAttacks[index];
			if (oldAttack.Key != newAttack.Key
				|| oldAttack.Style != newAttack.Style
				|| oldAttack.UsesProjectile != newAttack.UsesProjectile)
				return true;
		}

		return false;
	}

	private static bool RequiresTownRespawn(DripSavedNpcProfile? previousProfile, DripSavedNpcProfile savedProfile)
	{
		if (previousProfile == null || !savedProfile.IsTownProfile)
			return false;

		return previousProfile.Template != savedProfile.Template
			|| previousProfile.AttackStyle != savedProfile.AttackStyle
			|| previousProfile.PackagedSlotIndex != savedProfile.PackagedSlotIndex
			|| previousProfile.FrameCount != savedProfile.FrameCount
			|| previousProfile.FrameWidth != savedProfile.FrameWidth
			|| previousProfile.FrameHeight != savedProfile.FrameHeight
			|| previousProfile.RuntimeDefaults.Width != savedProfile.RuntimeDefaults.Width
			|| previousProfile.RuntimeDefaults.Height != savedProfile.RuntimeDefaults.Height;
	}

	private static void ClearTextureCache()
	{
		Texture2D[] textures = [.. TextureCache.Values];
		TextureCache.Clear();

		foreach (Texture2D texture in textures)
			DisposeTexture(texture);
	}

	private static void PruneTextureCache()
	{
		// keep the sheets that still belong to live profiles. blowing away the whole cache every
		// refresh just made the gallery heavier than it needed to be.
		var liveIds = new HashSet<string>(StringComparer.Ordinal);
		for (int index = 0; index < Profiles.Count; index++)
			liveIds.Add(Profiles[index].Id);

		var staleIds = new List<string>();
		foreach (string profileId in TextureCache.Keys)
		{
			if (!liveIds.Contains(profileId))
				staleIds.Add(profileId);
		}

		for (int index = 0; index < staleIds.Count; index++)
		{
			string profileId = staleIds[index];
			if (TextureCache.Remove(profileId, out Texture2D? texture))
				DisposeTexture(texture);
		}
	}

	private static void DisposeTexture(Texture2D texture)
	{
		try
		{
			Main.QueueMainThreadAction(() =>
			{
				try
				{
					texture.Dispose();
				}
				catch
				{
					// Graphics device may already be shutting down.
				}
			});
		}
		catch
		{
			// Graphics device may already be shutting down.
		}
	}

	private static void RepairLeadingBlankFrame(Texture2D texture, DripSavedNpcProfile profile)
	{
		int frameWidth = Math.Min(Math.Max(1, profile.FrameWidth), texture.Width);
		int frameHeight = Math.Min(Math.Max(1, profile.FrameHeight), texture.Height);
		if (frameWidth <= 0 || frameHeight <= 0 || texture.Height < frameHeight * 2)
			return;

		var pixels = new Color[texture.Width * texture.Height];
		texture.GetData(pixels);
		if (!IsNearlyBlankFrame(pixels, texture.Width, frameWidth, frameHeight, 0))
			return;

		for (int frameIndex = 1; frameIndex < Math.Max(1, profile.FrameCount) && frameIndex * frameHeight < texture.Height; frameIndex++)
		{
			if (IsNearlyBlankFrame(pixels, texture.Width, frameWidth, frameHeight, frameIndex))
				continue;

			CopyFrame(pixels, texture.Width, frameWidth, frameHeight, frameIndex, 0);
			texture.SetData(pixels);
			return;
		}
	}

	private static bool UsesExpandedSheetCanvas(DripSavedNpcProfile profile)
	{
		return profile.FrameWidth >= DripNpcSheetCatalog.SheetFrameWidth
			&& profile.FrameHeight >= DripNpcSheetCatalog.SheetFrameHeight;
	}

	private static bool IsNearlyBlankFrame(Color[] pixels, int textureWidth, int frameWidth, int frameHeight, int frameIndex)
	{
		int opaquePixels = 0;
		int startY = frameIndex * frameHeight;
		for (int y = 0; y < frameHeight; y++)
		{
			int rowStart = (startY + y) * textureWidth;
			for (int x = 0; x < frameWidth; x++)
			{
				if (pixels[rowStart + x].A <= 10)
					continue;

				opaquePixels++;
				if (opaquePixels > 8)
					return false;
			}
		}

		return true;
	}

	private static void CopyFrame(Color[] pixels, int textureWidth, int frameWidth, int frameHeight, int sourceFrameIndex, int destinationFrameIndex)
	{
		int sourceStartY = sourceFrameIndex * frameHeight;
		int destinationStartY = destinationFrameIndex * frameHeight;
		for (int y = 0; y < frameHeight; y++)
		{
			int sourceIndex = (sourceStartY + y) * textureWidth;
			int destinationIndex = (destinationStartY + y) * textureWidth;
			Array.Copy(pixels, sourceIndex, pixels, destinationIndex, frameWidth);
		}
	}
}

public readonly record struct DripProfileSaveRefreshResult(
	int EnemyRefreshed,
	int EnemyDespawned,
	int TownRefreshed,
	int TownDespawned)
{
	public bool HasChanges => EnemyRefreshed > 0 || EnemyDespawned > 0 || TownRefreshed > 0 || TownDespawned > 0;

	public string ToStatusSuffix()
	{
		var parts = new List<string>(4);
		if (EnemyRefreshed > 0)
			parts.Add($"{EnemyRefreshed} enemy refreshed");
		if (EnemyDespawned > 0)
			parts.Add($"{EnemyDespawned} enemy respawn-required");
		if (TownRefreshed > 0)
			parts.Add($"{TownRefreshed} town refreshed");
		if (TownDespawned > 0)
			parts.Add($"{TownDespawned} town respawn-required");

		return parts.Count == 0 ? string.Empty : $" Live instances updated: {string.Join(", ", parts)}.";
	}
}
