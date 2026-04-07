using System;
using System.Collections.Generic;
using System.Linq;
using NPCForge.Exporting;
using NPCForge.Rendering;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NPCForge.Core;

public enum DripSavedNpcRole
{
	Enemy,
	TownGuide,
}

public static class DripNpcIdentity
{
	public static DripSavedNpcRole GetRole(DripNpcTemplateId template)
	{
		return template == DripNpcTemplateId.Guide ? DripSavedNpcRole.TownGuide : DripSavedNpcRole.Enemy;
	}

	public static string GetLabel(DripNpcTemplateId template)
	{
		return GetRole(template) == DripSavedNpcRole.TownGuide ? "Town NPC" : "Enemy";
	}
}

public static class DripNpcAttackDefaults
{
	public static int GetEnemyAttackCooldown(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.Throw => 72,
			DripNpcAttackStyle.Shoot => 62,
			DripNpcAttackStyle.Magic => 78,
			DripNpcAttackStyle.Swing => 44,
			_ => 80,
		};
	}

	public static int GetEnemyAttackVisualTime(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.Throw => 16,
			DripNpcAttackStyle.Shoot => 16,
			DripNpcAttackStyle.Magic => 18,
			DripNpcAttackStyle.Swing => 14,
			_ => 0,
		};
	}

	public static float GetProjectileSpeed(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.Throw => 8.5f,
			DripNpcAttackStyle.Shoot => 10.5f,
			DripNpcAttackStyle.Magic => 8f,
			_ => 9f,
		};
	}

	public static int GetTownAttackCooldown(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.Throw => 18,
			DripNpcAttackStyle.Shoot => 12,
			DripNpcAttackStyle.Magic => 26,
			DripNpcAttackStyle.Swing => 16,
			_ => 22,
		};
	}

	public static int GetTownRandomExtraCooldown(DripNpcAttackStyle style)
	{
		return style == DripNpcAttackStyle.Magic ? 18 : 10;
	}

	public static int GetTownProjectileDelay(DripNpcAttackStyle style)
	{
		return style == DripNpcAttackStyle.Throw ? 2 : 1;
	}

	public static float GetTownGravityCorrection(DripNpcAttackStyle style)
	{
		return style == DripNpcAttackStyle.Throw ? 0.14f : 0f;
	}

	public static float GetTownRandomOffset(DripNpcAttackStyle style)
	{
		return style == DripNpcAttackStyle.Throw ? 1f : 0.5f;
	}
}

public enum DripNpcAttackStyle
{
	None,
	Throw,
	Shoot,
	Magic,
	Swing,
}

public sealed class DripVisualStateData
{
	public int[] ArmorTypes { get; set; } = new int[20];
	public int[] DyeTypes { get; set; } = new int[10];
	public int[] ColorSelections { get; set; } = new int[7];
	public int Direction { get; set; } = 1;
	public bool IsMale { get; set; } = true;
	public int HairStyle { get; set; }
	public int HeldItemType { get; set; }
	public DripNpcTemplateId NpcTemplate { get; set; } = DripNpcTemplateId.Guide;
	public float Zoom { get; set; } = 2.35f;
}

public sealed class DripEnemySpawnSettings
{
	public bool Enabled { get; set; } = true;
	public float SpawnWeight { get; set; } = 0.12f;
	public bool RequireHardmode { get; set; }
	public bool AllowDay { get; set; } = true;
	public bool AllowNight { get; set; } = true;
	public bool Surface { get; set; } = true;
	public bool Sky { get; set; }
	public bool Underground { get; set; } = false;
	public bool Underworld { get; set; }
	public bool Forest { get; set; } = true;
	public bool Desert { get; set; }
	public bool Snow { get; set; }
	public bool Jungle { get; set; }
	public bool Hallow { get; set; }
	public bool Corruption { get; set; }
	public bool Crimson { get; set; }
	public bool Dungeon { get; set; }
	public bool Mushroom { get; set; }
	public bool Meteor { get; set; }
	public bool Granite { get; set; }
	public bool Marble { get; set; }
	public bool Hive { get; set; }
	public bool Graveyard { get; set; }
}

public sealed class DripTownSpawnSettings
{
	public bool Enabled { get; set; } = true;
	public bool ActiveTownProfile { get; set; }
	public bool RequireBoss1Defeated { get; set; }
	public bool RequireBoss3Defeated { get; set; }
	public bool RequireHardmode { get; set; }
	public bool RequireForestHousing { get; set; }
}

public sealed class DripNpcDefaultsSettings
{
	public const int StandardWidth = 18;
	public const int StandardHeight = 40;
	public const float StandardNpcSlots = 1f;

	public int Width { get; set; } = StandardWidth;
	public int Height { get; set; } = StandardHeight;
	public float NpcSlots { get; set; } = StandardNpcSlots;
	public float SpriteScale { get; set; } = 1f;
	public bool NoGravity { get; set; }
	public bool NoTileCollide { get; set; }
	public bool LavaImmune { get; set; }
}

public sealed class DripNpcDropEntry
{
	public int ItemType { get; set; }
	public int MinStack { get; set; } = 1;
	public int MaxStack { get; set; } = 1;
	public int ChanceDenominator { get; set; } = 1;
}

public sealed class DripNpcLootSettings
{
	public int Money { get; set; }
	public List<DripNpcDropEntry> ItemDrops { get; set; } =
	[
		new DripNpcDropEntry(),
		new DripNpcDropEntry(),
		new DripNpcDropEntry(),
	];
}

public sealed class DripNpcAudioSettings
{
	public string HitSoundKey { get; set; } = "NPCHit1";
	public string DeathSoundKey { get; set; } = "NPCDeath1";
	public string SpawnSoundKey { get; set; } = string.Empty;
	public string AttackSoundKey { get; set; } = string.Empty;
}

public sealed class DripNpcShopEntry
{
	public int ItemType { get; set; }
}

public sealed class DripNpcShopSettings
{
	public const int SlotCount = 8;

	public List<DripNpcShopEntry> Items { get; set; } =
	[
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
		new DripNpcShopEntry(),
	];
}

public sealed class DripNpcDialogueSettings
{
	public const int LineCount = 6;

	public List<string> Lines { get; set; } =
	[
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
	];
}

public sealed class DripNpcAttackSettings
{
	public float ProjectileSpeed { get; set; } = 10f;
	public int EnemyAttackCooldown { get; set; } = 62;
	public int EnemyAttackVisualTime { get; set; } = 16;
	public int TownAttackTime { get; set; } = 34;
	public int TownAttackAverageChance { get; set; } = 30;
	public int TownDangerDetectRange { get; set; } = 700;
	public int TownAttackCooldown { get; set; } = 12;
	public int TownRandomExtraCooldown { get; set; } = 10;
	public int TownProjectileDelay { get; set; } = 1;
	public float TownGravityCorrection { get; set; }
	public float TownRandomOffset { get; set; } = 0.5f;
	public float TownAuraLightMultiplier { get; set; } = 1f;
	public int TownSwingItemWidth { get; set; } = 34;
	public int TownSwingItemHeight { get; set; } = 34;
	public bool TownInBetweenShots { get; set; }
	public int TownHatOffsetY { get; set; } = 2;
	public string TownChatText { get; set; } = string.Empty;
}

public sealed class DripNpcEnemyAttackOverride
{
	public string Key { get; set; } = string.Empty;
	public string Label { get; set; } = "Attack";
	public DripNpcAttackStyle Style { get; set; } = DripNpcAttackStyle.None;
	public bool UsesProjectile { get; set; }
	public int ProjectileType { get; set; }
	public int Damage { get; set; }
	public float ProjectileSpeed { get; set; }
	public int Cooldown { get; set; }
	public int VisualTime { get; set; }
	public float ProjectileScale { get; set; } = 1f;
}

public sealed class DripSavedNpcProfile
{
	public string Id { get; set; } = string.Empty;
	public string DisplayName { get; set; } = "Saved Drip NPC";
	public DripSavedNpcRole Role { get; set; } = DripSavedNpcRole.Enemy;
	public DripNpcTemplateId Template { get; set; } = DripNpcTemplateId.Guide;
	public int InheritVanillaNpcId { get; set; } = NPCID.Guide;
	public int ProjectileType { get; set; }
	public DripNpcAttackStyle AttackStyle { get; set; } = DripNpcAttackStyle.None;
	public int MaxLife { get; set; } = 250;
	public int Damage { get; set; } = 22;
	public int Defense { get; set; } = 10;
	public float KnockBackResist { get; set; } = 0.3f;
	public int Value { get; set; } = 250;
	public int FrameCount { get; set; }
	public int FrameWidth { get; set; }
	public int FrameHeight { get; set; }
	public string SheetFileName { get; set; } = "sheet.png";
	public string HeadFileName { get; set; } = "head.png";
	public int PackagedSlotIndex { get; set; }
	public DripEnemySpawnSettings EnemySpawn { get; set; } = new();
	public DripTownSpawnSettings TownSpawn { get; set; } = new();
	public DripNpcDefaultsSettings RuntimeDefaults { get; set; } = new();
	public DripNpcAttackSettings AttackSettings { get; set; } = new();
	public List<DripNpcEnemyAttackOverride> EnemyAttacks { get; set; } = new();
	public DripNpcLootSettings LootSettings { get; set; } = new();
	public DripNpcAudioSettings AudioSettings { get; set; } = new();
	public DripNpcShopSettings ShopSettings { get; set; } = new();
	public DripNpcDialogueSettings DialogueSettings { get; set; } = new();
	public DripVisualStateData VisualState { get; set; } = new();
	public DateTime SavedUtc { get; set; } = DateTime.UtcNow;

	public string GetSheetPath()
	{
		return DripSavedNpcStore.GetSheetPath(Id, SheetFileName);
	}

	public string GetHeadPath()
	{
		return DripSavedNpcStore.GetHeadPath(Id, HeadFileName);
	}

	public bool IsTownProfile => DripNpcIdentity.GetRole(Template) == DripSavedNpcRole.TownGuide;

	public void NormalizeRuntimeIdentity()
	{
		DripNpcTemplateRuntimeDefinition definition = DripNpcTemplateRuntimeCatalog.Get(Template);
		Role = DripNpcIdentity.GetRole(Template);
		InheritVanillaNpcId = definition.VanillaNpcId;
		AttackStyle = definition.DefaultAttackStyle;
		FrameCount = definition.VanillaFrameCount;
		FrameWidth = FrameWidth > 0 ? FrameWidth : DripNpcSheetCatalog.SheetFrameWidth;
		FrameHeight = FrameHeight > 0 ? FrameHeight : DripNpcSheetCatalog.SheetFrameHeight;
		EnemyAttacks = DripNpcEnemyAttackCatalog.NormalizeOverrides(Template, EnemyAttacks, Damage, ProjectileType, AttackSettings);
		ShopSettings = NormalizeShopSettings(ShopSettings);
		DialogueSettings = NormalizeDialogueSettings(DialogueSettings, AttackSettings.TownChatText);
	}

	private static DripNpcShopSettings NormalizeShopSettings(DripNpcShopSettings? settings)
	{
		settings ??= new DripNpcShopSettings();
		settings.Items ??= new List<DripNpcShopEntry>();

		while (settings.Items.Count < DripNpcShopSettings.SlotCount)
			settings.Items.Add(new DripNpcShopEntry());

		if (settings.Items.Count > DripNpcShopSettings.SlotCount)
			settings.Items.RemoveRange(DripNpcShopSettings.SlotCount, settings.Items.Count - DripNpcShopSettings.SlotCount);

		for (int index = 0; index < settings.Items.Count; index++)
			settings.Items[index] ??= new DripNpcShopEntry();

		return settings;
	}

	private static DripNpcDialogueSettings NormalizeDialogueSettings(DripNpcDialogueSettings? settings, string? legacyFirstLine)
	{
		settings ??= new DripNpcDialogueSettings();
		settings.Lines ??= new List<string>();

		if (settings.Lines.Count == 0 && !string.IsNullOrWhiteSpace(legacyFirstLine))
			settings.Lines.Add(legacyFirstLine.Trim());

		while (settings.Lines.Count < DripNpcDialogueSettings.LineCount)
			settings.Lines.Add(string.Empty);

		if (settings.Lines.Count > DripNpcDialogueSettings.LineCount)
			settings.Lines.RemoveRange(DripNpcDialogueSettings.LineCount, settings.Lines.Count - DripNpcDialogueSettings.LineCount);

		for (int index = 0; index < settings.Lines.Count; index++)
			settings.Lines[index] = settings.Lines[index]?.Trim() ?? string.Empty;

		if (!string.IsNullOrWhiteSpace(legacyFirstLine))
			settings.Lines[0] = legacyFirstLine.Trim();

		return settings;
	}
}

public sealed class DripNpcBuildState
{
	private string currentProfileId = string.Empty;
	private int preferredPackagedSlotIndex;
	private DripSavedNpcRole slotRole = DripSavedNpcRole.Enemy;
	private DripNpcTemplateId syncedTemplate = DripNpcTemplateId.Guide;

	public string CurrentProfileId => currentProfileId;
	public string DisplayName { get; private set; } = "Saved Drip NPC";
	public int PreferredPackagedSlotIndex => preferredPackagedSlotIndex;
	public DripSavedNpcRole Role { get; private set; } = DripSavedNpcRole.Enemy;
	public DripSavedNpcRole SlotRole => slotRole;
	public int ProjectileType { get; private set; }
	public DripNpcAttackStyle AttackStyle { get; private set; } = DripNpcAttackStyle.None;
	public int MaxLife { get; private set; } = 250;
	public int Damage { get; private set; } = 22;
	public int Defense { get; private set; } = 10;
	public float KnockBackResist { get; private set; } = 0.3f;
	public int Value { get; private set; } = 250;
	public DripEnemySpawnSettings EnemySpawn { get; } = new();
	public DripTownSpawnSettings TownSpawn { get; } = new();
	public DripNpcDefaultsSettings RuntimeDefaults { get; } = new();
	public DripNpcAttackSettings AttackSettings { get; } = new();
	public List<DripNpcEnemyAttackOverride> EnemyAttacks { get; } = new();
	public DripNpcLootSettings LootSettings { get; } = new();
	public DripNpcAudioSettings AudioSettings { get; } = new();
	public DripNpcShopSettings ShopSettings { get; } = new();
	public DripNpcDialogueSettings DialogueSettings { get; } = new();

	public void ApplyTemplateDefaults(DripNpcTemplateId template)
	{
		DripNpcTemplateRuntimeDefinition definition = DripNpcTemplateRuntimeCatalog.Get(template);
		syncedTemplate = template;
		AttackStyle = definition.DefaultAttackStyle;
		Role = DripNpcIdentity.GetRole(template);
		slotRole = Role;

		if (string.IsNullOrWhiteSpace(DisplayName) || DisplayName == "Saved Drip NPC")
			DisplayName = definition.DefaultDisplayName;

		MaxLife = definition.DefaultLife;
		Damage = definition.DefaultDamage;
		Defense = definition.DefaultDefense;
		KnockBackResist = definition.DefaultKnockBackResist;
		Value = definition.DefaultValue;
		ResetRuntimeDefaults();
		ResetAttackSettings(AttackStyle);
		SyncEnemyAttackOverrides(template, preserveExisting: false);
	}

	public string EnsureProfileId()
	{
		if (string.IsNullOrWhiteSpace(currentProfileId))
			currentProfileId = DripSavedNpcStore.CreateNewProfileId();

		return currentProfileId;
	}

	public DripSavedNpcProfile CreateProfile(DripEditorSession session, DripExportResult exportResult, string sheetFileName, string? headFileName = null)
	{
		string id = string.IsNullOrWhiteSpace(currentProfileId) ? DripSavedNpcStore.CreateNewProfileId() : currentProfileId;
		currentProfileId = id;
		int packagedSlotIndex = preferredPackagedSlotIndex > 0 ? preferredPackagedSlotIndex : GetExistingPackagedSlotIndex(id);

		DripNpcTemplateRuntimeDefinition definition = DripNpcTemplateRuntimeCatalog.Get(session.NpcTemplate);
		DripSavedNpcRole effectiveRole = DripNpcIdentity.GetRole(session.NpcTemplate);
		DripNpcAttackStyle effectiveAttackStyle = definition.DefaultAttackStyle;
		Role = effectiveRole;
		return new DripSavedNpcProfile
		{
			Id = id,
			DisplayName = string.IsNullOrWhiteSpace(DisplayName) ? definition.DefaultDisplayName : DisplayName.Trim(),
			Role = effectiveRole,
			Template = session.NpcTemplate,
			InheritVanillaNpcId = definition.VanillaNpcId,
			ProjectileType = effectiveAttackStyle is DripNpcAttackStyle.Throw or DripNpcAttackStyle.Shoot or DripNpcAttackStyle.Magic ? ProjectileType : 0,
			AttackStyle = effectiveAttackStyle,
			MaxLife = Math.Max(5, MaxLife),
			Damage = Math.Max(0, Damage),
			Defense = Math.Max(0, Defense),
			KnockBackResist = Math.Clamp(KnockBackResist, 0f, 1f),
			Value = Math.Max(0, Value),
			FrameCount = exportResult.FrameCount,
			FrameWidth = exportResult.FrameWidth,
			FrameHeight = exportResult.FrameHeight,
			SheetFileName = sheetFileName,
			HeadFileName = string.IsNullOrWhiteSpace(headFileName) ? "head.png" : headFileName,
			PackagedSlotIndex = packagedSlotIndex,
			EnemySpawn = CloneEnemySpawn(),
			TownSpawn = CloneTownSpawn(),
			RuntimeDefaults = CloneRuntimeDefaults(),
			AttackSettings = CloneAttackSettings(),
			EnemyAttacks = CloneEnemyAttacks(),
			LootSettings = CloneLootSettings(),
			AudioSettings = CloneAudioSettings(),
			ShopSettings = CloneShopSettings(),
			DialogueSettings = CloneDialogueSettings(),
			VisualState = session.CreateVisualState(),
			SavedUtc = DateTime.UtcNow,
		};
	}

	public void LoadFromProfile(DripSavedNpcProfile profile)
	{
		DripNpcTemplateRuntimeDefinition definition = DripNpcTemplateRuntimeCatalog.Get(profile.Template);
		DripNpcAttackStyle effectiveAttackStyle = definition.DefaultAttackStyle;
		syncedTemplate = profile.Template;
		currentProfileId = profile.Id ?? string.Empty;
		preferredPackagedSlotIndex = Math.Max(0, profile.PackagedSlotIndex);
		DisplayName = string.IsNullOrWhiteSpace(profile.DisplayName) ? "Saved Drip NPC" : profile.DisplayName;
		Role = DripNpcIdentity.GetRole(profile.Template);
		slotRole = Role;
		ProjectileType = effectiveAttackStyle is DripNpcAttackStyle.Throw or DripNpcAttackStyle.Shoot or DripNpcAttackStyle.Magic ? profile.ProjectileType : 0;
		AttackStyle = effectiveAttackStyle;
		MaxLife = Math.Max(5, profile.MaxLife);
		Damage = Math.Max(0, profile.Damage);
		Defense = Math.Max(0, profile.Defense);
		KnockBackResist = Math.Clamp(profile.KnockBackResist, 0f, 1f);
		Value = Math.Max(0, profile.Value);
		CopyEnemySpawn(profile.EnemySpawn);
		CopyTownSpawn(profile.TownSpawn);
		CopyRuntimeDefaults(profile.RuntimeDefaults);
		CopyAttackSettings(profile.AttackSettings, effectiveAttackStyle);
		CopyEnemyAttacks(profile.EnemyAttacks, profile.Template, profile.Damage, profile.ProjectileType, profile.AttackSettings);
		CopyLootSettings(profile.LootSettings);
		CopyAudioSettings(profile.AudioSettings);
		CopyShopSettings(profile.ShopSettings);
		CopyDialogueSettings(profile.DialogueSettings, profile.AttackSettings.TownChatText);
	}

	public void ResetForNewProfile(DripEditorSession session)
	{
		currentProfileId = string.Empty;
		preferredPackagedSlotIndex = 0;
		DisplayName = "Saved Drip NPC";
		ProjectileType = 0;
		Role = DripNpcIdentity.GetRole(session.NpcTemplate);
		slotRole = Role;
		EnemySpawn.Enabled = true;
		EnemySpawn.SpawnWeight = 0.12f;
		EnemySpawn.RequireHardmode = false;
		EnemySpawn.AllowDay = true;
		EnemySpawn.AllowNight = true;
		EnemySpawn.Surface = true;
		EnemySpawn.Sky = false;
		EnemySpawn.Underground = false;
		EnemySpawn.Underworld = false;
		EnemySpawn.Forest = true;
		EnemySpawn.Desert = false;
		EnemySpawn.Snow = false;
		EnemySpawn.Jungle = false;
		EnemySpawn.Hallow = false;
		EnemySpawn.Corruption = false;
		EnemySpawn.Crimson = false;
		EnemySpawn.Dungeon = false;
		EnemySpawn.Mushroom = false;
		EnemySpawn.Meteor = false;
		EnemySpawn.Granite = false;
		EnemySpawn.Marble = false;
		EnemySpawn.Hive = false;
		EnemySpawn.Graveyard = false;
		TownSpawn.Enabled = true;
		TownSpawn.ActiveTownProfile = false;
		TownSpawn.RequireBoss1Defeated = false;
		TownSpawn.RequireBoss3Defeated = false;
		TownSpawn.RequireHardmode = false;
		TownSpawn.RequireForestHousing = false;
		ResetRuntimeDefaults();
		ResetAttackSettings(AttackStyle);
		EnemyAttacks.Clear();
		ResetLootSettings();
		ResetAudioSettings();
		ResetShopSettings();
		ResetDialogueSettings();
		ApplyTemplateDefaults(session.NpcTemplate);
	}

	public void SetPreferredPackagedSlot(bool isTownSlot, int slotIndex)
	{
		preferredPackagedSlotIndex = Math.Max(0, slotIndex);
		slotRole = isTownSlot ? DripSavedNpcRole.TownGuide : DripSavedNpcRole.Enemy;
	}

	public DripNpcTemplateId NormalizeTemplateForSlot(DripNpcTemplateId template)
	{
		return DripNpcTemplateCatalog.MatchesRole(template, slotRole)
			? template
			: DripNpcTemplateCatalog.GetDefaultForRole(slotRole).Id;
	}

	public void SetDisplayName(string name)
	{
		DisplayName = string.IsNullOrWhiteSpace(name) ? "Saved Drip NPC" : name.Trim();
	}

	public void SetProjectileType(int projectileType)
	{
		ProjectileType = Math.Max(0, projectileType);
	}

	public IReadOnlyList<DripNpcEnemyAttackOverride> GetEnemyAttacks()
	{
		return EnemyAttacks;
	}

	public DripNpcEnemyAttackOverride GetEnemyAttack(int index)
	{
		return index >= 0 && index < EnemyAttacks.Count ? EnemyAttacks[index] : new DripNpcEnemyAttackOverride();
	}

	public void SetEnemyAttackProjectileType(int index, int projectileType)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return;

		EnemyAttacks[index].ProjectileType = Math.Max(0, projectileType);
		if (index == 0)
			ProjectileType = EnemyAttacks[index].UsesProjectile ? EnemyAttacks[index].ProjectileType : 0;
	}

	public void StepEnemyAttackDamage(int index, int delta)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return;

		EnemyAttacks[index].Damage = Math.Max(0, EnemyAttacks[index].Damage + delta * 5);
		if (!EnemyAttacks[index].UsesProjectile)
			Damage = EnemyAttacks[index].Damage;
	}

	public void StepEnemyAttackProjectileSpeed(int index, int delta)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return;

		EnemyAttacks[index].ProjectileSpeed = Math.Clamp(EnemyAttacks[index].ProjectileSpeed + delta * 0.5f, 0f, 30f);
		if (index == 0)
			AttackSettings.ProjectileSpeed = EnemyAttacks[index].ProjectileSpeed;
	}

	public void StepEnemyAttackCooldown(int index, int delta)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return;

		EnemyAttacks[index].Cooldown = Math.Clamp(EnemyAttacks[index].Cooldown + delta * 2, 0, 600);
		if (index == 0)
			AttackSettings.EnemyAttackCooldown = EnemyAttacks[index].Cooldown;
	}

	public void StepEnemyAttackVisualTime(int index, int delta)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return;

		EnemyAttacks[index].VisualTime = Math.Clamp(EnemyAttacks[index].VisualTime + delta, 0, 120);
		if (index == 0)
			AttackSettings.EnemyAttackVisualTime = EnemyAttacks[index].VisualTime;
	}

	public void StepEnemyAttackProjectileScale(int index, int delta)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return;

		EnemyAttacks[index].ProjectileScale = Math.Clamp(EnemyAttacks[index].ProjectileScale + delta * 0.05f, 0.25f, 4f);
	}

	public string GetEnemyAttackProjectileLabel(int index)
	{
		if (index < 0 || index >= EnemyAttacks.Count)
			return "Nothing";

		DripNpcEnemyAttackOverride attack = EnemyAttacks[index];
		if (!attack.UsesProjectile)
			return "No projectile";

		if (attack.ProjectileType <= 0)
			return "Keep vanilla";

		return DripProjectileCatalog.GetEntry(attack.ProjectileType)?.Name ?? $"Projectile #{attack.ProjectileType}";
	}

	public string GetEnemyAttackDamageLabel(int index)
	{
		return index >= 0 && index < EnemyAttacks.Count ? EnemyAttacks[index].Damage.ToString() : "0";
	}

	public string GetEnemyAttackProjectileSpeedLabel(int index)
	{
		return index >= 0 && index < EnemyAttacks.Count ? $"{EnemyAttacks[index].ProjectileSpeed:0.0}" : "0.0";
	}

	public string GetEnemyAttackCooldownLabel(int index)
	{
		return index >= 0 && index < EnemyAttacks.Count ? EnemyAttacks[index].Cooldown.ToString() : "0";
	}

	public string GetEnemyAttackVisualTimeLabel(int index)
	{
		return index >= 0 && index < EnemyAttacks.Count ? EnemyAttacks[index].VisualTime.ToString() : "0";
	}

	public string GetEnemyAttackProjectileScaleLabel(int index)
	{
		return index >= 0 && index < EnemyAttacks.Count ? $"{EnemyAttacks[index].ProjectileScale:0.00}x" : "1.00x";
	}

	public void SyncTemplateIdentity(DripNpcTemplateId template)
	{
		template = NormalizeTemplateForSlot(template);
		Role = DripNpcIdentity.GetRole(template);
		DripNpcTemplateRuntimeDefinition definition = DripNpcTemplateRuntimeCatalog.Get(template);
		if (AttackStyle != definition.DefaultAttackStyle)
		{
			AttackStyle = definition.DefaultAttackStyle;
			ResetAttackSettings(AttackStyle);
			if (AttackStyle is not (DripNpcAttackStyle.Throw or DripNpcAttackStyle.Shoot or DripNpcAttackStyle.Magic))
				ProjectileType = 0;
		}

		if (syncedTemplate == template)
			return;

		DripNpcTemplateRuntimeDefinition previousDefinition = DripNpcTemplateRuntimeCatalog.Get(syncedTemplate);
		bool useTemplateDisplayName = string.IsNullOrWhiteSpace(DisplayName)
			|| DisplayName == "Saved Drip NPC"
			|| DisplayName == previousDefinition.DefaultDisplayName;

		syncedTemplate = template;
		AttackStyle = definition.DefaultAttackStyle;
		ResetAttackSettings(AttackStyle);
		ProjectileType = 0;
		SyncEnemyAttackOverrides(template, preserveExisting: true);

		if (useTemplateDisplayName)
			DisplayName = definition.DefaultDisplayName;
	}

	public void SetTownChatText(string text)
	{
		string normalized = string.IsNullOrWhiteSpace(text) ? string.Empty : text.Trim();
		AttackSettings.TownChatText = normalized;
		EnsureDialogueSlots();
		DialogueSettings.Lines[0] = normalized;
	}

	public void SetDialogueLine(int lineIndex, string text)
	{
		EnsureDialogueSlots();
		int clampedIndex = Math.Clamp(lineIndex, 0, DripNpcDialogueSettings.LineCount - 1);
		string normalized = string.IsNullOrWhiteSpace(text) ? string.Empty : text.Trim();
		DialogueSettings.Lines[clampedIndex] = normalized;
		if (clampedIndex == 0)
			AttackSettings.TownChatText = normalized;
	}

	public string GetDialogueLine(int lineIndex)
	{
		EnsureDialogueSlots();
		int clampedIndex = Math.Clamp(lineIndex, 0, DripNpcDialogueSettings.LineCount - 1);
		return DialogueSettings.Lines[clampedIndex];
	}

	public IReadOnlyList<string> GetDialogueLines()
	{
		EnsureDialogueSlots();
		return DialogueSettings.Lines;
	}

	public void StepRuntimeStat(DripRuntimeStat stat, int delta)
	{
		switch (stat)
		{
		case DripRuntimeStat.Width:
			RuntimeDefaults.Width = Math.Clamp(RuntimeDefaults.Width + delta * 2, 12, 80);
			break;
		case DripRuntimeStat.Height:
			RuntimeDefaults.Height = Math.Clamp(RuntimeDefaults.Height + delta * 2, 24, 120);
			break;
		case DripRuntimeStat.NpcSlots:
			RuntimeDefaults.NpcSlots = Math.Clamp(RuntimeDefaults.NpcSlots + delta * 0.1f, 0.5f, 4f);
			break;
		case DripRuntimeStat.SpriteScale:
			RuntimeDefaults.SpriteScale = Math.Clamp(RuntimeDefaults.SpriteScale + delta * 0.05f, 0.5f, 2.5f);
			break;
		}
	}

	public void ToggleRuntimeFlag(DripRuntimeFlag flag)
	{
		switch (flag)
		{
		case DripRuntimeFlag.NoGravity:
			RuntimeDefaults.NoGravity = !RuntimeDefaults.NoGravity;
			break;
		case DripRuntimeFlag.NoTileCollide:
			RuntimeDefaults.NoTileCollide = !RuntimeDefaults.NoTileCollide;
			break;
		case DripRuntimeFlag.LavaImmune:
			RuntimeDefaults.LavaImmune = !RuntimeDefaults.LavaImmune;
			break;
		}
	}

	public string GetRuntimeStatLabel(DripRuntimeStat stat)
	{
		return stat switch
		{
			DripRuntimeStat.Width => RuntimeDefaults.Width.ToString(),
			DripRuntimeStat.Height => RuntimeDefaults.Height.ToString(),
			DripRuntimeStat.NpcSlots => $"{RuntimeDefaults.NpcSlots:0.0}",
			DripRuntimeStat.SpriteScale => $"{RuntimeDefaults.SpriteScale:0.00}x",
			_ => string.Empty,
		};
	}

	public void StepAttackSetting(DripAttackSetting stat, int delta)
	{
		switch (stat)
		{
		case DripAttackSetting.ProjectileSpeed:
			AttackSettings.ProjectileSpeed = Math.Clamp(AttackSettings.ProjectileSpeed + delta * 0.5f, 0f, 30f);
			break;
		case DripAttackSetting.EnemyAttackCooldown:
			AttackSettings.EnemyAttackCooldown = Math.Clamp(AttackSettings.EnemyAttackCooldown + delta * 2, 0, 600);
			break;
		case DripAttackSetting.EnemyAttackVisualTime:
			AttackSettings.EnemyAttackVisualTime = Math.Clamp(AttackSettings.EnemyAttackVisualTime + delta, 0, 120);
			break;
		case DripAttackSetting.TownAttackTime:
			AttackSettings.TownAttackTime = Math.Clamp(AttackSettings.TownAttackTime + delta * 2, 1, 180);
			break;
		case DripAttackSetting.TownAttackAverageChance:
			AttackSettings.TownAttackAverageChance = Math.Clamp(AttackSettings.TownAttackAverageChance + delta * 2, 1, 120);
			break;
		case DripAttackSetting.TownDangerDetectRange:
			AttackSettings.TownDangerDetectRange = Math.Clamp(AttackSettings.TownDangerDetectRange + delta * 20, 60, 2000);
			break;
		case DripAttackSetting.TownAttackCooldown:
			AttackSettings.TownAttackCooldown = Math.Clamp(AttackSettings.TownAttackCooldown + delta, 1, 180);
			break;
		case DripAttackSetting.TownRandomExtraCooldown:
			AttackSettings.TownRandomExtraCooldown = Math.Clamp(AttackSettings.TownRandomExtraCooldown + delta, 0, 180);
			break;
		case DripAttackSetting.TownProjectileDelay:
			AttackSettings.TownProjectileDelay = Math.Clamp(AttackSettings.TownProjectileDelay + delta, 0, 60);
			break;
		case DripAttackSetting.TownGravityCorrection:
			AttackSettings.TownGravityCorrection = Math.Clamp(AttackSettings.TownGravityCorrection + delta * 0.02f, 0f, 1f);
			break;
		case DripAttackSetting.TownRandomOffset:
			AttackSettings.TownRandomOffset = Math.Clamp(AttackSettings.TownRandomOffset + delta * 0.1f, 0f, 8f);
			break;
		case DripAttackSetting.TownAuraLightMultiplier:
			AttackSettings.TownAuraLightMultiplier = Math.Clamp(AttackSettings.TownAuraLightMultiplier + delta * 0.1f, 0f, 4f);
			break;
		case DripAttackSetting.TownSwingItemWidth:
			AttackSettings.TownSwingItemWidth = Math.Clamp(AttackSettings.TownSwingItemWidth + delta * 2, 10, 120);
			break;
		case DripAttackSetting.TownSwingItemHeight:
			AttackSettings.TownSwingItemHeight = Math.Clamp(AttackSettings.TownSwingItemHeight + delta * 2, 10, 120);
			break;
		case DripAttackSetting.TownHatOffsetY:
			AttackSettings.TownHatOffsetY = Math.Clamp(AttackSettings.TownHatOffsetY + delta, -20, 40);
			break;
		}
	}

	public void ToggleAttackFlag(DripAttackFlag flag)
	{
		if (flag == DripAttackFlag.TownInBetweenShots)
			AttackSettings.TownInBetweenShots = !AttackSettings.TownInBetweenShots;
	}

	public string GetAttackSettingLabel(DripAttackSetting stat)
	{
		return stat switch
		{
			DripAttackSetting.ProjectileSpeed => $"{AttackSettings.ProjectileSpeed:0.0}",
			DripAttackSetting.EnemyAttackCooldown => AttackSettings.EnemyAttackCooldown.ToString(),
			DripAttackSetting.EnemyAttackVisualTime => AttackSettings.EnemyAttackVisualTime.ToString(),
			DripAttackSetting.TownAttackTime => AttackSettings.TownAttackTime.ToString(),
			DripAttackSetting.TownAttackAverageChance => AttackSettings.TownAttackAverageChance.ToString(),
			DripAttackSetting.TownDangerDetectRange => AttackSettings.TownDangerDetectRange.ToString(),
			DripAttackSetting.TownAttackCooldown => AttackSettings.TownAttackCooldown.ToString(),
			DripAttackSetting.TownRandomExtraCooldown => AttackSettings.TownRandomExtraCooldown.ToString(),
			DripAttackSetting.TownProjectileDelay => AttackSettings.TownProjectileDelay.ToString(),
			DripAttackSetting.TownGravityCorrection => $"{AttackSettings.TownGravityCorrection:0.00}",
			DripAttackSetting.TownRandomOffset => $"{AttackSettings.TownRandomOffset:0.0}",
			DripAttackSetting.TownAuraLightMultiplier => $"{AttackSettings.TownAuraLightMultiplier:0.0}",
			DripAttackSetting.TownSwingItemWidth => AttackSettings.TownSwingItemWidth.ToString(),
			DripAttackSetting.TownSwingItemHeight => AttackSettings.TownSwingItemHeight.ToString(),
			DripAttackSetting.TownHatOffsetY => AttackSettings.TownHatOffsetY.ToString(),
			_ => string.Empty,
		};
	}

	public void StepStat(DripBuildStat stat, int delta)
	{
		switch (stat)
		{
		case DripBuildStat.MaxLife:
			MaxLife = Math.Max(5, MaxLife + delta * 25);
			break;
		case DripBuildStat.Damage:
			Damage = Math.Max(0, Damage + delta * 5);
			break;
		case DripBuildStat.Defense:
			Defense = Math.Max(0, Defense + delta * 2);
			break;
		case DripBuildStat.KnockBackResist:
			KnockBackResist = Math.Clamp(KnockBackResist + delta * 0.05f, 0f, 1f);
			break;
		case DripBuildStat.Value:
			Value = Math.Max(0, Value + delta * 50);
			break;
		case DripBuildStat.SpawnWeight:
			EnemySpawn.SpawnWeight = Math.Clamp(EnemySpawn.SpawnWeight + delta * 0.02f, 0f, 1f);
			break;
		}
	}

	public void ToggleEnemyFlag(DripEnemySpawnFlag flag)
	{
		switch (flag)
		{
		case DripEnemySpawnFlag.Enabled:
			EnemySpawn.Enabled = !EnemySpawn.Enabled;
			break;
		case DripEnemySpawnFlag.RequireHardmode:
			EnemySpawn.RequireHardmode = !EnemySpawn.RequireHardmode;
			break;
		case DripEnemySpawnFlag.AllowDay:
			EnemySpawn.AllowDay = !EnemySpawn.AllowDay;
			break;
		case DripEnemySpawnFlag.AllowNight:
			EnemySpawn.AllowNight = !EnemySpawn.AllowNight;
			break;
		case DripEnemySpawnFlag.Surface:
			EnemySpawn.Surface = !EnemySpawn.Surface;
			break;
		case DripEnemySpawnFlag.Sky:
			EnemySpawn.Sky = !EnemySpawn.Sky;
			break;
		case DripEnemySpawnFlag.Underground:
			EnemySpawn.Underground = !EnemySpawn.Underground;
			break;
		case DripEnemySpawnFlag.Underworld:
			EnemySpawn.Underworld = !EnemySpawn.Underworld;
			break;
		case DripEnemySpawnFlag.Forest:
			EnemySpawn.Forest = !EnemySpawn.Forest;
			break;
		case DripEnemySpawnFlag.Desert:
			EnemySpawn.Desert = !EnemySpawn.Desert;
			break;
		case DripEnemySpawnFlag.Snow:
			EnemySpawn.Snow = !EnemySpawn.Snow;
			break;
		case DripEnemySpawnFlag.Jungle:
			EnemySpawn.Jungle = !EnemySpawn.Jungle;
			break;
		case DripEnemySpawnFlag.Hallow:
			EnemySpawn.Hallow = !EnemySpawn.Hallow;
			break;
		case DripEnemySpawnFlag.Corruption:
			EnemySpawn.Corruption = !EnemySpawn.Corruption;
			break;
		case DripEnemySpawnFlag.Crimson:
			EnemySpawn.Crimson = !EnemySpawn.Crimson;
			break;
		case DripEnemySpawnFlag.Dungeon:
			EnemySpawn.Dungeon = !EnemySpawn.Dungeon;
			break;
		case DripEnemySpawnFlag.Mushroom:
			EnemySpawn.Mushroom = !EnemySpawn.Mushroom;
			break;
		case DripEnemySpawnFlag.Meteor:
			EnemySpawn.Meteor = !EnemySpawn.Meteor;
			break;
		case DripEnemySpawnFlag.Granite:
			EnemySpawn.Granite = !EnemySpawn.Granite;
			break;
		case DripEnemySpawnFlag.Marble:
			EnemySpawn.Marble = !EnemySpawn.Marble;
			break;
		case DripEnemySpawnFlag.Hive:
			EnemySpawn.Hive = !EnemySpawn.Hive;
			break;
		case DripEnemySpawnFlag.Graveyard:
			EnemySpawn.Graveyard = !EnemySpawn.Graveyard;
			break;
		}
	}

	public void ToggleTownFlag(DripTownSpawnFlag flag)
	{
		switch (flag)
		{
		case DripTownSpawnFlag.Enabled:
			TownSpawn.Enabled = !TownSpawn.Enabled;
			break;
		case DripTownSpawnFlag.ActiveTownProfile:
			TownSpawn.ActiveTownProfile = !TownSpawn.ActiveTownProfile;
			break;
		case DripTownSpawnFlag.RequireBoss1:
			TownSpawn.RequireBoss1Defeated = !TownSpawn.RequireBoss1Defeated;
			break;
		case DripTownSpawnFlag.RequireBoss3:
			TownSpawn.RequireBoss3Defeated = !TownSpawn.RequireBoss3Defeated;
			break;
		case DripTownSpawnFlag.RequireHardmode:
			TownSpawn.RequireHardmode = !TownSpawn.RequireHardmode;
			break;
		case DripTownSpawnFlag.RequireForestHousing:
			TownSpawn.RequireForestHousing = !TownSpawn.RequireForestHousing;
			break;
		}
	}

	public void StepDropMoney(int delta)
	{
		LootSettings.Money = Math.Clamp(LootSettings.Money + delta * 100, 0, 1000000);
	}

	public void SetShopItemType(int slotIndex, int itemType)
	{
		DripNpcShopEntry entry = GetShopEntry(slotIndex);
		entry.ItemType = Math.Max(0, itemType);
	}

	public string GetShopItemLabel(int slotIndex)
	{
		DripNpcShopEntry entry = GetShopEntry(slotIndex);
		if (entry.ItemType <= 0)
			return "Nothing";

		return DripItemCatalog.GetAllEntry(entry.ItemType)?.Name ?? $"Item #{entry.ItemType}";
	}

	public void SetDropItemType(int slotIndex, int itemType)
	{
		DripNpcDropEntry entry = GetDropEntry(slotIndex);
		entry.ItemType = Math.Max(0, itemType);
		if (entry.ItemType <= 0)
		{
			entry.MinStack = 1;
			entry.MaxStack = 1;
			entry.ChanceDenominator = 1;
		}
	}

	public void StepDropSetting(DripDropSetting setting, int slotIndex, int delta)
	{
		DripNpcDropEntry entry = GetDropEntry(slotIndex);
		switch (setting)
		{
		case DripDropSetting.MinStack:
			entry.MinStack = Math.Clamp(entry.MinStack + delta, 1, 9999);
			entry.MaxStack = Math.Max(entry.MinStack, entry.MaxStack);
			break;
		case DripDropSetting.MaxStack:
			entry.MaxStack = Math.Clamp(entry.MaxStack + delta, entry.MinStack, 9999);
			break;
		case DripDropSetting.ChanceDenominator:
			entry.ChanceDenominator = Math.Clamp(entry.ChanceDenominator + delta, 1, 250);
			break;
		}
	}

	public string GetDropItemLabel(int slotIndex)
	{
		DripNpcDropEntry entry = GetDropEntry(slotIndex);
		if (entry.ItemType <= 0)
			return "Nothing";

		DripItemEntry? foundEntry = DripItemCatalog.GetAllEntry(entry.ItemType);
		return foundEntry?.Name ?? $"Item #{entry.ItemType}";
	}

	public string GetDropSettingLabel(DripDropSetting setting, int slotIndex)
	{
		DripNpcDropEntry entry = GetDropEntry(slotIndex);
		return setting switch
		{
			DripDropSetting.MinStack => entry.MinStack.ToString(),
			DripDropSetting.MaxStack => entry.MaxStack.ToString(),
			DripDropSetting.ChanceDenominator => entry.ChanceDenominator <= 1 ? "Always" : $"1/{entry.ChanceDenominator}",
			_ => string.Empty,
		};
	}

	public void SetAudioKey(DripAudioTrigger trigger, string key)
	{
		string normalizedKey = string.IsNullOrWhiteSpace(key) ? string.Empty : key.Trim();
		switch (trigger)
		{
		case DripAudioTrigger.Hit:
			AudioSettings.HitSoundKey = normalizedKey;
			break;
		case DripAudioTrigger.Death:
			AudioSettings.DeathSoundKey = normalizedKey;
			break;
		case DripAudioTrigger.Spawn:
			AudioSettings.SpawnSoundKey = normalizedKey;
			break;
		case DripAudioTrigger.Attack:
			AudioSettings.AttackSoundKey = normalizedKey;
			break;
		}
	}

	public string GetAudioLabel(DripAudioTrigger trigger)
	{
		string key = trigger switch
		{
			DripAudioTrigger.Hit => AudioSettings.HitSoundKey,
			DripAudioTrigger.Death => AudioSettings.DeathSoundKey,
			DripAudioTrigger.Spawn => AudioSettings.SpawnSoundKey,
			DripAudioTrigger.Attack => AudioSettings.AttackSoundKey,
			_ => string.Empty,
		};

		if (string.IsNullOrWhiteSpace(key))
			return "None";

		return DripSoundCatalog.GetEntry(key)?.Label ?? key;
	}

	public string GetProjectileLabel()
	{
		return ProjectileType <= 0 ? "Nothing" : DripProjectileCatalog.GetEntry(ProjectileType)?.Name ?? $"Projectile {ProjectileType}";
	}

	public string GetRoleLabel()
	{
		return Role == DripSavedNpcRole.TownGuide ? "Town NPC" : "Enemy";
	}

	public string GetStatLabel(DripBuildStat stat)
	{
		return stat switch
		{
			DripBuildStat.MaxLife => MaxLife.ToString(),
			DripBuildStat.Damage => Damage.ToString(),
			DripBuildStat.Defense => Defense.ToString(),
			DripBuildStat.KnockBackResist => $"{KnockBackResist:0.00}",
			DripBuildStat.Value => Value.ToString(),
			DripBuildStat.SpawnWeight => $"{EnemySpawn.SpawnWeight:0.00}",
			_ => string.Empty,
		};
	}

	public string GetTownChatText()
	{
		return AttackSettings.TownChatText;
	}

	private DripEnemySpawnSettings CloneEnemySpawn()
	{
		return new DripEnemySpawnSettings
		{
			Enabled = EnemySpawn.Enabled,
			SpawnWeight = EnemySpawn.SpawnWeight,
			RequireHardmode = EnemySpawn.RequireHardmode,
			AllowDay = EnemySpawn.AllowDay,
			AllowNight = EnemySpawn.AllowNight,
			Surface = EnemySpawn.Surface,
			Sky = EnemySpawn.Sky,
			Underground = EnemySpawn.Underground,
			Underworld = EnemySpawn.Underworld,
			Forest = EnemySpawn.Forest,
			Desert = EnemySpawn.Desert,
			Snow = EnemySpawn.Snow,
			Jungle = EnemySpawn.Jungle,
			Hallow = EnemySpawn.Hallow,
			Corruption = EnemySpawn.Corruption,
			Crimson = EnemySpawn.Crimson,
			Dungeon = EnemySpawn.Dungeon,
			Mushroom = EnemySpawn.Mushroom,
			Meteor = EnemySpawn.Meteor,
			Granite = EnemySpawn.Granite,
			Marble = EnemySpawn.Marble,
			Hive = EnemySpawn.Hive,
			Graveyard = EnemySpawn.Graveyard,
		};
	}

	private DripTownSpawnSettings CloneTownSpawn()
	{
		return new DripTownSpawnSettings
		{
			Enabled = TownSpawn.Enabled,
			ActiveTownProfile = TownSpawn.ActiveTownProfile,
			RequireBoss1Defeated = TownSpawn.RequireBoss1Defeated,
			RequireBoss3Defeated = TownSpawn.RequireBoss3Defeated,
			RequireHardmode = TownSpawn.RequireHardmode,
			RequireForestHousing = TownSpawn.RequireForestHousing,
		};
	}

	private DripNpcDefaultsSettings CloneRuntimeDefaults()
	{
		return new DripNpcDefaultsSettings
		{
			Width = RuntimeDefaults.Width,
			Height = RuntimeDefaults.Height,
			NpcSlots = RuntimeDefaults.NpcSlots,
			SpriteScale = RuntimeDefaults.SpriteScale,
			NoGravity = RuntimeDefaults.NoGravity,
			NoTileCollide = RuntimeDefaults.NoTileCollide,
			LavaImmune = RuntimeDefaults.LavaImmune,
		};
	}

	private DripNpcAttackSettings CloneAttackSettings()
	{
		return new DripNpcAttackSettings
		{
			ProjectileSpeed = AttackSettings.ProjectileSpeed,
			EnemyAttackCooldown = AttackSettings.EnemyAttackCooldown,
			EnemyAttackVisualTime = AttackSettings.EnemyAttackVisualTime,
			TownAttackTime = AttackSettings.TownAttackTime,
			TownAttackAverageChance = AttackSettings.TownAttackAverageChance,
			TownDangerDetectRange = AttackSettings.TownDangerDetectRange,
			TownAttackCooldown = AttackSettings.TownAttackCooldown,
			TownRandomExtraCooldown = AttackSettings.TownRandomExtraCooldown,
			TownProjectileDelay = AttackSettings.TownProjectileDelay,
			TownGravityCorrection = AttackSettings.TownGravityCorrection,
			TownRandomOffset = AttackSettings.TownRandomOffset,
			TownAuraLightMultiplier = AttackSettings.TownAuraLightMultiplier,
			TownSwingItemWidth = AttackSettings.TownSwingItemWidth,
			TownSwingItemHeight = AttackSettings.TownSwingItemHeight,
			TownInBetweenShots = AttackSettings.TownInBetweenShots,
			TownHatOffsetY = AttackSettings.TownHatOffsetY,
			TownChatText = AttackSettings.TownChatText,
		};
	}

	private List<DripNpcEnemyAttackOverride> CloneEnemyAttacks()
	{
		var clone = new List<DripNpcEnemyAttackOverride>(EnemyAttacks.Count);
		for (int index = 0; index < EnemyAttacks.Count; index++)
		{
			DripNpcEnemyAttackOverride source = EnemyAttacks[index];
			clone.Add(new DripNpcEnemyAttackOverride
			{
				Key = source.Key,
				Label = source.Label,
				Style = source.Style,
				UsesProjectile = source.UsesProjectile,
				ProjectileType = source.ProjectileType,
				Damage = source.Damage,
				ProjectileSpeed = source.ProjectileSpeed,
				Cooldown = source.Cooldown,
				VisualTime = source.VisualTime,
				ProjectileScale = source.ProjectileScale,
			});
		}

		return clone;
	}

	private DripNpcLootSettings CloneLootSettings()
	{
		return new DripNpcLootSettings
		{
			Money = LootSettings.Money,
			ItemDrops = CloneDropEntries(LootSettings.ItemDrops),
		};
	}

	private DripNpcAudioSettings CloneAudioSettings()
	{
		return new DripNpcAudioSettings
		{
			HitSoundKey = AudioSettings.HitSoundKey,
			DeathSoundKey = AudioSettings.DeathSoundKey,
			SpawnSoundKey = AudioSettings.SpawnSoundKey,
			AttackSoundKey = AudioSettings.AttackSoundKey,
		};
	}

	private DripNpcShopSettings CloneShopSettings()
	{
		EnsureShopSlots();
		return new DripNpcShopSettings
		{
			Items = CloneShopEntries(ShopSettings.Items),
		};
	}

	private DripNpcDialogueSettings CloneDialogueSettings()
	{
		EnsureDialogueSlots();
		return new DripNpcDialogueSettings
		{
			Lines = CloneDialogueLines(DialogueSettings.Lines),
		};
	}

	private void CopyEnemySpawn(DripEnemySpawnSettings? source)
	{
		source ??= new DripEnemySpawnSettings();
		EnemySpawn.Enabled = source.Enabled;
		EnemySpawn.SpawnWeight = source.SpawnWeight;
		EnemySpawn.RequireHardmode = source.RequireHardmode;
		EnemySpawn.AllowDay = source.AllowDay;
		EnemySpawn.AllowNight = source.AllowNight;
		EnemySpawn.Surface = source.Surface;
		EnemySpawn.Sky = source.Sky;
		EnemySpawn.Underground = source.Underground;
		EnemySpawn.Underworld = source.Underworld;
		EnemySpawn.Forest = source.Forest;
		EnemySpawn.Desert = source.Desert;
		EnemySpawn.Snow = source.Snow;
		EnemySpawn.Jungle = source.Jungle;
		EnemySpawn.Hallow = source.Hallow;
		EnemySpawn.Corruption = source.Corruption;
		EnemySpawn.Crimson = source.Crimson;
		EnemySpawn.Dungeon = source.Dungeon;
		EnemySpawn.Mushroom = source.Mushroom;
		EnemySpawn.Meteor = source.Meteor;
		EnemySpawn.Granite = source.Granite;
		EnemySpawn.Marble = source.Marble;
		EnemySpawn.Hive = source.Hive;
		EnemySpawn.Graveyard = source.Graveyard;
	}

	private void CopyTownSpawn(DripTownSpawnSettings? source)
	{
		source ??= new DripTownSpawnSettings();
		TownSpawn.Enabled = source.Enabled;
		TownSpawn.ActiveTownProfile = source.ActiveTownProfile;
		TownSpawn.RequireBoss1Defeated = source.RequireBoss1Defeated;
		TownSpawn.RequireBoss3Defeated = source.RequireBoss3Defeated;
		TownSpawn.RequireHardmode = source.RequireHardmode;
		TownSpawn.RequireForestHousing = source.RequireForestHousing;
	}

	private void CopyRuntimeDefaults(DripNpcDefaultsSettings? source)
	{
		source ??= new DripNpcDefaultsSettings();
		RuntimeDefaults.Width = Math.Clamp(source.Width, 12, 80);
		RuntimeDefaults.Height = Math.Clamp(source.Height, 24, 120);
		RuntimeDefaults.NpcSlots = Math.Clamp(source.NpcSlots, 0.5f, 4f);
		RuntimeDefaults.SpriteScale = Math.Clamp(source.SpriteScale <= 0f ? 1f : source.SpriteScale, 0.5f, 2.5f);
		RuntimeDefaults.NoGravity = source.NoGravity;
		RuntimeDefaults.NoTileCollide = source.NoTileCollide;
		RuntimeDefaults.LavaImmune = source.LavaImmune;
	}

	private void CopyAttackSettings(DripNpcAttackSettings? source, DripNpcAttackStyle style)
	{
		source ??= new DripNpcAttackSettings();
		AttackSettings.ProjectileSpeed = source.ProjectileSpeed > 0f ? source.ProjectileSpeed : DripNpcAttackDefaults.GetProjectileSpeed(style);
		AttackSettings.EnemyAttackCooldown = source.EnemyAttackCooldown > 0 ? source.EnemyAttackCooldown : DripNpcAttackDefaults.GetEnemyAttackCooldown(style);
		AttackSettings.EnemyAttackVisualTime = source.EnemyAttackVisualTime >= 0 ? source.EnemyAttackVisualTime : DripNpcAttackDefaults.GetEnemyAttackVisualTime(style);
		AttackSettings.TownAttackTime = source.TownAttackTime > 0 ? source.TownAttackTime : 34;
		AttackSettings.TownAttackAverageChance = source.TownAttackAverageChance > 0 ? source.TownAttackAverageChance : 30;
		AttackSettings.TownDangerDetectRange = source.TownDangerDetectRange > 0 ? source.TownDangerDetectRange : 700;
		AttackSettings.TownAttackCooldown = source.TownAttackCooldown > 0 ? source.TownAttackCooldown : DripNpcAttackDefaults.GetTownAttackCooldown(style);
		AttackSettings.TownRandomExtraCooldown = source.TownRandomExtraCooldown >= 0 ? source.TownRandomExtraCooldown : DripNpcAttackDefaults.GetTownRandomExtraCooldown(style);
		AttackSettings.TownProjectileDelay = source.TownProjectileDelay >= 0 ? source.TownProjectileDelay : DripNpcAttackDefaults.GetTownProjectileDelay(style);
		AttackSettings.TownGravityCorrection = source.TownGravityCorrection > 0f ? source.TownGravityCorrection : DripNpcAttackDefaults.GetTownGravityCorrection(style);
		AttackSettings.TownRandomOffset = source.TownRandomOffset > 0f ? source.TownRandomOffset : DripNpcAttackDefaults.GetTownRandomOffset(style);
		AttackSettings.TownAuraLightMultiplier = source.TownAuraLightMultiplier > 0f ? source.TownAuraLightMultiplier : 1f;
		AttackSettings.TownSwingItemWidth = source.TownSwingItemWidth > 0 ? source.TownSwingItemWidth : 34;
		AttackSettings.TownSwingItemHeight = source.TownSwingItemHeight > 0 ? source.TownSwingItemHeight : 34;
		AttackSettings.TownInBetweenShots = source.TownInBetweenShots;
		AttackSettings.TownHatOffsetY = source.TownHatOffsetY;
		AttackSettings.TownChatText = source.TownChatText ?? string.Empty;
	}

	private void CopyEnemyAttacks(List<DripNpcEnemyAttackOverride>? source, DripNpcTemplateId template, int legacyDamage, int legacyProjectileType, DripNpcAttackSettings legacyAttackSettings)
	{
		EnemyAttacks.Clear();
		List<DripNpcEnemyAttackOverride> normalized = DripNpcEnemyAttackCatalog.NormalizeOverrides(template, source, legacyDamage, legacyProjectileType, legacyAttackSettings);
		for (int index = 0; index < normalized.Count; index++)
			EnemyAttacks.Add(normalized[index]);
	}

	private void CopyLootSettings(DripNpcLootSettings? source)
	{
		source ??= new DripNpcLootSettings();
		LootSettings.Money = Math.Max(0, source.Money);
		LootSettings.ItemDrops = CloneDropEntries(source.ItemDrops);
		EnsureDropSlots();
	}

	private void CopyAudioSettings(DripNpcAudioSettings? source)
	{
		source ??= new DripNpcAudioSettings();
		AudioSettings.HitSoundKey = string.IsNullOrWhiteSpace(source.HitSoundKey) ? "NPCHit1" : source.HitSoundKey;
		AudioSettings.DeathSoundKey = string.IsNullOrWhiteSpace(source.DeathSoundKey) ? "NPCDeath1" : source.DeathSoundKey;
		AudioSettings.SpawnSoundKey = source.SpawnSoundKey ?? string.Empty;
		AudioSettings.AttackSoundKey = source.AttackSoundKey ?? string.Empty;
	}

	private void CopyShopSettings(DripNpcShopSettings? source)
	{
		source ??= new DripNpcShopSettings();
		ShopSettings.Items = CloneShopEntries(source.Items);
		EnsureShopSlots();
	}

	private void CopyDialogueSettings(DripNpcDialogueSettings? source, string? legacyFirstLine)
	{
		source ??= new DripNpcDialogueSettings();
		DialogueSettings.Lines = CloneDialogueLines(source.Lines);
		EnsureDialogueSlots();
		if (!string.IsNullOrWhiteSpace(legacyFirstLine))
			DialogueSettings.Lines[0] = legacyFirstLine.Trim();

		AttackSettings.TownChatText = DialogueSettings.Lines[0];
	}

	private void ResetRuntimeDefaults()
	{
		RuntimeDefaults.Width = DripNpcDefaultsSettings.StandardWidth;
		RuntimeDefaults.Height = DripNpcDefaultsSettings.StandardHeight;
		RuntimeDefaults.NpcSlots = DripNpcDefaultsSettings.StandardNpcSlots;
		RuntimeDefaults.SpriteScale = 1f;
		RuntimeDefaults.NoGravity = false;
		RuntimeDefaults.NoTileCollide = false;
		RuntimeDefaults.LavaImmune = false;
	}

	private void ResetAttackSettings(DripNpcAttackStyle style)
	{
		AttackSettings.ProjectileSpeed = DripNpcAttackDefaults.GetProjectileSpeed(style);
		AttackSettings.EnemyAttackCooldown = DripNpcAttackDefaults.GetEnemyAttackCooldown(style);
		AttackSettings.EnemyAttackVisualTime = DripNpcAttackDefaults.GetEnemyAttackVisualTime(style);
		AttackSettings.TownAttackTime = 34;
		AttackSettings.TownAttackAverageChance = 30;
		AttackSettings.TownDangerDetectRange = 700;
		AttackSettings.TownAttackCooldown = DripNpcAttackDefaults.GetTownAttackCooldown(style);
		AttackSettings.TownRandomExtraCooldown = DripNpcAttackDefaults.GetTownRandomExtraCooldown(style);
		AttackSettings.TownProjectileDelay = DripNpcAttackDefaults.GetTownProjectileDelay(style);
		AttackSettings.TownGravityCorrection = DripNpcAttackDefaults.GetTownGravityCorrection(style);
		AttackSettings.TownRandomOffset = DripNpcAttackDefaults.GetTownRandomOffset(style);
		AttackSettings.TownAuraLightMultiplier = 1f;
		AttackSettings.TownSwingItemWidth = 34;
		AttackSettings.TownSwingItemHeight = 34;
		AttackSettings.TownInBetweenShots = false;
		AttackSettings.TownHatOffsetY = 2;
		AttackSettings.TownChatText = string.Empty;
	}

	private void SyncEnemyAttackOverrides(DripNpcTemplateId template, bool preserveExisting)
	{
		List<DripNpcEnemyAttackOverride>? source = preserveExisting ? EnemyAttacks : null;
		List<DripNpcEnemyAttackOverride> normalized = DripNpcEnemyAttackCatalog.NormalizeOverrides(template, source, Damage, ProjectileType, AttackSettings);
		EnemyAttacks.Clear();
		EnemyAttacks.AddRange(normalized);
	}

	private void ResetLootSettings()
	{
		LootSettings.Money = 0;
		LootSettings.ItemDrops = CloneDropEntries(null);
	}

	private void ResetAudioSettings()
	{
		AudioSettings.HitSoundKey = "NPCHit1";
		AudioSettings.DeathSoundKey = "NPCDeath1";
		AudioSettings.SpawnSoundKey = string.Empty;
		AudioSettings.AttackSoundKey = string.Empty;
	}

	private void ResetShopSettings()
	{
		ShopSettings.Items = CloneShopEntries(null);
	}

	private void ResetDialogueSettings()
	{
		DialogueSettings.Lines = CloneDialogueLines(null);
	}

	private void EnsureDropSlots()
	{
		if (LootSettings.ItemDrops == null)
			LootSettings.ItemDrops = new List<DripNpcDropEntry>();

		while (LootSettings.ItemDrops.Count < 3)
			LootSettings.ItemDrops.Add(new DripNpcDropEntry());

		if (LootSettings.ItemDrops.Count > 3)
			LootSettings.ItemDrops.RemoveRange(3, LootSettings.ItemDrops.Count - 3);
	}

	private void EnsureShopSlots()
	{
		if (ShopSettings.Items == null)
			ShopSettings.Items = new List<DripNpcShopEntry>();

		while (ShopSettings.Items.Count < DripNpcShopSettings.SlotCount)
			ShopSettings.Items.Add(new DripNpcShopEntry());

		if (ShopSettings.Items.Count > DripNpcShopSettings.SlotCount)
			ShopSettings.Items.RemoveRange(DripNpcShopSettings.SlotCount, ShopSettings.Items.Count - DripNpcShopSettings.SlotCount);
	}

	private void EnsureDialogueSlots()
	{
		if (DialogueSettings.Lines == null)
			DialogueSettings.Lines = new List<string>();

		while (DialogueSettings.Lines.Count < DripNpcDialogueSettings.LineCount)
			DialogueSettings.Lines.Add(string.Empty);

		if (DialogueSettings.Lines.Count > DripNpcDialogueSettings.LineCount)
			DialogueSettings.Lines.RemoveRange(DripNpcDialogueSettings.LineCount, DialogueSettings.Lines.Count - DripNpcDialogueSettings.LineCount);

		for (int index = 0; index < DialogueSettings.Lines.Count; index++)
			DialogueSettings.Lines[index] = DialogueSettings.Lines[index]?.Trim() ?? string.Empty;
	}

	private DripNpcDropEntry GetDropEntry(int slotIndex)
	{
		EnsureDropSlots();
		int clampedIndex = Math.Clamp(slotIndex, 0, 2);
		return LootSettings.ItemDrops[clampedIndex];
	}

	private DripNpcShopEntry GetShopEntry(int slotIndex)
	{
		EnsureShopSlots();
		int clampedIndex = Math.Clamp(slotIndex, 0, DripNpcShopSettings.SlotCount - 1);
		return ShopSettings.Items[clampedIndex];
	}

	private static List<DripNpcDropEntry> CloneDropEntries(List<DripNpcDropEntry>? source)
	{
		source ??= new List<DripNpcDropEntry>();
		var entries = new List<DripNpcDropEntry>(3);
		for (int index = 0; index < Math.Min(3, source.Count); index++)
		{
			DripNpcDropEntry entry = source[index] ?? new DripNpcDropEntry();
			entries.Add(new DripNpcDropEntry
			{
				ItemType = Math.Max(0, entry.ItemType),
				MinStack = Math.Clamp(entry.MinStack, 1, 9999),
				MaxStack = Math.Clamp(Math.Max(entry.MinStack, entry.MaxStack), 1, 9999),
				ChanceDenominator = Math.Clamp(entry.ChanceDenominator, 1, 250),
			});
		}

		while (entries.Count < 3)
			entries.Add(new DripNpcDropEntry());

		return entries;
	}

	private static List<DripNpcShopEntry> CloneShopEntries(List<DripNpcShopEntry>? source)
	{
		source ??= new List<DripNpcShopEntry>();
		var entries = new List<DripNpcShopEntry>(DripNpcShopSettings.SlotCount);
		for (int index = 0; index < source.Count && index < DripNpcShopSettings.SlotCount; index++)
		{
			DripNpcShopEntry entry = source[index] ?? new DripNpcShopEntry();
			entries.Add(new DripNpcShopEntry
			{
				ItemType = Math.Max(0, entry.ItemType),
			});
		}

		while (entries.Count < DripNpcShopSettings.SlotCount)
			entries.Add(new DripNpcShopEntry());

		return entries;
	}

	private static List<string> CloneDialogueLines(List<string>? source)
	{
		source ??= new List<string>();
		var lines = new List<string>(DripNpcDialogueSettings.LineCount);
		for (int index = 0; index < source.Count && index < DripNpcDialogueSettings.LineCount; index++)
			lines.Add(source[index]?.Trim() ?? string.Empty);

		while (lines.Count < DripNpcDialogueSettings.LineCount)
			lines.Add(string.Empty);

		return lines;
	}

	private static int GetExistingPackagedSlotIndex(string profileId)
	{
		if (string.IsNullOrWhiteSpace(profileId))
			return 0;

		List<DripSavedNpcProfile> profiles = DripSavedNpcStore.LoadProfiles();
		for (int index = 0; index < profiles.Count; index++)
		{
			if (string.Equals(profiles[index].Id, profileId, StringComparison.Ordinal))
				return profiles[index].PackagedSlotIndex;
		}

		return 0;
	}
}

public enum DripBuildStat
{
	MaxLife,
	Damage,
	Defense,
	KnockBackResist,
	Value,
	SpawnWeight,
}

public enum DripEnemySpawnFlag
{
	Enabled,
	RequireHardmode,
	AllowDay,
	AllowNight,
	Surface,
	Sky,
	Underground,
	Underworld,
	Forest,
	Desert,
	Snow,
	Jungle,
	Hallow,
	Corruption,
	Crimson,
	Dungeon,
	Mushroom,
	Meteor,
	Granite,
	Marble,
	Hive,
	Graveyard,
}

public enum DripTownSpawnFlag
{
	Enabled,
	ActiveTownProfile,
	RequireBoss1,
	RequireBoss3,
	RequireHardmode,
	RequireForestHousing,
}

public enum DripRuntimeStat
{
	Width,
	Height,
	NpcSlots,
	SpriteScale,
}

public enum DripRuntimeFlag
{
	NoGravity,
	NoTileCollide,
	LavaImmune,
}

public enum DripAttackSetting
{
	ProjectileSpeed,
	EnemyAttackCooldown,
	EnemyAttackVisualTime,
	TownAttackTime,
	TownAttackAverageChance,
	TownDangerDetectRange,
	TownAttackCooldown,
	TownRandomExtraCooldown,
	TownProjectileDelay,
	TownGravityCorrection,
	TownRandomOffset,
	TownAuraLightMultiplier,
	TownSwingItemWidth,
	TownSwingItemHeight,
	TownHatOffsetY,
}

public enum DripAttackFlag
{
	TownInBetweenShots,
}

public enum DripDropSetting
{
	MinStack,
	MaxStack,
	ChanceDenominator,
}

public enum DripAudioTrigger
{
	Hit,
	Death,
	Spawn,
	Attack,
}

public readonly record struct DripNpcTemplateRuntimeDefinition(
	DripNpcTemplateId TemplateId,
	int VanillaNpcId,
	int VanillaFrameCount,
	string DefaultDisplayName,
	DripNpcAttackStyle DefaultAttackStyle,
	int DefaultLife,
	int DefaultDamage,
	int DefaultDefense,
	float DefaultKnockBackResist,
	int DefaultValue
);

public static class DripNpcTemplateRuntimeCatalog
{
	private static readonly Dictionary<DripNpcTemplateId, DripNpcTemplateRuntimeDefinition> Definitions = BuildDefinitions();

	public static DripNpcTemplateRuntimeDefinition Get(DripNpcTemplateId templateId)
	{
		return Definitions.TryGetValue(templateId, out DripNpcTemplateRuntimeDefinition definition)
			? definition
			: Definitions[DripNpcTemplateId.Guide];
	}

	private static Dictionary<DripNpcTemplateId, DripNpcTemplateRuntimeDefinition> BuildDefinitions()
	{
		return new Dictionary<DripNpcTemplateId, DripNpcTemplateRuntimeDefinition>
		{
			[DripNpcTemplateId.Guide] = new(DripNpcTemplateId.Guide, NPCID.Guide, 26, "Guide Drip NPC", DripNpcAttackStyle.Shoot, 250, 20, 10, 0.3f, 250),
			[DripNpcTemplateId.GoblinPeon] = new(DripNpcTemplateId.GoblinPeon, NPCID.GoblinPeon, 16, "Goblin Peon Drip", DripNpcAttackStyle.Swing, 120, 18, 8, 0.35f, 180),
			[DripNpcTemplateId.GoblinThief] = new(DripNpcTemplateId.GoblinThief, NPCID.GoblinThief, 16, "Goblin Thief Drip", DripNpcAttackStyle.Swing, 130, 20, 10, 0.3f, 200),
			[DripNpcTemplateId.GoblinWarrior] = new(DripNpcTemplateId.GoblinWarrior, NPCID.GoblinWarrior, 16, "Goblin Warrior Drip", DripNpcAttackStyle.Swing, 160, 26, 12, 0.2f, 240),
			[DripNpcTemplateId.GoblinScout] = new(DripNpcTemplateId.GoblinScout, NPCID.GoblinScout, 16, "Goblin Scout Drip", DripNpcAttackStyle.Throw, 100, 16, 6, 0.4f, 160),
			[DripNpcTemplateId.Zombie] = new(DripNpcTemplateId.Zombie, NPCID.Zombie, 3, "Zombie Drip", DripNpcAttackStyle.None, 90, 14, 6, 0.25f, 120),
			[DripNpcTemplateId.Skeleton] = new(DripNpcTemplateId.Skeleton, NPCID.Skeleton, 15, "Skeleton Drip", DripNpcAttackStyle.Swing, 150, 22, 10, 0.2f, 200),
			[DripNpcTemplateId.AngryBones] = new(DripNpcTemplateId.AngryBones, NPCID.AngryBones, 15, "Angry Bones Drip", DripNpcAttackStyle.Swing, 220, 34, 12, 0.1f, 320),
			[DripNpcTemplateId.PirateDeckhand] = new(DripNpcTemplateId.PirateDeckhand, NPCID.PirateDeckhand, 16, "Pirate Deckhand Drip", DripNpcAttackStyle.Swing, 180, 26, 12, 0.25f, 320),
			[DripNpcTemplateId.PirateCorsair] = new(DripNpcTemplateId.PirateCorsair, NPCID.PirateCorsair, 16, "Pirate Corsair Drip", DripNpcAttackStyle.Swing, 210, 32, 14, 0.2f, 360),
			[DripNpcTemplateId.PirateCaptain] = new(DripNpcTemplateId.PirateCaptain, NPCID.PirateCaptain, 20, "Pirate Captain Drip", DripNpcAttackStyle.Swing, 260, 40, 18, 0.1f, 480),
			[DripNpcTemplateId.GoblinSorcerer] = new(DripNpcTemplateId.GoblinSorcerer, NPCID.GoblinSorcerer, 3, "Goblin Sorcerer Drip", DripNpcAttackStyle.Magic, 160, 22, 10, 0.2f, 260),
			[DripNpcTemplateId.DarkCaster] = new(DripNpcTemplateId.DarkCaster, NPCID.DarkCaster, 3, "Dark Caster Drip", DripNpcAttackStyle.Magic, 180, 28, 12, 0.16f, 340),
			[DripNpcTemplateId.Tim] = new(DripNpcTemplateId.Tim, NPCID.Tim, 3, "Tim Drip", DripNpcAttackStyle.Magic, 220, 34, 12, 0.16f, 420),
			[DripNpcTemplateId.RaggedCaster] = new(DripNpcTemplateId.RaggedCaster, NPCID.RaggedCaster, 3, "Ragged Caster Drip", DripNpcAttackStyle.Magic, 170, 26, 10, 0.18f, 280),
			[DripNpcTemplateId.Necromancer] = new(DripNpcTemplateId.Necromancer, NPCID.Necromancer, 3, "Necromancer Drip", DripNpcAttackStyle.Magic, 240, 36, 14, 0.16f, 460),
			[DripNpcTemplateId.Diabolist] = new(DripNpcTemplateId.Diabolist, NPCID.DiabolistRed, 3, "Diabolist Drip", DripNpcAttackStyle.Magic, 300, 46, 16, 0.12f, 650),
			[DripNpcTemplateId.GoblinArcher] = new(DripNpcTemplateId.GoblinArcher, NPCID.GoblinArcher, 21, "Goblin Archer Drip", DripNpcAttackStyle.Shoot, 130, 20, 8, 0.25f, 220),
			[DripNpcTemplateId.SkeletonArcher] = new(DripNpcTemplateId.SkeletonArcher, NPCID.SkeletonArcher, 20, "Skeleton Archer Drip", DripNpcAttackStyle.Shoot, 180, 28, 10, 0.18f, 300),
			[DripNpcTemplateId.ElfArcher] = new(DripNpcTemplateId.ElfArcher, NPCID.ElfArcher, 20, "Elf Archer Drip", DripNpcAttackStyle.Shoot, 210, 34, 12, 0.15f, 360),
			[DripNpcTemplateId.CultistArcherBlue] = new(DripNpcTemplateId.CultistArcherBlue, NPCID.CultistArcherBlue, 12, "Cultist Archer Drip", DripNpcAttackStyle.Shoot, 230, 36, 12, 0.16f, 400),
			[DripNpcTemplateId.CultistArcherWhite] = new(DripNpcTemplateId.CultistArcherWhite, NPCID.CultistArcherWhite, 12, "Cultist Archer Drip", DripNpcAttackStyle.Shoot, 230, 36, 12, 0.16f, 400),
			[DripNpcTemplateId.PirateDeadeye] = new(DripNpcTemplateId.PirateDeadeye, NPCID.PirateDeadeye, 20, "Pirate Deadeye Drip", DripNpcAttackStyle.Shoot, 220, 36, 14, 0.12f, 420),
			[DripNpcTemplateId.PirateCrossbower] = new(DripNpcTemplateId.PirateCrossbower, NPCID.PirateCrossbower, 20, "Pirate Crossbower Drip", DripNpcAttackStyle.Shoot, 220, 34, 14, 0.12f, 400),
			[DripNpcTemplateId.SkeletonSniper] = new(DripNpcTemplateId.SkeletonSniper, NPCID.SkeletonSniper, 21, "Skeleton Sniper Drip", DripNpcAttackStyle.Shoot, 250, 42, 16, 0.1f, 520),
			[DripNpcTemplateId.TacticalSkeleton] = new(DripNpcTemplateId.TacticalSkeleton, NPCID.TacticalSkeleton, 21, "Tactical Skeleton Drip", DripNpcAttackStyle.Shoot, 260, 40, 16, 0.1f, 500),
			[DripNpcTemplateId.VortexRifleman] = new(DripNpcTemplateId.VortexRifleman, NPCID.VortexRifleman, 13, "Vortex Rifleman Drip", DripNpcAttackStyle.Shoot, 280, 48, 18, 0.08f, 620),
			[DripNpcTemplateId.ArmedZombie] = new(DripNpcTemplateId.ArmedZombie, NPCID.ArmedZombieEskimo, 7, "Armed Zombie Drip", DripNpcAttackStyle.Shoot, 170, 28, 10, 0.16f, 260),
		};
	}
}

public readonly record struct DripNpcEnemyAttackDefinition(
	string Key,
	string Label,
	DripNpcAttackStyle Style,
	bool UsesProjectile,
	int DefaultProjectileType,
	int DefaultDamage,
	float DefaultProjectileSpeed,
	int DefaultCooldown,
	int DefaultVisualTime,
	float DefaultProjectileScale,
	int[] VanillaProjectileTypes,
	int[] VanillaNpcTypes
);

public static class DripNpcEnemyAttackCatalog
{
	private static readonly Dictionary<DripNpcTemplateId, DripNpcEnemyAttackDefinition[]> Definitions = BuildDefinitions();

	public static IReadOnlyList<DripNpcEnemyAttackDefinition> GetDefinitions(DripNpcTemplateId templateId)
	{
		return Definitions.TryGetValue(templateId, out DripNpcEnemyAttackDefinition[]? definitions)
			? definitions
			: Definitions[DripNpcTemplateId.Zombie];
	}

	public static int FindAttackIndexForProjectile(DripNpcTemplateId templateId, int projectileType)
	{
		IReadOnlyList<DripNpcEnemyAttackDefinition> definitions = GetDefinitions(templateId);
		for (int index = 0; index < definitions.Count; index++)
		{
			DripNpcEnemyAttackDefinition definition = definitions[index];
			if (!definition.UsesProjectile)
				continue;

			for (int typeIndex = 0; typeIndex < definition.VanillaProjectileTypes.Length; typeIndex++)
			{
				if (definition.VanillaProjectileTypes[typeIndex] == projectileType)
					return index;
			}
		}

		return -1;
	}

	public static int FindAttackIndexForSpawnedNpc(DripNpcTemplateId templateId, int npcType)
	{
		IReadOnlyList<DripNpcEnemyAttackDefinition> definitions = GetDefinitions(templateId);
		for (int index = 0; index < definitions.Count; index++)
		{
			DripNpcEnemyAttackDefinition definition = definitions[index];
			if (!definition.UsesProjectile)
				continue;

			for (int typeIndex = 0; typeIndex < definition.VanillaNpcTypes.Length; typeIndex++)
			{
				if (definition.VanillaNpcTypes[typeIndex] == npcType)
					return index;
			}
		}

		return -1;
	}

	public static bool HasMeleeAttack(DripNpcTemplateId templateId)
	{
		IReadOnlyList<DripNpcEnemyAttackDefinition> definitions = GetDefinitions(templateId);
		for (int index = 0; index < definitions.Count; index++)
		{
			if (!definitions[index].UsesProjectile)
				return true;
		}

		return false;
	}

	public static List<DripNpcEnemyAttackOverride> NormalizeOverrides(DripNpcTemplateId templateId, List<DripNpcEnemyAttackOverride>? source, int legacyDamage, int legacyProjectileType, DripNpcAttackSettings legacyAttackSettings)
	{
		var normalized = new List<DripNpcEnemyAttackOverride>();
		IReadOnlyList<DripNpcEnemyAttackDefinition> definitions = GetDefinitions(templateId);
		var sourceByKey = new Dictionary<string, DripNpcEnemyAttackOverride>(StringComparer.Ordinal);
		if (source != null)
		{
			for (int index = 0; index < source.Count; index++)
			{
				DripNpcEnemyAttackOverride entry = source[index] ?? new DripNpcEnemyAttackOverride();
				if (!string.IsNullOrWhiteSpace(entry.Key))
					sourceByKey[entry.Key] = entry;
			}
		}

		for (int index = 0; index < definitions.Count; index++)
		{
			DripNpcEnemyAttackDefinition definition = definitions[index];
			sourceByKey.TryGetValue(definition.Key, out DripNpcEnemyAttackOverride? existing);
			int migratedProjectileType = definition.UsesProjectile && legacyProjectileType > 0 && index == 0 ? legacyProjectileType : definition.DefaultProjectileType;
			normalized.Add(new DripNpcEnemyAttackOverride
			{
				Key = definition.Key,
				Label = definition.Label,
				Style = definition.Style,
				UsesProjectile = definition.UsesProjectile,
				ProjectileType = existing?.ProjectileType > 0 ? existing.ProjectileType : migratedProjectileType,
				Damage = existing?.Damage > 0 ? existing.Damage : definition.DefaultDamage > 0 ? definition.DefaultDamage : legacyDamage,
				ProjectileSpeed = existing?.ProjectileSpeed > 0f ? existing.ProjectileSpeed : definition.DefaultProjectileSpeed > 0f ? definition.DefaultProjectileSpeed : legacyAttackSettings.ProjectileSpeed,
				Cooldown = existing?.Cooldown > 0 ? existing.Cooldown : definition.DefaultCooldown > 0 ? definition.DefaultCooldown : legacyAttackSettings.EnemyAttackCooldown,
				VisualTime = existing?.VisualTime >= 0 ? existing.VisualTime : definition.DefaultVisualTime >= 0 ? definition.DefaultVisualTime : legacyAttackSettings.EnemyAttackVisualTime,
				ProjectileScale = existing?.ProjectileScale > 0f ? existing.ProjectileScale : definition.DefaultProjectileScale,
			});
		}

		return normalized;
	}

	private static Dictionary<DripNpcTemplateId, DripNpcEnemyAttackDefinition[]> BuildDefinitions()
	{
		return new Dictionary<DripNpcTemplateId, DripNpcEnemyAttackDefinition[]>
		{
			[DripNpcTemplateId.Guide] = [TownAttack("guide-shot", "Bow Shot", ProjectileID.WoodenArrowFriendly, 20)],
			[DripNpcTemplateId.GoblinPeon] = [MeleeAttack("peon-swing", "Club Swing", 18, 44, 14)],
			[DripNpcTemplateId.GoblinThief] = [MeleeAttack("thief-swing", "Knife Swing", 20, 44, 14)],
			[DripNpcTemplateId.GoblinWarrior] = [MeleeAttack("warrior-swing", "Warhammer Swing", 26, 44, 14)],
			[DripNpcTemplateId.GoblinScout] = [ProjectileAttack("scout-throw", "Spiky Ball Throw", DripNpcAttackStyle.Throw, ProjectileID.SpikyBall, 16, 8.5f, 72, 16, 1f, vanillaProjectileTypes: [ProjectileID.SpikyBall, ProjectileID.SpikyBallTrap])],
			[DripNpcTemplateId.Zombie] = [MeleeAttack("zombie-bite", "Shamble Swipe", 14, 54, 0)],
			[DripNpcTemplateId.Skeleton] = [MeleeAttack("skeleton-swing", "Bone Swing", 22, 44, 14)],
			[DripNpcTemplateId.AngryBones] = [MeleeAttack("angry-bones-swing", "Bone Cleave", 34, 42, 14)],
			[DripNpcTemplateId.PirateDeckhand] = [MeleeAttack("deckhand-swing", "Cutlass Swing", 26, 44, 14)],
			[DripNpcTemplateId.PirateCorsair] = [MeleeAttack("corsair-swing", "Cutlass Swing", 32, 42, 14)],
			[DripNpcTemplateId.PirateCaptain] =
			[
				ProjectileAttack("captain-pistol", "Pistol Shot", DripNpcAttackStyle.Shoot, ProjectileID.BulletDeadeye, 34, 12f, 62, 16, 1f, vanillaProjectileTypes: [ProjectileID.BulletDeadeye, ProjectileID.Bullet]),
				ProjectileAttack("captain-cannon", "Cannon Shot", DripNpcAttackStyle.Throw, ProjectileID.CannonballHostile, 40, 8.5f, 96, 18, 1.15f, vanillaProjectileTypes: [ProjectileID.CannonballHostile]),
			],
			[DripNpcTemplateId.GoblinSorcerer] = [ProjectileAttack("goblin-sorcerer-chaos-ball", "Chaos Ball", DripNpcAttackStyle.Magic, ProjectileID.None, 22, 8f, 78, 18, 1f, vanillaNpcTypes: [NPCID.ChaosBall])],
			[DripNpcTemplateId.DarkCaster] = [ProjectileAttack("dark-caster-water-sphere", "Water Sphere", DripNpcAttackStyle.Magic, ProjectileID.None, 28, 8f, 78, 18, 1f, vanillaNpcTypes: [NPCID.WaterSphere])],
			[DripNpcTemplateId.Tim] = [ProjectileAttack("tim-chaos-ball", "Chaos Ball", DripNpcAttackStyle.Magic, ProjectileID.None, 34, 8f, 78, 18, 1f, vanillaNpcTypes: [NPCID.ChaosBallTim, NPCID.ChaosBall])],
			[DripNpcTemplateId.RaggedCaster] = [ProjectileAttack("ragged-caster-lost-soul", "Lost Soul", DripNpcAttackStyle.Magic, ProjectileID.LostSoulHostile, 26, 8f, 78, 18, 1f, vanillaProjectileTypes: [ProjectileID.LostSoulHostile])],
			[DripNpcTemplateId.Necromancer] = [ProjectileAttack("necromancer-shadow-beam", "Shadow Beam", DripNpcAttackStyle.Magic, ProjectileID.ShadowBeamHostile, 36, 8f, 78, 18, 1f, vanillaProjectileTypes: [ProjectileID.ShadowBeamHostile])],
			[DripNpcTemplateId.Diabolist] = [ProjectileAttack("diabolist-inferno", "Inferno Bolt", DripNpcAttackStyle.Magic, ProjectileID.InfernoHostileBolt, 46, 8.5f, 84, 18, 1f, vanillaProjectileTypes: [ProjectileID.InfernoHostileBolt, ProjectileID.InfernoHostileBlast])],
			[DripNpcTemplateId.GoblinArcher] = [ProjectileAttack("goblin-archer-arrow", "Arrow Shot", DripNpcAttackStyle.Shoot, ProjectileID.WoodenArrowHostile, 20, 10.5f, 62, 16, 1f, vanillaProjectileTypes: [ProjectileID.WoodenArrowHostile])],
			[DripNpcTemplateId.SkeletonArcher] = [ProjectileAttack("skeleton-archer-arrow", "Bone Arrow", DripNpcAttackStyle.Shoot, ProjectileID.BoneArrow, 28, 10.5f, 62, 16, 1f, vanillaProjectileTypes: [ProjectileID.BoneArrow, ProjectileID.WoodenArrowHostile])],
			[DripNpcTemplateId.ElfArcher] = [ProjectileAttack("elf-archer-arrow", "Frost Arrow", DripNpcAttackStyle.Shoot, ProjectileID.FrostArrow, 34, 10.5f, 62, 16, 1f, vanillaProjectileTypes: [ProjectileID.FrostArrow, ProjectileID.WoodenArrowHostile])],
			[DripNpcTemplateId.CultistArcherBlue] = [ProjectileAttack("cultist-blue-arrow", "Arrow Shot", DripNpcAttackStyle.Shoot, ProjectileID.WoodenArrowHostile, 36, 11f, 60, 16, 1f, vanillaProjectileTypes: [ProjectileID.WoodenArrowHostile, ProjectileID.MoonlordArrow])],
			[DripNpcTemplateId.CultistArcherWhite] = [ProjectileAttack("cultist-white-arrow", "Arrow Shot", DripNpcAttackStyle.Shoot, ProjectileID.WoodenArrowHostile, 36, 11f, 60, 16, 1f, vanillaProjectileTypes: [ProjectileID.WoodenArrowHostile, ProjectileID.MoonlordArrow])],
			[DripNpcTemplateId.PirateCrossbower] = [ProjectileAttack("pirate-crossbower-bolt", "Bolt Shot", DripNpcAttackStyle.Shoot, ProjectileID.WoodenArrowHostile, 34, 10.5f, 62, 16, 1f, vanillaProjectileTypes: [ProjectileID.WoodenArrowHostile, ProjectileID.BoneArrow])],
			[DripNpcTemplateId.PirateDeadeye] = [ProjectileAttack("deadeye-bullet", "Bullet Shot", DripNpcAttackStyle.Shoot, ProjectileID.BulletDeadeye, 36, 12f, 58, 16, 1f, vanillaProjectileTypes: [ProjectileID.BulletDeadeye, ProjectileID.Bullet])],
			[DripNpcTemplateId.SkeletonSniper] = [ProjectileAttack("skeleton-sniper-shot", "Sniper Shot", DripNpcAttackStyle.Shoot, ProjectileID.SniperBullet, 42, 14f, 70, 18, 1f, vanillaProjectileTypes: [ProjectileID.SniperBullet, ProjectileID.Bullet])],
			[DripNpcTemplateId.TacticalSkeleton] = [ProjectileAttack("tactical-skeleton-shot", "Rifle Shot", DripNpcAttackStyle.Shoot, ProjectileID.Bullet, 40, 12.5f, 58, 16, 1f, vanillaProjectileTypes: [ProjectileID.Bullet, ProjectileID.BulletDeadeye])],
			[DripNpcTemplateId.VortexRifleman] = [ProjectileAttack("vortex-rifleman-laser", "Vortex Laser", DripNpcAttackStyle.Shoot, ProjectileID.VortexLaser, 48, 13f, 56, 16, 1f, vanillaProjectileTypes: [ProjectileID.VortexLaser])],
			[DripNpcTemplateId.ArmedZombie] = [ProjectileAttack("armed-zombie-shot", "Gun Shot", DripNpcAttackStyle.Shoot, ProjectileID.Bullet, 28, 11f, 62, 16, 1f, vanillaProjectileTypes: [ProjectileID.Bullet, ProjectileID.BulletDeadeye])],
		};
	}

	private static DripNpcEnemyAttackDefinition MeleeAttack(string key, string label, int damage, int cooldown, int visualTime)
	{
		return new DripNpcEnemyAttackDefinition(key, label, DripNpcAttackStyle.Swing, false, ProjectileID.None, damage, 0f, cooldown, visualTime, 1f, Array.Empty<int>(), Array.Empty<int>());
	}

	private static DripNpcEnemyAttackDefinition TownAttack(string key, string label, int projectileType, int damage)
	{
		return new DripNpcEnemyAttackDefinition(key, label, DripNpcAttackStyle.Shoot, true, projectileType, damage, 10.5f, 12, 16, 1f, [projectileType], Array.Empty<int>());
	}

	private static DripNpcEnemyAttackDefinition ProjectileAttack(string key, string label, DripNpcAttackStyle style, int projectileType, int damage, float speed, int cooldown, int visualTime, float scale, int[]? vanillaProjectileTypes = null, int[]? vanillaNpcTypes = null)
	{
		return new DripNpcEnemyAttackDefinition(key, label, style, true, projectileType, damage, speed, cooldown, visualTime, scale, vanillaProjectileTypes ?? Array.Empty<int>(), vanillaNpcTypes ?? Array.Empty<int>());
	}
}

public readonly record struct DripProjectileEntry(int Type, string Name, string SourceMod, string SearchText);

public static class DripProjectileCatalog
{
	private static readonly Dictionary<int, DripProjectileEntry> EntriesByType = new();
	private static readonly List<DripProjectileEntry> OrderedEntries = new();
	private static bool built;

	public static IReadOnlyList<DripProjectileEntry> GetEntries()
	{
		EnsureBuilt();
		return OrderedEntries;
	}

	public static DripProjectileEntry? GetEntry(int projectileType)
	{
		EnsureBuilt();
		return EntriesByType.TryGetValue(projectileType, out DripProjectileEntry entry) ? entry : null;
	}

	public static List<DripProjectileEntry> Search(string? query)
	{
		EnsureBuilt();
		if (string.IsNullOrWhiteSpace(query))
			return new List<DripProjectileEntry>(OrderedEntries);

		string normalizedQuery = NormalizeQuery(query);
		bool numericLookup = TryParseId(normalizedQuery, out int projectileId);
		string[] terms = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var matches = new List<DripProjectileEntry>();

		for (int index = 0; index < OrderedEntries.Count; index++)
		{
			DripProjectileEntry entry = OrderedEntries[index];
			if (numericLookup)
			{
				if (entry.Type == projectileId)
					matches.Add(entry);

				continue;
			}

			if (terms.All(term => entry.SearchText.Contains(term, StringComparison.Ordinal)))
				matches.Add(entry);
		}

		return matches;
	}

	public static void ClearCache()
	{
		EntriesByType.Clear();
		OrderedEntries.Clear();
		built = false;
	}

	private static void EnsureBuilt()
	{
		if (built)
			return;

		EntriesByType.Clear();
		OrderedEntries.Clear();

		for (int type = 1; type < ProjectileLoader.ProjectileCount; type++)
		{
			if (!ContentSamples.ProjectilesByType.TryGetValue(type, out Projectile? projectile) || projectile == null)
				continue;

			string name = Lang.GetProjectileName(type).Value;
			if (string.IsNullOrWhiteSpace(name))
				continue;

			string modName = ProjectileLoader.GetProjectile(type)?.Mod?.DisplayName ?? "Terraria";
			string searchText = NormalizeQuery($"{name} {modName} #{type}");
			var entry = new DripProjectileEntry(type, name, modName, searchText);
			EntriesByType[type] = entry;
			OrderedEntries.Add(entry);
		}

		OrderedEntries.Sort((left, right) => string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase));
		built = true;
	}

	private static string NormalizeQuery(string query)
	{
		return query.Trim().ToLowerInvariant();
	}

	private static bool TryParseId(string query, out int projectileId)
	{
		string text = query;
		if (text.StartsWith("id:", StringComparison.Ordinal))
			text = text[3..].Trim();
		else if (text.StartsWith('#'))
			text = text[1..].Trim();

		return int.TryParse(text, out projectileId) && projectileId > 0;
	}
}
