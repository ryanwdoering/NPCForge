using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.Rendering;
using NPCForge.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Profiles = Terraria.GameContent.Profiles;

namespace NPCForge.NPCs;

[AutoloadHead]
public class DripConfiguredTownNPC : ModNPC
{
	internal const float PersistentSpawnFlag = 1f;
	private const string ShopName = "Shop";
	private const string FallbackHeadTexturePath = "GeneratedHeads/TownHeadFallback";
	protected virtual int FixedPackagedSlotIndex => 0;

	private bool UsesPackagedSlot => FixedPackagedSlotIndex > 0;

	public override string Texture => $"Terraria/Images/NPC_{NPCID.Guide}";

	public override string HeadTexture => ResolveHeadTexturePath();

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[Type] = DripNpcSheetCatalog.GetFrameCount(DripNpcTemplateId.Guide);
		NPCID.Sets.ActsLikeTownNPC[Type] = true;
		NPCID.Sets.SpawnsWithCustomName[Type] = true;
		NPCID.Sets.DoesntDespawnToInactivityAndCountsNPCSlots[Type] = true;
		NPCID.Sets.AttackFrameCount[Type] = 4;
		NPCID.Sets.ExtraFramesCount[Type] = 9;
		NPCID.Sets.AttackType[Type] = 1;
		NPCID.Sets.AttackTime[Type] = 34;
		NPCID.Sets.AttackAverageChance[Type] = 30;
		NPCID.Sets.DangerDetectRange[Type] = 700;
		NPCID.Sets.HatOffsetY[Type] = 2;
	}

	public override Profiles.DefaultNPCProfile TownNPCProfile()
	{
		return new Profiles.DefaultNPCProfile(Texture, NPCHeadLoader.GetHeadSlot(HeadTexture));
	}

	public override void SetDefaults()
	{
		NPC.townNPC = true;
		NPC.friendly = true;
		NPC.homeless = true;
		NPC.width = 18;
		NPC.height = 40;
		NPC.aiStyle = NPCAIStyleID.Passive;
		NPC.damage = 20;
		NPC.defense = 10;
		NPC.lifeMax = 250;
		NPC.knockBackResist = 0.5f;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		NPC.value = 250f;
		AnimationType = NPCID.Guide;
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return DripSavedNpcRuntimeSystem.IsTownProfileEligible(GetProfile(), requireActiveTownProfile: true);
	}

	public override bool CheckConditions(int left, int right, int top, int bottom)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return false;

		return !profile.TownSpawn.RequireForestHousing
			|| DripSavedNpcRuntimeSystem.IsForestHousingRoom(left, right, top, bottom);
	}

	public override List<string> SetNPCNameList()
	{
		return [GetProfile()?.DisplayName ?? "Drip Guide"];
	}

	public override bool CanChat()
	{
		return true;
	}

	public override string GetChat()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return "No active saved Guide profile is enabled right now.";

		List<string> chatLines = GetConfiguredDialogueLines(profile);
		if (chatLines.Count > 0)
			return chatLines[Main.rand.Next(chatLines.Count)];

		return $"Current saved profile: {profile.DisplayName}. Template: {DripNpcTemplateCatalog.GetDefinition(profile.Template).Label}.";
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		DripSavedNpcProfile? profile = GetProfile();
		bool hasShop = HasShopItems(profile);
		button = hasShop ? Language.GetTextValue("LegacyInterface.28") : "Profile";
		button2 = hasShop ? "Profile" : string.Empty;
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (firstButton && HasShopItems(profile))
		{
			shopName = ShopName;
			return;
		}

		Main.npcChatText = profile == null
			? "No active saved Guide profile is enabled."
			: $"This town NPC is using the saved package \"{profile.DisplayName}\" and the {DripNpcTemplateCatalog.GetDefinition(profile.Template).Label} sheet.";
	}

	public override void AddShops()
	{
		new NPCShop(Type, ShopName).Register();
	}

	public override void ModifyActiveShop(string shopName, Item[] items)
	{
		if (!string.Equals(shopName, ShopName, StringComparison.Ordinal) && !shopName.EndsWith($"/{ShopName}", StringComparison.Ordinal))
			return;

		Array.Clear(items, 0, items.Length);
		DripSavedNpcProfile? profile = GetProfile();
		if (profile?.ShopSettings?.Items == null)
			return;

		int slot = 0;
		for (int index = 0; index < profile.ShopSettings.Items.Count && slot < items.Length; index++)
		{
			int itemType = profile.ShopSettings.Items[index]?.ItemType ?? 0;
			if (itemType <= ItemID.None)
				continue;

			items[slot] = new Item();
			items[slot].SetDefaults(itemType);
			slot++;
		}
	}

	public override void ModifyTypeName(ref string typeName)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile != null)
			typeName = profile.DisplayName;
	}

	public override void AI()
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		if (Main.netMode != NetmodeID.MultiplayerClient && IsPersistentSpawn())
			NPC.timeLeft = Math.Max(NPC.timeLeft, 7200);

		NPC.lifeMax = Math.Max(5, profile.MaxLife);
		NPC.life = Math.Min(Math.Max(1, NPC.life), NPC.lifeMax);
		NPC.damage = Math.Max(0, profile.Damage);
		NPC.defense = Math.Max(0, profile.Defense);
		NPC.knockBackResist = Math.Clamp(profile.KnockBackResist, 0f, 1f);
		NPC.value = Math.Max(0, profile.Value);
		NPC.width = Math.Max(12, profile.RuntimeDefaults.Width);
		NPC.height = Math.Max(24, profile.RuntimeDefaults.Height);
		NPC.npcSlots = Math.Clamp(profile.RuntimeDefaults.NpcSlots, 0.5f, 4f);
		NPC.scale = Math.Clamp(profile.RuntimeDefaults.SpriteScale, 0.5f, 2.5f);
		NPC.noGravity = profile.RuntimeDefaults.NoGravity;
		NPC.noTileCollide = profile.RuntimeDefaults.NoTileCollide;
		NPC.lavaImmune = profile.RuntimeDefaults.LavaImmune;
		NPCID.Sets.AttackType[Type] = GetAttackType(profile.AttackStyle);
		NPCID.Sets.AttackTime[Type] = Math.Max(1, profile.AttackSettings.TownAttackTime);
		NPCID.Sets.AttackAverageChance[Type] = Math.Max(1, profile.AttackSettings.TownAttackAverageChance);
		NPCID.Sets.DangerDetectRange[Type] = Math.Max(60, profile.AttackSettings.TownDangerDetectRange);
		NPCID.Sets.HatOffsetY[Type] = profile.AttackSettings.TownHatOffsetY;
		DripSavedNpcRuntimeSystem.UpdateHumanoidFacing(NPC, DripSavedNpcRuntimeSystem.FindClosestPlayer(NPC.Center));
	}

	public override void FindFrame(int frameHeight)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
		{
			NPC.frame.Y = 0;
			return;
		}

		bool moving = MathF.Abs(NPC.velocity.X) > 0.08f || MathF.Abs(NPC.velocity.Y) > 0.12f;
		bool attacking = NPC.aiAction == 1;
		DripSavedNpcRuntimeSystem.UpdateAnimatedFrame(NPC, profile, moving, attacking);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile != null)
			DripSavedNpcRuntimeSystem.DrawProfile(spriteBatch, NPC, profile, screenPos, drawColor);

		return false;
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		damage = Math.Max(1, profile.Damage);
		knockback = profile.AttackStyle == DripNpcAttackStyle.Swing ? 5f : 2.5f;
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		cooldown = profile.AttackSettings.TownAttackCooldown > 0
			? profile.AttackSettings.TownAttackCooldown
			: DripNpcAttackDefaults.GetTownAttackCooldown(profile.AttackStyle);
		randExtraCooldown = Math.Max(0, profile.AttackSettings.TownRandomExtraCooldown);
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		projType = GetProjectileType(profile);
		attackDelay = Math.Max(0, profile.AttackSettings.TownProjectileDelay);
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		DripSavedNpcProfile? profile = GetProfile();
		if (profile == null)
			return;

		multiplier = profile.AttackSettings.ProjectileSpeed > 0f
			? profile.AttackSettings.ProjectileSpeed
			: DripNpcAttackDefaults.GetProjectileSpeed(profile.AttackStyle);
		gravityCorrection = profile.AttackSettings.TownGravityCorrection;
		randomOffset = profile.AttackSettings.TownRandomOffset;
	}

	public override void TownNPCAttackMagic(ref float auraLightMultiplier)
	{
		DripSavedNpcProfile? profile = GetProfile();
		auraLightMultiplier = profile?.AttackSettings.TownAuraLightMultiplier ?? 1f;
	}

	public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight)
	{
		DripSavedNpcProfile? profile = GetProfile();
		itemWidth = profile?.AttackSettings.TownSwingItemWidth ?? 34;
		itemHeight = profile?.AttackSettings.TownSwingItemHeight ?? 34;
	}

	public override void TownNPCAttackShoot(ref bool inBetweenShots)
	{
		DripSavedNpcProfile? profile = GetProfile();
		inBetweenShots = profile?.AttackSettings.TownInBetweenShots ?? false;
	}

	private static int GetAttackType(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.Throw => 0,
			DripNpcAttackStyle.Shoot => 1,
			DripNpcAttackStyle.Magic => 2,
			DripNpcAttackStyle.Swing => 3,
			_ => 1,
		};
	}

	private static int GetProjectileType(DripSavedNpcProfile profile)
	{
		if (profile.ProjectileType > ProjectileID.None)
			return profile.ProjectileType;

		return profile.AttackStyle switch
		{
			DripNpcAttackStyle.Throw => ProjectileID.ThrowingKnife,
			DripNpcAttackStyle.Magic => ProjectileID.MagicMissile,
			_ => ProjectileID.WoodenArrowFriendly,
		};
	}

	private DripSavedNpcProfile? GetProfile()
	{
		if (UsesPackagedSlot)
			return DripSavedNpcRuntimeSystem.GetTownProfileByPackagedSlot(FixedPackagedSlotIndex);

		return DripSavedNpcRuntimeSystem.GetActiveTownRuntimeProfile();
	}

	internal string GetConfiguredProfileId()
	{
		return GetProfile()?.Id ?? string.Empty;
	}

	internal void ForceProfileRefresh()
	{
		NPC.frameCounter = 0d;
		NPC.netUpdate = true;
	}

	internal void SafeDespawnForProfileRefresh()
	{
		NPC.active = false;
		NPC.netUpdate = true;
	}

	private bool IsPersistentSpawn()
	{
		return NPC.localAI.Length > 3 && NPC.localAI[3] >= PersistentSpawnFlag;
	}

	private string ResolveHeadTexturePath()
	{
		string relativePath = UsesPackagedSlot ? DripSavedNpcStore.GetGeneratedTownHeadAssetRelativePath(FixedPackagedSlotIndex) : FallbackHeadTexturePath;
		if (HasPackagedAsset(relativePath))
			return $"{Mod.Name}/{relativePath}";

		return $"{Mod.Name}/{FallbackHeadTexturePath}";
	}

	private bool HasPackagedAsset(string relativePath)
	{
		string target = $"{relativePath}.png";
		foreach (string file in Mod.GetFileNames())
		{
			if (string.Equals(file, target, StringComparison.OrdinalIgnoreCase))
				return true;
		}

		return false;
	}

	private static bool HasShopItems(DripSavedNpcProfile? profile)
	{
		if (profile?.ShopSettings?.Items == null)
			return false;

		for (int index = 0; index < profile.ShopSettings.Items.Count; index++)
		{
			if ((profile.ShopSettings.Items[index]?.ItemType ?? 0) > ItemID.None)
				return true;
		}

		return false;
	}

	private static List<string> GetConfiguredDialogueLines(DripSavedNpcProfile profile)
	{
		var lines = new List<string>();
		if (profile.DialogueSettings?.Lines != null)
		{
			for (int index = 0; index < profile.DialogueSettings.Lines.Count; index++)
			{
				string line = profile.DialogueSettings.Lines[index];
				if (!string.IsNullOrWhiteSpace(line))
					lines.Add(line);
			}
		}

		if (lines.Count == 0 && !string.IsNullOrWhiteSpace(profile.AttackSettings.TownChatText))
			lines.Add(profile.AttackSettings.TownChatText);

		return lines;
	}
}
