using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.NPCs;
using NPCForge.Systems;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class NpcSetupPanel : UIPanel
{
	private enum SetupPage
	{
		Stats,
		Attacks,
		Spawn,
		Drops,
		Audio,
	}

	private enum SelectorMode
	{
		None,
		Projectile,
		DropItem1,
		DropItem2,
		DropItem3,
		ShopItem1,
		ShopItem2,
		ShopItem3,
		ShopItem4,
		ShopItem5,
		ShopItem6,
		ShopItem7,
		ShopItem8,
		HitSound,
		DeathSound,
		SpawnSound,
		AttackSound,
	}

	private readonly Action onSaveRequested;
	private readonly Action onBackToEditorRequested;
	private readonly Action<string, Color> setFooterAction;
	private readonly DripNpcBuildState buildState;
	private readonly DripEditorSession session;
	private UIPanel settingsPanel = null!;
	private UIList settingsList = null!;
	private UIList projectileList = null!;
	private UIPanel projectilePanel = null!;
	private UIPanel selectorPanel = null!;
	private UIList selectorList = null!;
	private DripTextBox nameBox = null!;
	private DripTextBox townChatBox = null!;
	private DripTextBox projectileSearchBox = null!;
	private DripTextBox selectorSearchBox = null!;
	private ProjectilePreviewCard projectilePreviewCard = null!;
	private UIText projectileHintText = null!;
	private UIText projectileModeText = null!;
	private UIText selectorTitleText = null!;
	private UIText selectorSummaryText = null!;
	private UIText summaryText = null!;
	private UIText slotInfoText = null!;
	private UIText sheetInfoText = null!;
	private UIText identityInfoText = null!;
	private UIText aiInfoText = null!;
	private UIText animationInfoText = null!;
	private UIText attackInfoText = null!;
	private UIText realNpcInfoText = null!;
	private UITextPanel<string> statsPageButton = null!;
	private UITextPanel<string> attacksPageButton = null!;
	private UITextPanel<string> spawnPageButton = null!;
	private UITextPanel<string> dropsPageButton = null!;
	private UITextPanel<string> audioPageButton = null!;
	private UIText setupPageTitle = null!;
	private UIText setupPageSubtitle = null!;
	private string nameText = string.Empty;
	private string townChatText = string.Empty;
	private string projectileSearchText = string.Empty;
	private string selectorSearchText = string.Empty;
	private int activeEnemyAttackIndex = -1;
	private bool? builtForEnemyProfile;
	private SetupPage currentPage = SetupPage.Stats;
	private SelectorMode currentSelectorMode;
	private SectionHeaderRow identitySectionRow = null!;
	private InfoRow identityRow = null!;
	private InfoRow runtimeTypeRow = null!;
	private InfoRow inheritedAiRow = null!;
	private InfoRow animationRow = null!;
	private SectionHeaderRow defaultsSectionRow = null!;
	private StepButtonRow widthRow = null!;
	private StepButtonRow heightRow = null!;
	private StepButtonRow spriteScaleRow = null!;
	private DualToggleButtonRow physicsRow = null!;
	private ToggleButtonRow lavaImmuneRow = null!;
	private InfoRow attackStyleRow = null!;
	private ValueButtonRow projectileRow = null!;
	private SectionHeaderRow attackSectionRow = null!;
	private StepButtonRow projectileSpeedRow = null!;
	private StepButtonRow enemyAttackCooldownRow = null!;
	private StepButtonRow enemyAttackVisualRow = null!;
	private StepButtonRow townAttackCooldownRow = null!;
	private StepButtonRow townRandomCooldownRow = null!;
	private StepButtonRow townAttackTimeRow = null!;
	private StepButtonRow townAttackChanceRow = null!;
	private StepButtonRow townDangerRangeRow = null!;
	private StepButtonRow townProjectileDelayRow = null!;
	private StepButtonRow townGravityRow = null!;
	private StepButtonRow townRandomOffsetRow = null!;
	private StepButtonRow townAuraLightRow = null!;
	private StepButtonRow townSwingWidthRow = null!;
	private StepButtonRow townSwingHeightRow = null!;
	private StepButtonRow townHatOffsetRow = null!;
	private ToggleButtonRow townBetweenShotsRow = null!;
	private SectionHeaderRow statsSectionRow = null!;
	private StepButtonRow maxLifeRow = null!;
	private StepButtonRow damageRow = null!;
	private StepButtonRow defenseRow = null!;
	private StepButtonRow knockbackRow = null!;
	private StepButtonRow valueRow = null!;
	private SectionHeaderRow spawnSectionRow = null!;
	private readonly List<EnemyAttackRowSet> enemyAttackRows = new();
	private InfoRow spawnSummaryRow = null!;
	private StepButtonRow spawnWeightRow = null!;
	private ToggleButtonRow enemyEnabledRow = null!;
	private ToggleButtonRow enemyHardmodeRow = null!;
	private DualToggleButtonRow timeWindowRow = null!;
	private DualToggleButtonRow depthRow = null!;
	private DualToggleButtonRow depthSpecialRow = null!;
	private DualToggleButtonRow biomeARow = null!;
	private DualToggleButtonRow biomeBRow = null!;
	private DualToggleButtonRow biomeCRow = null!;
	private DualToggleButtonRow biomeDRow = null!;
	private DualToggleButtonRow biomeERow = null!;
	private DualToggleButtonRow biomeFRow = null!;
	private DualToggleButtonRow biomeGRow = null!;
	private ToggleButtonRow townEnabledRow = null!;
	private ToggleButtonRow townActiveRow = null!;
	private DualToggleButtonRow bossGatesRow = null!;
	private DualToggleButtonRow townChecksRow = null!;
	private SectionHeaderRow dropsSectionRow = null!;
	private StepButtonRow moneyRow = null!;
	private ValueButtonRow[] dropItemRows = Array.Empty<ValueButtonRow>();
	private StepButtonRow[] dropMinRows = Array.Empty<StepButtonRow>();
	private StepButtonRow[] dropMaxRows = Array.Empty<StepButtonRow>();
	private StepButtonRow[] dropChanceRows = Array.Empty<StepButtonRow>();
	private SectionHeaderRow shopSectionRow = null!;
	private ValueButtonRow[] shopItemRows = Array.Empty<ValueButtonRow>();
	private SectionHeaderRow audioSectionRow = null!;
	private ValueButtonRow hitSoundRow = null!;
	private ValueButtonRow deathSoundRow = null!;
	private ValueButtonRow spawnSoundRow = null!;
	private ValueButtonRow attackSoundRow = null!;
	private SectionHeaderRow linesSectionRow = null!;
	private TextInputRow[] dialogueLineRows = Array.Empty<TextInputRow>();
	private int focusedDialogueLineIndex = -1;

	public NpcSetupPanel(DripEditorSession session, DripNpcBuildState buildState, Action onSaveRequested, Action onBackToEditorRequested, Action<string, Color> setFooterAction)
	{
		this.session = session;
		this.buildState = buildState;
		this.onSaveRequested = onSaveRequested;
		this.onBackToEditorRequested = onBackToEditorRequested;
		this.setFooterAction = setFooterAction;
	}

	public override void OnInitialize()
	{
		BackgroundColor = new Color(23, 28, 37) * 0.96f;
		BorderColor = new Color(78, 104, 138);

		var title = new UIText("NPC Setup", 0.82f, true);
		title.Left.Set(16f, 0f);
		title.Top.Set(14f, 0f);
		Append(title);

		summaryText = new UIText(string.Empty, 0.56f, false)
		{
			IsWrapped = true,
		};
		summaryText.Left.Set(16f, 0f);
		summaryText.Top.Set(44f, 0f);
		summaryText.Width.Set(-28f, 1f);
		Append(summaryText);

		var backButton = new UITextPanel<string>("Back to Editor", 0.58f, false)
		{
			BackgroundColor = new Color(45, 73, 103) * 0.94f,
			BorderColor = new Color(118, 154, 201),
		};
		backButton.Left.Set(-300f, 1f);
		backButton.Top.Set(14f, 0f);
		backButton.Width.Set(126f, 0f);
		backButton.Height.Set(34f, 0f);
		backButton.OnLeftClick += (_, _) => onBackToEditorRequested();
		Append(backButton);

		var saveButton = new UITextPanel<string>("Save + Return", 0.6f, false)
		{
			BackgroundColor = new Color(52, 92, 68) * 0.94f,
			BorderColor = new Color(122, 188, 146),
		};
		saveButton.Left.Set(-166f, 1f);
		saveButton.Top.Set(14f, 0f);
		saveButton.Width.Set(150f, 0f);
		saveButton.Height.Set(34f, 0f);
		saveButton.OnLeftClick += (_, _) => onSaveRequested();
		Append(saveButton);

		var leftPanel = new UIPanel
		{
			BackgroundColor = new Color(19, 24, 33) * 0.9f,
			BorderColor = new Color(72, 94, 126),
		};
		leftPanel.Left.Set(16f, 0f);
		leftPanel.Top.Set(92f, 0f);
		leftPanel.Width.Set(-18f, 0.32f);
		leftPanel.Height.Set(-108f, 1f);
		Append(leftPanel);

		var nameLabel = new UIText("Profile Name", 0.56f, false);
		nameLabel.Left.Set(12f, 0f);
		nameLabel.Top.Set(12f, 0f);
		leftPanel.Append(nameLabel);

		nameBox = new DripTextBox("Type a saved NPC name", "Name this saved NPC profile. Right click elsewhere to leave the field.");
		nameBox.Left.Set(12f, 0f);
		nameBox.Top.Set(36f, 0f);
		nameBox.Width.Set(-24f, 1f);
		nameBox.Height.Set(32f, 0f);
		nameBox.OnLeftClick += (_, _) => FocusNameBox(true);
		leftPanel.Append(nameBox);

		var chatLabel = new UIText("Town Chat", 0.56f, false);
		chatLabel.Left.Set(12f, 0f);
		chatLabel.Top.Set(74f, 0f);
		leftPanel.Append(chatLabel);

		townChatBox = new DripTextBox("Optional Guide-town chat line", "Optional town NPC chat text. Guide sheets use this in GetChat.");
		townChatBox.Left.Set(12f, 0f);
		townChatBox.Top.Set(98f, 0f);
		townChatBox.Width.Set(-24f, 1f);
		townChatBox.Height.Set(32f, 0f);
		townChatBox.OnLeftClick += (_, _) => FocusTownChatBox(true);
		leftPanel.Append(townChatBox);

		slotInfoText = CreateSummaryText(140f);
		leftPanel.Append(slotInfoText);

		sheetInfoText = CreateSummaryText(164f);
		leftPanel.Append(sheetInfoText);

		identityInfoText = CreateSummaryText(188f);
		leftPanel.Append(identityInfoText);

		aiInfoText = CreateSummaryText(212f);
		leftPanel.Append(aiInfoText);

		animationInfoText = CreateSummaryText(236f);
		leftPanel.Append(animationInfoText);

		attackInfoText = CreateSummaryText(260f);
		leftPanel.Append(attackInfoText);

		realNpcInfoText = CreateSummaryText(284f);
		leftPanel.Append(realNpcInfoText);

		var pageLabel = new UIText("Setup Pages", 0.58f, false);
		pageLabel.Left.Set(12f, 0f);
		pageLabel.Top.Set(324f, 0f);
		leftPanel.Append(pageLabel);

		statsPageButton = CreatePageButton("Stats", () => SwitchSetupPage(SetupPage.Stats));
		statsPageButton.Left.Set(12f, 0f);
		statsPageButton.Top.Set(352f, 0f);
		statsPageButton.Width.Set(-24f, 1f);
		leftPanel.Append(statsPageButton);

		attacksPageButton = CreatePageButton("Attacks", () => SwitchSetupPage(SetupPage.Attacks));
		attacksPageButton.Left.Set(12f, 0f);
		attacksPageButton.Top.Set(392f, 0f);
		attacksPageButton.Width.Set(-24f, 1f);
		leftPanel.Append(attacksPageButton);

		spawnPageButton = CreatePageButton("Spawn", () => SwitchSetupPage(SetupPage.Spawn));
		spawnPageButton.Left.Set(12f, 0f);
		spawnPageButton.Top.Set(432f, 0f);
		spawnPageButton.Width.Set(-24f, 1f);
		leftPanel.Append(spawnPageButton);

		dropsPageButton = CreatePageButton("Drops", () => SwitchSetupPage(SetupPage.Drops));
		dropsPageButton.Left.Set(12f, 0f);
		dropsPageButton.Top.Set(472f, 0f);
		dropsPageButton.Width.Set(-24f, 1f);
		leftPanel.Append(dropsPageButton);

		audioPageButton = CreatePageButton("Audio", () => SwitchSetupPage(SetupPage.Audio));
		audioPageButton.Left.Set(12f, 0f);
		audioPageButton.Top.Set(512f, 0f);
		audioPageButton.Width.Set(-24f, 1f);
		leftPanel.Append(audioPageButton);

		settingsPanel = new UIPanel
		{
			BackgroundColor = new Color(19, 24, 33) * 0.9f,
			BorderColor = new Color(72, 94, 126),
		};
		settingsPanel.Left.Set(0f, 0.34f);
		settingsPanel.Top.Set(92f, 0f);
		settingsPanel.Width.Set(-16f, 0.66f);
		settingsPanel.Height.Set(-108f, 1f);
		Append(settingsPanel);

		setupPageTitle = new UIText("Stats", 0.72f, true);
		setupPageTitle.Left.Set(14f, 0f);
		setupPageTitle.Top.Set(12f, 0f);
		settingsPanel.Append(setupPageTitle);

		setupPageSubtitle = new UIText(string.Empty, 0.5f, false)
		{
			IsWrapped = true,
		};
		setupPageSubtitle.Left.Set(14f, 0f);
		setupPageSubtitle.Top.Set(42f, 0f);
		setupPageSubtitle.Width.Set(-28f, 1f);
		settingsPanel.Append(setupPageSubtitle);

		settingsList = new UIList();
		settingsList.Left.Set(12f, 0f);
		settingsList.Top.Set(84f, 0f);
		settingsList.Width.Set(-32f, 1f);
		settingsList.Height.Set(-96f, 1f);
		settingsList.ListPadding = 8f;
		settingsPanel.Append(settingsList);

		var settingsScrollbar = new UIScrollbar();
		settingsScrollbar.Left.Set(-18f, 1f);
		settingsScrollbar.Top.Set(84f, 0f);
		settingsScrollbar.Height.Set(-96f, 1f);
		settingsPanel.Append(settingsScrollbar);
		settingsList.SetScrollbar(settingsScrollbar);

		projectilePanel = new UIPanel
		{
			BackgroundColor = new Color(23, 31, 44) * 0.9f,
			BorderColor = new Color(88, 110, 142),
		};
		projectilePanel.Left.Set(12f, 0f);
		projectilePanel.Top.Set(-236f, 1f);
		projectilePanel.Width.Set(-24f, 1f);
		projectilePanel.Height.Set(224f, 0f);
		settingsPanel.Append(projectilePanel);

		var projectileTitle = new UIText("Projectile Selector", 0.62f, true);
		projectileTitle.Left.Set(12f, 0f);
		projectileTitle.Top.Set(10f, 0f);
		projectilePanel.Append(projectileTitle);

		projectileHintText = new UIText(string.Empty, 0.52f, false)
		{
			IsWrapped = true,
		};
		projectileHintText.Left.Set(12f, 0f);
		projectileHintText.Top.Set(34f, 0f);
		projectileHintText.Width.Set(-28f, 1f);
		projectilePanel.Append(projectileHintText);

		projectilePreviewCard = new ProjectilePreviewCard();
		projectilePreviewCard.Left.Set(12f, 0f);
		projectilePreviewCard.Top.Set(74f, 0f);
		projectilePreviewCard.Width.Set(-28f, 1f);
		projectilePreviewCard.Height.Set(58f, 0f);
		projectilePanel.Append(projectilePreviewCard);

		projectileModeText = new UIText(string.Empty, 0.5f, false)
		{
			IsWrapped = true,
		};
		projectileModeText.Left.Set(12f, 0f);
		projectileModeText.Top.Set(136f, 0f);
		projectileModeText.Width.Set(-28f, 1f);
		projectilePanel.Append(projectileModeText);

		projectileSearchBox = new DripTextBox("Search projectiles by name, mod, #ID, or id:123", "Search loaded projectiles by name, mod, #ID, or id:123.");
		projectileSearchBox.Left.Set(12f, 0f);
		projectileSearchBox.Top.Set(162f, 0f);
		projectileSearchBox.Width.Set(-128f, 1f);
		projectileSearchBox.Height.Set(32f, 0f);
		projectileSearchBox.OnLeftClick += (_, _) => FocusProjectileSearch(true);
		projectilePanel.Append(projectileSearchBox);

		var clearProjectileSearchButton = new UITextPanel<string>("Clear", 0.56f, false)
		{
			BackgroundColor = new Color(62, 74, 95) * 0.94f,
			BorderColor = new Color(118, 147, 187),
		};
		clearProjectileSearchButton.Left.Set(-104f, 1f);
		clearProjectileSearchButton.Top.Set(162f, 0f);
		clearProjectileSearchButton.Width.Set(88f, 0f);
		clearProjectileSearchButton.Height.Set(32f, 0f);
		clearProjectileSearchButton.OnLeftClick += (_, _) =>
		{
			projectileSearchText = string.Empty;
			projectileSearchBox.SetText(string.Empty);
			RebuildProjectileList();
		};
		projectilePanel.Append(clearProjectileSearchButton);

		projectileList = new UIList();
		projectileList.Left.Set(12f, 0f);
		projectileList.Top.Set(200f, 0f);
		projectileList.Width.Set(-32f, 1f);
		projectileList.Height.Set(-212f, 1f);
		projectileList.ListPadding = 8f;
		projectilePanel.Append(projectileList);

		var projectileScrollbar = new UIScrollbar();
		projectileScrollbar.Left.Set(-18f, 1f);
		projectileScrollbar.Top.Set(200f, 0f);
		projectileScrollbar.Height.Set(-212f, 1f);
		projectilePanel.Append(projectileScrollbar);
		projectileList.SetScrollbar(projectileScrollbar);

		selectorPanel = new UIPanel
		{
			BackgroundColor = new Color(23, 31, 44) * 0.96f,
			BorderColor = new Color(88, 110, 142),
		};
		selectorPanel.Left.Set(12f, 0f);
		selectorPanel.Top.Set(84f, 0f);
		selectorPanel.Width.Set(-24f, 1f);
		selectorPanel.Height.Set(-96f, 1f);

		selectorTitleText = new UIText("Selector", 0.62f, true);
		selectorTitleText.Left.Set(12f, 0f);
		selectorTitleText.Top.Set(10f, 0f);
		selectorPanel.Append(selectorTitleText);

		selectorSummaryText = new UIText(string.Empty, 0.5f, false)
		{
			IsWrapped = true,
		};
		selectorSummaryText.Left.Set(12f, 0f);
		selectorSummaryText.Top.Set(36f, 0f);
		selectorSummaryText.Width.Set(-118f, 1f);
		selectorPanel.Append(selectorSummaryText);

		var selectorBackButton = new UITextPanel<string>("Back", 0.56f, false)
		{
			BackgroundColor = new Color(62, 74, 95) * 0.94f,
			BorderColor = new Color(118, 147, 187),
		};
		selectorBackButton.Left.Set(-104f, 1f);
		selectorBackButton.Top.Set(12f, 0f);
		selectorBackButton.Width.Set(88f, 0f);
		selectorBackButton.Height.Set(30f, 0f);
		selectorBackButton.OnLeftClick += (_, _) => CloseSelector();
		selectorPanel.Append(selectorBackButton);

		selectorSearchBox = new DripTextBox("Search selector entries...", "Search the active selector list by name, mod, #ID, or key.");
		selectorSearchBox.Left.Set(12f, 0f);
		selectorSearchBox.Top.Set(78f, 0f);
		selectorSearchBox.Width.Set(-128f, 1f);
		selectorSearchBox.Height.Set(32f, 0f);
		selectorSearchBox.OnLeftClick += (_, _) => FocusSelectorSearch(true);
		selectorPanel.Append(selectorSearchBox);

		var clearSelectorSearchButton = new UITextPanel<string>("Clear", 0.56f, false)
		{
			BackgroundColor = new Color(62, 74, 95) * 0.94f,
			BorderColor = new Color(118, 147, 187),
		};
		clearSelectorSearchButton.Left.Set(-104f, 1f);
		clearSelectorSearchButton.Top.Set(78f, 0f);
		clearSelectorSearchButton.Width.Set(88f, 0f);
		clearSelectorSearchButton.Height.Set(32f, 0f);
		clearSelectorSearchButton.OnLeftClick += (_, _) =>
		{
			selectorSearchText = string.Empty;
			selectorSearchBox.SetText(string.Empty);
			RebuildSelectorList();
		};
		selectorPanel.Append(clearSelectorSearchButton);

		selectorList = new UIList();
		selectorList.Left.Set(12f, 0f);
		selectorList.Top.Set(120f, 0f);
		selectorList.Width.Set(-32f, 1f);
		selectorList.Height.Set(-132f, 1f);
		selectorList.ListPadding = 8f;
		selectorPanel.Append(selectorList);

		var selectorScrollbar = new UIScrollbar();
		selectorScrollbar.Left.Set(-18f, 1f);
		selectorScrollbar.Top.Set(120f, 0f);
		selectorScrollbar.Height.Set(-132f, 1f);
		selectorPanel.Append(selectorScrollbar);
		selectorList.SetScrollbar(selectorScrollbar);

		Refresh();
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		UpdateTextInputs();
	}

	public override void LeftMouseDown(UIMouseEvent evt)
	{
		base.LeftMouseDown(evt);

		if (nameBox != null && !nameBox.ContainsPoint(evt.MousePosition))
			FocusNameBox(false);

		if (townChatBox != null && !townChatBox.ContainsPoint(evt.MousePosition))
			FocusTownChatBox(false);

		if (projectileSearchBox != null && !projectileSearchBox.ContainsPoint(evt.MousePosition))
			FocusProjectileSearch(false);

		if (selectorSearchBox != null && !selectorSearchBox.ContainsPoint(evt.MousePosition))
			FocusSelectorSearch(false);

		if (!ContainsFocusedDialogueLine(evt.MousePosition))
			FocusDialogueLine(-1, false);
	}

	public void Refresh()
	{
		if (nameBox == null || townChatBox == null || projectileSearchBox == null || selectorSearchBox == null || summaryText == null || settingsList == null || projectileList == null || selectorList == null)
			return;

		buildState.SyncTemplateIdentity(session.NpcTemplate);

		nameText = buildState.DisplayName;
		if (!nameBox.Focused)
			nameBox.SetText(nameText);

		townChatText = buildState.GetTownChatText();
		if (!townChatBox.Focused)
			townChatBox.SetText(townChatText);

		if (!projectileSearchBox.Focused)
			projectileSearchBox.SetText(projectileSearchText);

		if (!selectorSearchBox.Focused)
			selectorSearchBox.SetText(selectorSearchText);

		DripNpcTemplateRuntimeDefinition definition = DripNpcTemplateRuntimeCatalog.Get(session.NpcTemplate);
		bool isEnemyProfile = IsEnemyProfile();
		if (currentSelectorMode != SelectorMode.None && !CanUseSelectorMode(currentSelectorMode, isEnemyProfile))
		{
			currentSelectorMode = SelectorMode.None;
			activeEnemyAttackIndex = -1;
		}

		if (builtForEnemyProfile != isEnemyProfile)
			BuildSettingsLayout(isEnemyProfile);

		string realNpcLabel = GetRealNpcStatusLabel();
		summaryText.SetText($"Current sheet: {session.GetNpcTemplateLabel()} | Identity: {DripNpcIdentity.GetLabel(session.NpcTemplate)} | Base AI: {Lang.GetNPCNameValue(definition.VanillaNpcId)} | Real NPC: {realNpcLabel}");
		UpdateSummaryPanel(definition, realNpcLabel, isEnemyProfile);
		UpdatePageChrome(isEnemyProfile);
		UpdateSettings(definition, isEnemyProfile);
		UpdateSelectorView();
	}

	private void UpdateSummaryPanel(DripNpcTemplateRuntimeDefinition definition, string realNpcLabel, bool isEnemyProfile)
	{
		slotInfoText.SetText($"Slot: {GetSlotSummaryText(isEnemyProfile)}");
		sheetInfoText.SetText($"Sheet: {session.GetNpcTemplateLabel()}");
		identityInfoText.SetText($"Identity: {DripNpcIdentity.GetLabel(session.NpcTemplate)}");
		aiInfoText.SetText($"AI: {Lang.GetNPCNameValue(definition.VanillaNpcId)}");
		animationInfoText.SetText($"Animation: {session.GetNpcTemplateLabel()} sheet-driven player poses");
		attackInfoText.SetText(isEnemyProfile
			? $"Attacks: {buildState.GetEnemyAttacks().Count} inherited slot(s), locked to AI"
			: $"Attack: {GetAttackStyleLabel(buildState.AttackStyle)} (locked to AI)");
		realNpcInfoText.SetText($"Real NPC: {realNpcLabel}");
	}

	private void UpdatePageChrome(bool isEnemyProfile)
	{
		statsPageButton?.SetText("Stats");
		attacksPageButton?.SetText("Attacks");
		spawnPageButton?.SetText("Spawn");
		dropsPageButton?.SetText(isEnemyProfile ? "Drops" : "Shop");
		audioPageButton?.SetText(isEnemyProfile ? "Audio" : "Lines");
		ApplyPageButtonStyle(statsPageButton, currentPage == SetupPage.Stats);
		ApplyPageButtonStyle(attacksPageButton, currentPage == SetupPage.Attacks);
		ApplyPageButtonStyle(spawnPageButton, currentPage == SetupPage.Spawn);
		ApplyPageButtonStyle(dropsPageButton, currentPage == SetupPage.Drops);
		ApplyPageButtonStyle(audioPageButton, currentPage == SetupPage.Audio);
		if (attacksPageButton != null)
			attacksPageButton.TextColor = Color.White;
		if (dropsPageButton != null)
			dropsPageButton.TextColor = Color.White;

		if (audioPageButton != null)
			audioPageButton.TextColor = Color.White;

		if (setupPageTitle != null)
		{
			setupPageTitle.SetText(currentPage switch
			{
				SetupPage.Attacks => "Attacks",
				SetupPage.Spawn => "Spawns",
				SetupPage.Drops => isEnemyProfile ? "Drops" : "Shop",
				SetupPage.Audio => isEnemyProfile ? "Audio" : "Lines",
				_ => "Stats",
			});
		}

		if (setupPageSubtitle != null)
		{
			string subtitle = currentPage switch
			{
				SetupPage.Stats when isEnemyProfile => "Base AI first, then sprite/hitbox, then combat stats. Attack tuning lives on the Attacks page.",
				SetupPage.Stats => "Base AI first, then sprite/hitbox, then combat stats. Town attack tuning lives on the Attacks page.",
				SetupPage.Attacks when isEnemyProfile => "Each cluster below is one real attack used by the inherited hostile AI. Every attack keeps the same field order for easier editing.",
				SetupPage.Attacks => "Town attack timing, projectile, and swing settings live here instead of Stats.",
				SetupPage.Spawn when isEnemyProfile => "Control whether this hostile package is enabled, whether it requires Hardmode, when it can spawn, and how often it appears.",
				SetupPage.Spawn => "Control when this town package is eligible to move in, which bosses gate it, and whether it is the active town profile.",
				SetupPage.Drops => isEnemyProfile
					? "Choose the coin reward and item drops for this hostile NPC package."
					: "Pick the items this town NPC should sell in its shop.",
				SetupPage.Audio => isEnemyProfile
					? "Assign supported Terraria sound styles for hit, death, spawn, and attack triggers."
					: "Write up to six dialogue lines for this town NPC. One is chosen at random when the player chats.",
				_ => string.Empty,
			};
			setupPageSubtitle.SetText(subtitle);
		}
	}

	private void SwitchSetupPage(SetupPage page)
	{
		if (currentPage == page)
			return;

		CloseSelector();
		currentPage = page;
		Refresh();
	}

	private static UIText CreateSummaryText(float top)
	{
		var text = new UIText(string.Empty, 0.48f, false);
		text.Left.Set(12f, 0f);
		text.Top.Set(top, 0f);
		text.Width.Set(-24f, 1f);
		return text;
	}

	private static UITextPanel<string> CreatePageButton(string label, Action onClick)
	{
		var button = new UITextPanel<string>(label, 0.56f, false)
		{
			BackgroundColor = new Color(43, 54, 74) * 0.94f,
			BorderColor = new Color(96, 121, 156),
		};
		button.Height.Set(32f, 0f);
		button.OnLeftClick += (_, _) => onClick();
		return button;
	}

	private static void ApplyPageButtonStyle(UITextPanel<string>? button, bool active)
	{
		if (button == null)
			return;

		button.BackgroundColor = active ? new Color(52, 92, 68) * 0.94f : new Color(43, 54, 74) * 0.94f;
		button.BorderColor = active ? new Color(122, 188, 146) : new Color(96, 121, 156);
	}

	private string GetSlotSummaryText(bool isEnemyProfile)
	{
		if (buildState.PreferredPackagedSlotIndex <= 0)
			return isEnemyProfile ? "No hostile slot selected yet" : "No town slot selected yet";

		return isEnemyProfile
			? $"Enemy Slot {buildState.PreferredPackagedSlotIndex:00}"
			: $"Town Slot {buildState.PreferredPackagedSlotIndex:00}";
	}

	private void BuildSettingsLayout(bool isEnemyProfile)
	{
		settingsList.Clear();
		builtForEnemyProfile = isEnemyProfile;

		identitySectionRow = new SectionHeaderRow("Identity", "This saved NPC's identity comes from the sheet selected on the editor page.");
		settingsList.Add(identitySectionRow);

		inheritedAiRow = new InfoRow("Inherited AI", string.Empty);
		settingsList.Add(inheritedAiRow);

		animationRow = new InfoRow("Animation", string.Empty, 62f);
		settingsList.Add(animationRow);

		identityRow = new InfoRow("NPC Identity", string.Empty);
		settingsList.Add(identityRow);

		runtimeTypeRow = new InfoRow("Runtime Type", string.Empty, 62f);
		settingsList.Add(runtimeTypeRow);

		defaultsSectionRow = new SectionHeaderRow("Sprite + Hitbox", "Core ModNPC SetDefaults values for hitbox, sprite scale, and physics.");
		settingsList.Add(defaultsSectionRow);

		widthRow = new StepButtonRow("Hitbox Width", () =>
		{
			StepRuntimeSetting(DripRuntimeStat.Width, -1);
			Refresh();
		},
		() =>
		{
			StepRuntimeSetting(DripRuntimeStat.Width, 1);
			Refresh();
		});
		settingsList.Add(widthRow);

		heightRow = new StepButtonRow("Hitbox Height", () =>
		{
			StepRuntimeSetting(DripRuntimeStat.Height, -1);
			Refresh();
		},
		() =>
		{
			StepRuntimeSetting(DripRuntimeStat.Height, 1);
			Refresh();
		});
		settingsList.Add(heightRow);

		spriteScaleRow = new StepButtonRow("Sprite Scale", () =>
		{
			StepRuntimeSetting(DripRuntimeStat.SpriteScale, -1);
			Refresh();
		},
		() =>
		{
			StepRuntimeSetting(DripRuntimeStat.SpriteScale, 1);
			Refresh();
		});
		settingsList.Add(spriteScaleRow);

		physicsRow = new DualToggleButtonRow("Physics",
			() =>
			{
				ToggleRuntimeFlag(DripRuntimeFlag.NoGravity);
				Refresh();
			},
			() =>
			{
				ToggleRuntimeFlag(DripRuntimeFlag.NoTileCollide);
				Refresh();
			});
		settingsList.Add(physicsRow);

		lavaImmuneRow = new ToggleButtonRow("Lava", "Lava Immune", () =>
		{
			ToggleRuntimeFlag(DripRuntimeFlag.LavaImmune);
			Refresh();
		});
		settingsList.Add(lavaImmuneRow);

		statsSectionRow = new SectionHeaderRow("Combat", isEnemyProfile
			? "Health, armor, contact damage, knockback resistance, and fallback coin value. Direct drops are configured on the Drops page."
			: "Health, armor, damage, knockback resistance, and coin value.");
		settingsList.Add(statsSectionRow);

		maxLifeRow = new StepButtonRow("Health", () =>
		{
			StepStat(DripBuildStat.MaxLife, -1);
			Refresh();
		},
		() =>
		{
			StepStat(DripBuildStat.MaxLife, 1);
			Refresh();
		});
		settingsList.Add(maxLifeRow);

		defenseRow = new StepButtonRow("Armor", () =>
		{
			StepStat(DripBuildStat.Defense, -1);
			Refresh();
		},
		() =>
		{
			StepStat(DripBuildStat.Defense, 1);
			Refresh();
		});
		settingsList.Add(defenseRow);

		damageRow = new StepButtonRow(isEnemyProfile ? "Contact Damage" : "Damage", () =>
		{
			StepStat(DripBuildStat.Damage, -1);
			Refresh();
		},
		() =>
		{
			StepStat(DripBuildStat.Damage, 1);
			Refresh();
		});
		settingsList.Add(damageRow);

		knockbackRow = new StepButtonRow("Knockback Resist", () =>
		{
			StepStat(DripBuildStat.KnockBackResist, -1);
			Refresh();
		},
		() =>
		{
			StepStat(DripBuildStat.KnockBackResist, 1);
			Refresh();
		});
		settingsList.Add(knockbackRow);

		valueRow = new StepButtonRow(isEnemyProfile ? "Fallback Coin" : "Coin Value", () =>
		{
			StepStat(DripBuildStat.Value, -1);
			Refresh();
		},
		() =>
		{
			StepStat(DripBuildStat.Value, 1);
			Refresh();
		});
		settingsList.Add(valueRow);

		attackSectionRow = new SectionHeaderRow("Attack", isEnemyProfile
			? "Each row below is a real attack already used by the inherited vanilla AI. Override those live attack values here instead of stacking a second custom attack."
			: "Attack style is locked to the selected sheet and inherited AI. Projectile and timing settings below follow that style.");
		settingsList.Add(attackSectionRow);

		attackStyleRow = new InfoRow("Attack Style", string.Empty, 54f);
		settingsList.Add(attackStyleRow);

		projectileRow = new ValueButtonRow("Projectile", () => OpenSelector(SelectorMode.Projectile));
		settingsList.Add(projectileRow);

		projectileSpeedRow = new StepButtonRow("Projectile Speed", () =>
		{
			StepAttackSetting(DripAttackSetting.ProjectileSpeed, -1);
			Refresh();
		},
		() =>
		{
			StepAttackSetting(DripAttackSetting.ProjectileSpeed, 1);
			Refresh();
		});
		settingsList.Add(projectileSpeedRow);

		if (isEnemyProfile)
		{
			RebuildEnemyAttackRows();
			enemyAttackCooldownRow = new StepButtonRow("Attack Cooldown", () =>
			{
				StepAttackSetting(DripAttackSetting.EnemyAttackCooldown, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.EnemyAttackCooldown, 1);
				Refresh();
			});
			settingsList.Add(enemyAttackCooldownRow);

			enemyAttackVisualRow = new StepButtonRow("Attack Windup", () =>
			{
				StepAttackSetting(DripAttackSetting.EnemyAttackVisualTime, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.EnemyAttackVisualTime, 1);
				Refresh();
			});
			settingsList.Add(enemyAttackVisualRow);
		}
		else
		{
			townAttackCooldownRow = new StepButtonRow("Atk Cooldown", () =>
			{
				StepAttackSetting(DripAttackSetting.TownAttackCooldown, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownAttackCooldown, 1);
				Refresh();
			});
			settingsList.Add(townAttackCooldownRow);

			townRandomCooldownRow = new StepButtonRow("Extra Cool", () =>
			{
				StepAttackSetting(DripAttackSetting.TownRandomExtraCooldown, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownRandomExtraCooldown, 1);
				Refresh();
			});
			settingsList.Add(townRandomCooldownRow);

			townAttackTimeRow = new StepButtonRow("Attack Time", () =>
			{
				StepAttackSetting(DripAttackSetting.TownAttackTime, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownAttackTime, 1);
				Refresh();
			});
			settingsList.Add(townAttackTimeRow);

			townAttackChanceRow = new StepButtonRow("Attack Chance", () =>
			{
				StepAttackSetting(DripAttackSetting.TownAttackAverageChance, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownAttackAverageChance, 1);
				Refresh();
			});
			settingsList.Add(townAttackChanceRow);

			townDangerRangeRow = new StepButtonRow("Danger Range", () =>
			{
				StepAttackSetting(DripAttackSetting.TownDangerDetectRange, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownDangerDetectRange, 1);
				Refresh();
			});
			settingsList.Add(townDangerRangeRow);

			townProjectileDelayRow = new StepButtonRow("Proj Delay", () =>
			{
				StepAttackSetting(DripAttackSetting.TownProjectileDelay, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownProjectileDelay, 1);
				Refresh();
			});
			settingsList.Add(townProjectileDelayRow);

			townGravityRow = new StepButtonRow("Gravity", () =>
			{
				StepAttackSetting(DripAttackSetting.TownGravityCorrection, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownGravityCorrection, 1);
				Refresh();
			});
			settingsList.Add(townGravityRow);

			townRandomOffsetRow = new StepButtonRow("Aim Offset", () =>
			{
				StepAttackSetting(DripAttackSetting.TownRandomOffset, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownRandomOffset, 1);
				Refresh();
			});
			settingsList.Add(townRandomOffsetRow);

			townAuraLightRow = new StepButtonRow("Aura Light", () =>
			{
				StepAttackSetting(DripAttackSetting.TownAuraLightMultiplier, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownAuraLightMultiplier, 1);
				Refresh();
			});
			settingsList.Add(townAuraLightRow);

			townSwingWidthRow = new StepButtonRow("Swing Width", () =>
			{
				StepAttackSetting(DripAttackSetting.TownSwingItemWidth, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownSwingItemWidth, 1);
				Refresh();
			});
			settingsList.Add(townSwingWidthRow);

			townSwingHeightRow = new StepButtonRow("Swing Height", () =>
			{
				StepAttackSetting(DripAttackSetting.TownSwingItemHeight, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownSwingItemHeight, 1);
				Refresh();
			});
			settingsList.Add(townSwingHeightRow);

			townBetweenShotsRow = new ToggleButtonRow("Shoot Mode", "Between Shots", () =>
			{
				ToggleAttackFlag(DripAttackFlag.TownInBetweenShots);
				Refresh();
			});
			settingsList.Add(townBetweenShotsRow);

			townHatOffsetRow = new StepButtonRow("Hat Offset", () =>
			{
				StepAttackSetting(DripAttackSetting.TownHatOffsetY, -1);
				Refresh();
			},
			() =>
			{
				StepAttackSetting(DripAttackSetting.TownHatOffsetY, 1);
				Refresh();
			});
			settingsList.Add(townHatOffsetRow);
		}

		spawnSectionRow = new SectionHeaderRow("Spawn Settings", string.Empty);
		settingsList.Add(spawnSectionRow);

		spawnSummaryRow = new InfoRow("Spawn Summary", string.Empty, 62f);
		settingsList.Add(spawnSummaryRow);

		if (isEnemyProfile)
		{
			spawnWeightRow = new StepButtonRow("Spawn Weight", () =>
			{
				StepStat(DripBuildStat.SpawnWeight, -1);
				Refresh();
			},
			() =>
			{
				StepStat(DripBuildStat.SpawnWeight, 1);
				Refresh();
			});
			settingsList.Add(spawnWeightRow);

			enemyEnabledRow = new ToggleButtonRow("Enabled", "Spawn Pool", () =>
			{
				ToggleEnemyFlag(DripEnemySpawnFlag.Enabled);
				Refresh();
			});
			settingsList.Add(enemyEnabledRow);

			enemyHardmodeRow = new ToggleButtonRow("Progression", "Hardmode Only", () =>
			{
				ToggleEnemyFlag(DripEnemySpawnFlag.RequireHardmode);
				Refresh();
			});
			settingsList.Add(enemyHardmodeRow);

			timeWindowRow = new DualToggleButtonRow("Time Window",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.AllowDay);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.AllowNight);
					Refresh();
				});
			settingsList.Add(timeWindowRow);

			depthRow = new DualToggleButtonRow("Depth",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Surface);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Underground);
					Refresh();
				});
			settingsList.Add(depthRow);

			depthSpecialRow = new DualToggleButtonRow("Depth 2",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Sky);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Underworld);
					Refresh();
				});
			settingsList.Add(depthSpecialRow);

			biomeARow = new DualToggleButtonRow("Biomes A",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Forest);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Desert);
					Refresh();
				});
			settingsList.Add(biomeARow);

			biomeBRow = new DualToggleButtonRow("Biomes B",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Snow);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Jungle);
					Refresh();
				});
			settingsList.Add(biomeBRow);

			biomeCRow = new DualToggleButtonRow("Biomes C",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Hallow);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Corruption);
					Refresh();
				});
			settingsList.Add(biomeCRow);

			biomeDRow = new DualToggleButtonRow("Biomes D",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Crimson);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Dungeon);
					Refresh();
				});
			settingsList.Add(biomeDRow);

			biomeERow = new DualToggleButtonRow("Biomes E",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Mushroom);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Meteor);
					Refresh();
				});
			settingsList.Add(biomeERow);

			biomeFRow = new DualToggleButtonRow("Biomes F",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Granite);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Marble);
					Refresh();
				});
			settingsList.Add(biomeFRow);

			biomeGRow = new DualToggleButtonRow("Biomes G",
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Hive);
					Refresh();
				},
				() =>
				{
					ToggleEnemyFlag(DripEnemySpawnFlag.Graveyard);
					Refresh();
				});
			settingsList.Add(biomeGRow);
		}
		else
		{
			townEnabledRow = new ToggleButtonRow("Enabled", "Town Candidate", () =>
			{
				ToggleTownFlag(DripTownSpawnFlag.Enabled);
				Refresh();
			});
			settingsList.Add(townEnabledRow);

			townActiveRow = new ToggleButtonRow("Active", "Use This Profile", () =>
			{
				ToggleTownFlag(DripTownSpawnFlag.ActiveTownProfile);
				Refresh();
			});
			settingsList.Add(townActiveRow);

			bossGatesRow = new DualToggleButtonRow("Boss Gates",
				() =>
				{
					ToggleTownFlag(DripTownSpawnFlag.RequireBoss1);
					Refresh();
				},
				() =>
				{
					ToggleTownFlag(DripTownSpawnFlag.RequireBoss3);
					Refresh();
				});
			settingsList.Add(bossGatesRow);

			townChecksRow = new DualToggleButtonRow("Town Checks",
				() =>
				{
					ToggleTownFlag(DripTownSpawnFlag.RequireHardmode);
					Refresh();
				},
				() =>
				{
					ToggleTownFlag(DripTownSpawnFlag.RequireForestHousing);
					Refresh();
				});
			settingsList.Add(townChecksRow);
		}

		dropsSectionRow = new SectionHeaderRow("Drops", "Coins and item drops for hostile NPC packages.");
		settingsList.Add(dropsSectionRow);

		moneyRow = new StepButtonRow("Money", () =>
		{
			StepDropMoney(-1);
			Refresh();
		},
		() =>
		{
			StepDropMoney(1);
			Refresh();
		});
		settingsList.Add(moneyRow);

		dropItemRows = new ValueButtonRow[3];
		dropMinRows = new StepButtonRow[3];
		dropMaxRows = new StepButtonRow[3];
		dropChanceRows = new StepButtonRow[3];
		for (int index = 0; index < 3; index++)
		{
			int dropIndex = index;
			dropItemRows[index] = new ValueButtonRow($"Drop {index + 1}", () =>
			{
				OpenSelector((SelectorMode)((int)SelectorMode.DropItem1 + dropIndex));
			});
			settingsList.Add(dropItemRows[index]);

			dropMinRows[index] = new StepButtonRow($"Min {index + 1}", () =>
			{
				StepDropSetting(DripDropSetting.MinStack, dropIndex, -1);
				Refresh();
			},
			() =>
			{
				StepDropSetting(DripDropSetting.MinStack, dropIndex, 1);
				Refresh();
			});
			settingsList.Add(dropMinRows[index]);

			dropMaxRows[index] = new StepButtonRow($"Max {index + 1}", () =>
			{
				StepDropSetting(DripDropSetting.MaxStack, dropIndex, -1);
				Refresh();
			},
			() =>
			{
				StepDropSetting(DripDropSetting.MaxStack, dropIndex, 1);
				Refresh();
			});
			settingsList.Add(dropMaxRows[index]);

			dropChanceRows[index] = new StepButtonRow($"Chance {index + 1}", () =>
			{
				StepDropSetting(DripDropSetting.ChanceDenominator, dropIndex, -1);
				Refresh();
			},
			() =>
			{
				StepDropSetting(DripDropSetting.ChanceDenominator, dropIndex, 1);
				Refresh();
			});
			settingsList.Add(dropChanceRows[index]);
		}

		shopSectionRow = new SectionHeaderRow("Shop", "Choose the items this town NPC can sell.");
		settingsList.Add(shopSectionRow);

		shopItemRows = new ValueButtonRow[DripNpcShopSettings.SlotCount];
		for (int index = 0; index < shopItemRows.Length; index++)
		{
			int shopIndex = index;
			shopItemRows[index] = new ValueButtonRow($"Shop {index + 1}", () =>
			{
				OpenSelector((SelectorMode)((int)SelectorMode.ShopItem1 + shopIndex));
			});
			settingsList.Add(shopItemRows[index]);
		}

		audioSectionRow = new SectionHeaderRow("Audio", "Supported Terraria sound styles for combat and lifecycle triggers.");
		settingsList.Add(audioSectionRow);

		hitSoundRow = new ValueButtonRow("Hit Sound", () => OpenSelector(SelectorMode.HitSound));
		settingsList.Add(hitSoundRow);

		deathSoundRow = new ValueButtonRow("Death Sound", () => OpenSelector(SelectorMode.DeathSound));
		settingsList.Add(deathSoundRow);

		spawnSoundRow = new ValueButtonRow("Spawn Sound", () => OpenSelector(SelectorMode.SpawnSound));
		settingsList.Add(spawnSoundRow);

		attackSoundRow = new ValueButtonRow("Attack Sound", () => OpenSelector(SelectorMode.AttackSound));
		settingsList.Add(attackSoundRow);

		linesSectionRow = new SectionHeaderRow("Lines", "These lines are used by GetChat. Blank entries are ignored.");
		settingsList.Add(linesSectionRow);

		dialogueLineRows = new TextInputRow[DripNpcDialogueSettings.LineCount];
		for (int index = 0; index < dialogueLineRows.Length; index++)
		{
			int lineIndex = index;
			dialogueLineRows[index] = new TextInputRow($"Line {index + 1}", "Optional town NPC dialog line.");
			dialogueLineRows[index].OnFocusRequested += () => FocusDialogueLine(lineIndex, true);
			settingsList.Add(dialogueLineRows[index]);
		}

		ApplyCurrentSetupPageLayout(isEnemyProfile);
	}

	private void UpdateSettings(DripNpcTemplateRuntimeDefinition definition, bool isEnemyProfile)
	{
		identityRow.SetValue($"{DripNpcIdentity.GetLabel(session.NpcTemplate)} from the {session.GetNpcTemplateLabel()} sheet.");
		runtimeTypeRow.SetValue(GetRuntimeTypeSummary());
		inheritedAiRow.SetValue(Lang.GetNPCNameValue(definition.VanillaNpcId));
		animationRow.SetValue($"Sheet-driven player pose export. Runtime animation order follows the {session.GetNpcTemplateLabel()} sheet.");

		widthRow.SetValue(buildState.GetRuntimeStatLabel(DripRuntimeStat.Width));
		heightRow.SetValue(buildState.GetRuntimeStatLabel(DripRuntimeStat.Height));
		spriteScaleRow.SetValue(buildState.GetRuntimeStatLabel(DripRuntimeStat.SpriteScale));
		physicsRow.SetState(("No Gravity", buildState.RuntimeDefaults.NoGravity), ("No Tile", buildState.RuntimeDefaults.NoTileCollide));
		lavaImmuneRow.SetState("Lava Immune", buildState.RuntimeDefaults.LavaImmune);

		maxLifeRow.SetValue(buildState.GetStatLabel(DripBuildStat.MaxLife));
		damageRow.SetValue(buildState.GetStatLabel(DripBuildStat.Damage));
		defenseRow.SetValue(buildState.GetStatLabel(DripBuildStat.Defense));
		knockbackRow.SetValue(buildState.GetStatLabel(DripBuildStat.KnockBackResist));
		valueRow.SetValue(buildState.GetStatLabel(DripBuildStat.Value));

		if (isEnemyProfile)
		{
			attackStyleRow.SetValue($"{buildState.GetEnemyAttacks().Count} inherited attack slot(s). Primary family: {GetAttackStyleLabel(GetPrimaryEnemyAttackStyle())}. Locked to {Lang.GetNPCNameValue(definition.VanillaNpcId)} AI.");
			attackSectionRow.SetSubtitle("These are the real attacks used by the inherited vanilla AI. Changing them overrides the live attack instead of adding a second one.");
			RebuildEnemyAttackRows();
			UpdateEnemyAttackRows();
			spawnSectionRow.SetSubtitle("These control whether the saved enemy is enabled, whether it needs Hardmode, and when it enters Terraria's normal spawn pool.");
			spawnSummaryRow.SetValue(BuildEnemySpawnSummary());
			spawnWeightRow.SetValue(buildState.GetStatLabel(DripBuildStat.SpawnWeight));
			enemyEnabledRow.SetState("Spawn Pool", buildState.EnemySpawn.Enabled);
			enemyHardmodeRow.SetState("Hardmode Only", buildState.EnemySpawn.RequireHardmode);
			timeWindowRow.SetState(("Day", buildState.EnemySpawn.AllowDay), ("Night", buildState.EnemySpawn.AllowNight));
			depthRow.SetState(("Surface", buildState.EnemySpawn.Surface), ("Underground", buildState.EnemySpawn.Underground));
			depthSpecialRow.SetState(("Sky", buildState.EnemySpawn.Sky), ("Underworld", buildState.EnemySpawn.Underworld));
			biomeARow.SetState(("Forest", buildState.EnemySpawn.Forest), ("Desert", buildState.EnemySpawn.Desert));
			biomeBRow.SetState(("Snow", buildState.EnemySpawn.Snow), ("Jungle", buildState.EnemySpawn.Jungle));
			biomeCRow.SetState(("Hallow", buildState.EnemySpawn.Hallow), ("Corrupt", buildState.EnemySpawn.Corruption));
			biomeDRow.SetState(("Crimson", buildState.EnemySpawn.Crimson), ("Dungeon", buildState.EnemySpawn.Dungeon));
			biomeERow.SetState(("Mushroom", buildState.EnemySpawn.Mushroom), ("Meteor", buildState.EnemySpawn.Meteor));
			biomeFRow.SetState(("Granite", buildState.EnemySpawn.Granite), ("Marble", buildState.EnemySpawn.Marble));
			biomeGRow.SetState(("Hive", buildState.EnemySpawn.Hive), ("Graveyard", buildState.EnemySpawn.Graveyard));
			dropsSectionRow.SetSubtitle("Money sets the coin payout. Each drop slot can open an item selector and tune stack/chance.");
			moneyRow.SetValue(GetMoneyLabel());
			for (int index = 0; index < 3; index++)
			{
				dropItemRows[index].SetValue(buildState.GetDropItemLabel(index));
				dropMinRows[index].SetValue(buildState.GetDropSettingLabel(DripDropSetting.MinStack, index));
				dropMaxRows[index].SetValue(buildState.GetDropSettingLabel(DripDropSetting.MaxStack, index));
				dropChanceRows[index].SetValue(buildState.GetDropSettingLabel(DripDropSetting.ChanceDenominator, index));
			}

			audioSectionRow.SetSubtitle("These use supported Terraria sound entries. Hit and death wire into NPC sound fields; spawn and attack play when those events fire.");
			hitSoundRow.SetValue(buildState.GetAudioLabel(DripAudioTrigger.Hit));
			deathSoundRow.SetValue(buildState.GetAudioLabel(DripAudioTrigger.Death));
			spawnSoundRow.SetValue(buildState.GetAudioLabel(DripAudioTrigger.Spawn));
			attackSoundRow.SetValue(buildState.GetAudioLabel(DripAudioTrigger.Attack));
		}
		else
		{
			bool usesProjectile = UsesProjectileSelector();
			attackStyleRow.SetValue($"{GetAttackStyleLabel(buildState.AttackStyle)}. Locked to {Lang.GetNPCNameValue(definition.VanillaNpcId)} AI.");
			projectileRow.SetValue(usesProjectile
				? buildState.GetProjectileLabel()
				: $"Not used by {GetAttackStyleLabel(buildState.AttackStyle)}");
			projectileRow.SetMuted(!usesProjectile);
			projectileSpeedRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.ProjectileSpeed));
			projectileSpeedRow.SetMuted(!usesProjectile);
			attackSectionRow.SetSubtitle("Guide-town runtime settings map into TownNPCAttack* hooks and NPCID.Sets values.");
			townAttackCooldownRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownAttackCooldown));
			townRandomCooldownRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownRandomExtraCooldown));
			townAttackTimeRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownAttackTime));
			townAttackChanceRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownAttackAverageChance));
			townDangerRangeRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownDangerDetectRange));
			townProjectileDelayRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownProjectileDelay));
			townGravityRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownGravityCorrection));
			townRandomOffsetRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownRandomOffset));
			townAuraLightRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownAuraLightMultiplier));
			townSwingWidthRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownSwingItemWidth));
			townSwingHeightRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownSwingItemHeight));
			townBetweenShotsRow.SetState("Between Shots", buildState.AttackSettings.TownInBetweenShots);
			townHatOffsetRow.SetValue(buildState.GetAttackSettingLabel(DripAttackSetting.TownHatOffsetY));
			spawnSectionRow.SetSubtitle("These apply to town NPC packages and gate whether the slot can move in.");
			spawnSummaryRow.SetValue(BuildTownSpawnSummary());
			townEnabledRow.SetState("Town Candidate", buildState.TownSpawn.Enabled);
			townActiveRow.SetState("Use This Profile", buildState.TownSpawn.ActiveTownProfile);
			bossGatesRow.SetState(("Boss 1", buildState.TownSpawn.RequireBoss1Defeated), ("Skeletron", buildState.TownSpawn.RequireBoss3Defeated));
			townChecksRow.SetState(("Hardmode", buildState.TownSpawn.RequireHardmode), ("Surface House", buildState.TownSpawn.RequireForestHousing));
			shopSectionRow.SetSubtitle("Pick the items this town NPC should sell. Empty slots are skipped.");
			for (int index = 0; index < shopItemRows.Length; index++)
				shopItemRows[index].SetValue(buildState.GetShopItemLabel(index));
			linesSectionRow.SetSubtitle("These lines are picked at random when the player chats with the NPC.");
			for (int index = 0; index < dialogueLineRows.Length; index++)
			{
				dialogueLineRows[index].SetText(buildState.GetDialogueLine(index));
				dialogueLineRows[index].SetPlaceholder(index == 0 ? "Primary chat line" : $"Optional line {index + 1}");
			}
		}

		ApplyCurrentSetupPageLayout(isEnemyProfile);
	}

	private void ApplyCurrentSetupPageLayout(bool isEnemyProfile)
	{
		settingsList.Clear();

		if (currentPage == SetupPage.Stats)
		{
			AddSettingsRows(
				identitySectionRow,
				inheritedAiRow,
				animationRow,
				identityRow,
				runtimeTypeRow,
				defaultsSectionRow,
				widthRow,
				heightRow,
				spriteScaleRow,
				physicsRow,
				lavaImmuneRow,
				statsSectionRow,
				maxLifeRow,
				defenseRow,
				damageRow,
				knockbackRow,
				valueRow);
		}
		else if (currentPage == SetupPage.Attacks)
		{
			AddSettingsRows(attackSectionRow, attackStyleRow);

			if (isEnemyProfile)
			{
				AddEnemyAttackRows();
			}
			else
			{
				AddSettingsRows(
					projectileRow,
					projectileSpeedRow,
					townAttackCooldownRow,
					townRandomCooldownRow,
					townAttackTimeRow,
					townAttackChanceRow,
					townDangerRangeRow,
					townProjectileDelayRow,
					townGravityRow,
					townRandomOffsetRow,
					townAuraLightRow,
					townSwingWidthRow,
					townSwingHeightRow,
					townBetweenShotsRow,
					townHatOffsetRow);
			}
		}
		else if (currentPage == SetupPage.Spawn)
		{
			AddSettingsRows(spawnSectionRow, spawnSummaryRow);

			if (isEnemyProfile)
			{
				AddSettingsRows(
					spawnWeightRow,
					enemyEnabledRow,
					enemyHardmodeRow,
					timeWindowRow,
					depthRow,
					depthSpecialRow,
					biomeARow,
					biomeBRow,
					biomeCRow,
					biomeDRow,
					biomeERow,
					biomeFRow,
					biomeGRow);
			}
			else
			{
				AddSettingsRows(
					townEnabledRow,
					townActiveRow,
					bossGatesRow,
					townChecksRow);
			}
		}
		else if (currentPage == SetupPage.Drops)
		{
			if (isEnemyProfile)
			{
				AddSettingsRows(dropsSectionRow, moneyRow);
				for (int index = 0; index < 3; index++)
					AddSettingsRows(dropItemRows[index], dropMinRows[index], dropMaxRows[index], dropChanceRows[index]);
			}
			else
			{
				AddSettingsRows(shopSectionRow);
				for (int index = 0; index < shopItemRows.Length; index++)
					AddSettingsRows(shopItemRows[index]);
			}
		}
		else
		{
			if (isEnemyProfile)
			{
				AddSettingsRows(audioSectionRow, hitSoundRow, deathSoundRow, spawnSoundRow, attackSoundRow);
			}
			else
			{
				AddSettingsRows(linesSectionRow);
				for (int index = 0; index < dialogueLineRows.Length; index++)
					AddSettingsRows(dialogueLineRows[index]);
			}
		}

		bool selectorOpen = currentSelectorMode != SelectorMode.None;
		settingsList.Height.Set(-96f, 1f);
		if (projectilePanel?.Parent == settingsPanel)
			projectilePanel.Remove();

		if (selectorOpen)
		{
			if (selectorPanel?.Parent != settingsPanel)
				settingsPanel.Append(selectorPanel);
		}
		else if (selectorPanel?.Parent == settingsPanel)
		{
			selectorPanel.Remove();
		}

		settingsList.RecalculateChildren();
		if (settingsList != null)
			settingsList.Recalculate();
	}

	private void AddSettingsRows(params UIElement?[] rows)
	{
		for (int index = 0; index < rows.Length; index++)
		{
			if (rows[index] != null)
				settingsList.Add(rows[index]!);
		}
	}

	private void AddEnemyAttackRows()
	{
		for (int index = 0; index < enemyAttackRows.Count; index++)
		{
			EnemyAttackRowSet rows = enemyAttackRows[index];
			AddSettingsRows(rows.Header, rows.Source);
			if (rows.Projectile != null)
				AddSettingsRows(rows.Projectile);

			AddSettingsRows(rows.Damage);
			if (rows.ProjectileSpeed != null)
				AddSettingsRows(rows.ProjectileSpeed);
			if (rows.ProjectileScale != null)
				AddSettingsRows(rows.ProjectileScale);

			AddSettingsRows(rows.Cooldown, rows.Visual);
		}
	}

	private void RebuildEnemyAttackRows()
	{
		enemyAttackRows.Clear();

		IReadOnlyList<DripNpcEnemyAttackOverride> attacks = buildState.GetEnemyAttacks();
		IReadOnlyList<DripNpcEnemyAttackDefinition> definitions = DripNpcEnemyAttackCatalog.GetDefinitions(session.NpcTemplate);
		if (activeEnemyAttackIndex >= attacks.Count)
			activeEnemyAttackIndex = attacks.Count > 0 ? 0 : -1;

		for (int index = 0; index < attacks.Count; index++)
		{
			int capturedIndex = index;
			DripNpcEnemyAttackOverride attack = attacks[index];
			DripNpcEnemyAttackDefinition definition = index < definitions.Count ? definitions[index] : default;
			var rowSet = new EnemyAttackRowSet
			{
				Header = new SectionHeaderRow(GetEnemyAttackTitle(index, attack, attacks.Count), BuildEnemyAttackSubtitle(definition, attack)),
				Source = new InfoRow("What This Overrides", BuildEnemyAttackSourceText(definition, attack), 62f),
				Damage = new StepButtonRow(attack.UsesProjectile ? "Projectile Damage" : "Attack Damage", () =>
				{
					buildState.StepEnemyAttackDamage(capturedIndex, -1);
					setFooterAction($"{attack.Label} damage updated to {buildState.GetEnemyAttackDamageLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				},
				() =>
				{
					buildState.StepEnemyAttackDamage(capturedIndex, 1);
					setFooterAction($"{attack.Label} damage updated to {buildState.GetEnemyAttackDamageLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				}),
				Cooldown = new StepButtonRow("Attack Cooldown", () =>
				{
					buildState.StepEnemyAttackCooldown(capturedIndex, -1);
					setFooterAction($"{attack.Label} cooldown updated to {buildState.GetEnemyAttackCooldownLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				},
				() =>
				{
					buildState.StepEnemyAttackCooldown(capturedIndex, 1);
					setFooterAction($"{attack.Label} cooldown updated to {buildState.GetEnemyAttackCooldownLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				}),
				Visual = new StepButtonRow("Attack Windup", () =>
				{
					buildState.StepEnemyAttackVisualTime(capturedIndex, -1);
					setFooterAction($"{attack.Label} windup updated to {buildState.GetEnemyAttackVisualTimeLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				},
				() =>
				{
					buildState.StepEnemyAttackVisualTime(capturedIndex, 1);
					setFooterAction($"{attack.Label} windup updated to {buildState.GetEnemyAttackVisualTimeLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				}),
			};

			if (attack.UsesProjectile)
			{
				rowSet.Projectile = new ValueButtonRow("Projectile", () => OpenSelector(SelectorMode.Projectile, capturedIndex));
				rowSet.ProjectileSpeed = new StepButtonRow("Projectile Speed", () =>
				{
					buildState.StepEnemyAttackProjectileSpeed(capturedIndex, -1);
					setFooterAction($"{attack.Label} projectile speed updated to {buildState.GetEnemyAttackProjectileSpeedLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				},
				() =>
				{
					buildState.StepEnemyAttackProjectileSpeed(capturedIndex, 1);
					setFooterAction($"{attack.Label} projectile speed updated to {buildState.GetEnemyAttackProjectileSpeedLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				});
				rowSet.ProjectileScale = new StepButtonRow("Projectile Size", () =>
				{
					buildState.StepEnemyAttackProjectileScale(capturedIndex, -1);
					setFooterAction($"{attack.Label} projectile size updated to {buildState.GetEnemyAttackProjectileScaleLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				},
				() =>
				{
					buildState.StepEnemyAttackProjectileScale(capturedIndex, 1);
					setFooterAction($"{attack.Label} projectile size updated to {buildState.GetEnemyAttackProjectileScaleLabel(capturedIndex)}.", Color.LightBlue);
					Refresh();
				});
			}

			enemyAttackRows.Add(rowSet);
		}
	}

	private void UpdateEnemyAttackRows()
	{
		for (int index = 0; index < enemyAttackRows.Count; index++)
		{
			EnemyAttackRowSet rowSet = enemyAttackRows[index];
			DripNpcEnemyAttackOverride attack = buildState.GetEnemyAttack(index);
			rowSet.Damage.SetValue(buildState.GetEnemyAttackDamageLabel(index));
			rowSet.Cooldown.SetValue(buildState.GetEnemyAttackCooldownLabel(index));
			rowSet.Visual.SetValue(buildState.GetEnemyAttackVisualTimeLabel(index));
			rowSet.Projectile?.SetValue(buildState.GetEnemyAttackProjectileLabel(index));
			rowSet.ProjectileSpeed?.SetValue(buildState.GetEnemyAttackProjectileSpeedLabel(index));
			rowSet.ProjectileScale?.SetValue(buildState.GetEnemyAttackProjectileScaleLabel(index));
			rowSet.Projectile?.SetMuted(!attack.UsesProjectile);
			rowSet.ProjectileSpeed?.SetMuted(!attack.UsesProjectile);
			rowSet.ProjectileScale?.SetMuted(!attack.UsesProjectile);
		}
	}

	private static string GetEnemyAttackTitle(int index, DripNpcEnemyAttackOverride attack, int totalCount)
	{
		return totalCount <= 1 ? $"Attack: {attack.Label}" : $"Attack {index + 1}: {attack.Label}";
	}

	private static string BuildEnemyAttackSubtitle(DripNpcEnemyAttackDefinition definition, DripNpcEnemyAttackOverride attack)
	{
		if (!attack.UsesProjectile)
			return "Inherited melee/contact attack. Changing these values overrides the live vanilla strike timing instead of adding another attack.";

		return $"Inherited {GetAttackStyleLabel(attack.Style).ToLowerInvariant()} attack. Override the live projectile, damage, speed, size, cooldown, and windup used by this vanilla AI attack.";
	}

	private static string BuildEnemyAttackSourceText(DripNpcEnemyAttackDefinition definition, DripNpcEnemyAttackOverride attack)
	{
		if (!attack.UsesProjectile)
			return "Vanilla source: melee/contact hit. No projectile is created for this attack.";

		List<string> sourceParts = [];
		if (definition.VanillaProjectileTypes != null && definition.VanillaProjectileTypes.Length > 0)
		{
			string[] projectileNames = new string[definition.VanillaProjectileTypes.Length];
			for (int index = 0; index < definition.VanillaProjectileTypes.Length; index++)
			{
				int projectileType = definition.VanillaProjectileTypes[index];
				projectileNames[index] = DripProjectileCatalog.GetEntry(projectileType)?.Name ?? $"Projectile #{projectileType}";
			}

			sourceParts.Add($"projectile(s): {string.Join(" / ", projectileNames)}");
		}

		if (definition.VanillaNpcTypes != null && definition.VanillaNpcTypes.Length > 0)
		{
			string[] npcNames = new string[definition.VanillaNpcTypes.Length];
			for (int index = 0; index < definition.VanillaNpcTypes.Length; index++)
			{
				int npcType = definition.VanillaNpcTypes[index];
				npcNames[index] = Lang.GetNPCNameValue(npcType);
			}

			sourceParts.Add($"attack NPC(s): {string.Join(" / ", npcNames)}");
		}

		if (sourceParts.Count == 0)
			return "Vanilla source: projectile or attack NPC. Pick a replacement projectile if you want to override it.";

		return $"Vanilla source {string.Join(" | ", sourceParts)}.";
	}

	private DripNpcAttackStyle GetPrimaryEnemyAttackStyle()
	{
		IReadOnlyList<DripNpcEnemyAttackOverride> attacks = buildState.GetEnemyAttacks();
		return attacks.Count > 0 ? attacks[0].Style : buildState.AttackStyle;
	}

	private UIElement CreateSectionHeader(string title, string subtitle)
	{
		var panel = new UIPanel
		{
			BackgroundColor = new Color(31, 40, 56) * 0.94f,
			BorderColor = new Color(90, 113, 147),
		};
		panel.Width.Set(-6f, 1f);
		panel.Height.Set(54f, 0f);

		var titleText = new UIText(title, 0.58f, false);
		titleText.Left.Set(10f, 0f);
		titleText.Top.Set(4f, 0f);
		panel.Append(titleText);

		var subtitleText = new UIText(subtitle, 0.42f, false)
		{
			IsWrapped = true,
		};
		subtitleText.Left.Set(10f, 0f);
		subtitleText.Top.Set(24f, 0f);
		subtitleText.Width.Set(-20f, 1f);
		panel.Append(subtitleText);

		return panel;
	}

	private UIElement CreateInfoRow(string label, string value, float height = 54f)
	{
		var panel = new UIPanel
		{
			BackgroundColor = new Color(29, 37, 51) * 0.94f,
			BorderColor = new Color(86, 107, 138),
		};
		panel.Width.Set(-6f, 1f);
		panel.Height.Set(height, 0f);

		var labelText = new UIText(label, 0.5f, false);
		labelText.Left.Set(10f, 0f);
		labelText.Top.Set(5f, 0f);
		panel.Append(labelText);

		var valueText = new UIText(value, 0.46f, false)
		{
			IsWrapped = true,
		};
		valueText.Left.Set(10f, 0f);
		valueText.Top.Set(22f, 0f);
		valueText.Width.Set(-20f, 1f);
		panel.Append(valueText);

		return panel;
	}

	private UIElement CreateCycleButtonRow(string label, string value, Action nextAction, Action previousAction)
	{
		UITextPanel<string> button = CreateValueButton(value);
		button.OnLeftClick += (_, _) =>
		{
			nextAction();
			Refresh();
		};
		button.OnRightClick += (_, _) =>
		{
			previousAction();
			Refresh();
		};

		return CreateValueRow(label, button);
	}

	private UIElement CreateActionButtonRow(string label, string value, Action action)
	{
		UITextPanel<string> button = CreateValueButton(value);
		button.OnLeftClick += (_, _) => action();
		return CreateValueRow(label, button);
	}

	private UIElement CreateValueRow(string label, UITextPanel<string> button)
	{
		var row = new UIElement();
		row.Width.Set(-6f, 1f);
		row.Height.Set(34f, 0f);

		var labelText = new UIText(label, 0.54f, false);
		labelText.Left.Set(2f, 0f);
		labelText.Top.Set(6f, 0f);
		labelText.Width.Set(112f, 0f);
		row.Append(labelText);

		button.Left.Set(120f, 0f);
		button.Width.Set(-120f, 1f);
		row.Append(button);

		return row;
	}

	private UIElement CreateStepRow(string label, Action decreaseAction, Action increaseAction, string value)
	{
		var row = new UIElement();
		row.Width.Set(-6f, 1f);
		row.Height.Set(34f, 0f);

		var labelText = new UIText(label, 0.54f, false);
		labelText.Left.Set(2f, 0f);
		labelText.Top.Set(6f, 0f);
		labelText.Width.Set(92f, 0f);
		row.Append(labelText);

		UITextPanel<string> minusButton = CreateValueButton("-");
		minusButton.Left.Set(98f, 0f);
		minusButton.Width.Set(30f, 0f);
		minusButton.OnLeftClick += (_, _) =>
		{
			decreaseAction();
			Refresh();
		};
		row.Append(minusButton);

		UITextPanel<string> valueButton = CreateValueButton(value);
		valueButton.Left.Set(134f, 0f);
		valueButton.Width.Set(-172f, 1f);
		row.Append(valueButton);

		UITextPanel<string> plusButton = CreateValueButton("+");
		plusButton.Left.Set(-32f, 1f);
		plusButton.Width.Set(30f, 0f);
		plusButton.OnLeftClick += (_, _) =>
		{
			increaseAction();
			Refresh();
		};
		row.Append(plusButton);

		return row;
	}

	private UIElement CreateSingleToggleRow(string label, string buttonText, bool isOn, Action onClick)
	{
		return CreateValueRow(label, CreateToggleButton(buttonText, isOn, onClick));
	}

	private UIElement CreateDualToggleRow(string label, (string Text, bool On, Action OnClick) left, (string Text, bool On, Action OnClick) right)
	{
		var row = new UIElement();
		row.Width.Set(-6f, 1f);
		row.Height.Set(34f, 0f);

		var labelText = new UIText(label, 0.54f, false);
		labelText.Left.Set(2f, 0f);
		labelText.Top.Set(6f, 0f);
		labelText.Width.Set(98f, 0f);
		row.Append(labelText);

		UITextPanel<string> leftButton = CreateToggleButton(left.Text, left.On, left.OnClick);
		leftButton.Left.Set(104f, 0f);
		leftButton.Width.Set(-160f, 0.5f);
		row.Append(leftButton);

		UITextPanel<string> rightButton = CreateToggleButton(right.Text, right.On, right.OnClick);
		rightButton.Left.Set(6f, 0.5f);
		rightButton.Width.Set(-6f, 0.5f);
		row.Append(rightButton);

		return row;
	}

	private static UITextPanel<string> CreateValueButton(string text)
	{
		var button = new UITextPanel<string>(text, 0.5f, false)
		{
			BackgroundColor = new Color(43, 54, 74) * 0.94f,
			BorderColor = new Color(96, 121, 156),
		};
		button.Height.Set(28f, 0f);
		return button;
	}

	private UITextPanel<string> CreateToggleButton(string text, bool isOn, Action onClick)
	{
		var button = new UITextPanel<string>(text, 0.5f, false);
		button.Height.Set(28f, 0f);
		ApplyToggleStyle(button, isOn);
		button.OnLeftClick += (_, _) =>
		{
			onClick();
			Refresh();
		};
		return button;
	}

	private static void ApplyToggleStyle(UITextPanel<string> button, bool isOn)
	{
		button.BackgroundColor = isOn ? new Color(47, 88, 72) * 0.96f : new Color(56, 46, 52) * 0.94f;
		button.BorderColor = isOn ? new Color(126, 202, 160) : new Color(158, 119, 130);
	}

	private void FocusNameBox(bool focused)
	{
		if (nameBox == null)
			return;

		if (!focused)
		{
			nameBox.SetFocused(false);
			return;
		}

		ClearTextInputFocus();
		nameBox.SetFocused(true);

		Main.clrInput();
	}

	private void FocusTownChatBox(bool focused)
	{
		if (townChatBox == null)
			return;

		if (!focused)
		{
			townChatBox.SetFocused(false);
			return;
		}

		ClearTextInputFocus();
		townChatBox.SetFocused(true);

		Main.clrInput();
	}

	private void FocusDialogueLine(int lineIndex, bool focused)
	{
		if (dialogueLineRows.Length == 0)
			return;

		if (!focused || lineIndex < 0 || lineIndex >= dialogueLineRows.Length)
		{
			for (int index = 0; index < dialogueLineRows.Length; index++)
				dialogueLineRows[index].SetFocused(false);

			focusedDialogueLineIndex = -1;
			return;
		}

		ClearTextInputFocus();
		focusedDialogueLineIndex = lineIndex;
		for (int index = 0; index < dialogueLineRows.Length; index++)
			dialogueLineRows[index].SetFocused(index == lineIndex);

		Main.clrInput();
	}

	private bool ContainsFocusedDialogueLine(Vector2 mousePosition)
	{
		if (focusedDialogueLineIndex < 0 || focusedDialogueLineIndex >= dialogueLineRows.Length)
			return false;

		return dialogueLineRows[focusedDialogueLineIndex].ContainsPoint(mousePosition);
	}

	private void FocusProjectileSearch(bool focused)
	{
		if (projectileSearchBox == null)
			return;

		if (focused && !UsesProjectileSelector())
		{
			setFooterAction("Projectile selection only applies to Throw, Shoot, and Magic attack styles.", Color.Orange);
			projectileSearchBox.SetFocused(false);
			return;
		}

		if (!focused)
		{
			projectileSearchBox.SetFocused(false);
			return;
		}

		ClearTextInputFocus();
		projectileSearchBox.SetFocused(true);

		Main.clrInput();
	}

	private void FocusProjectileSelector()
	{
		if (!UsesProjectileSelector())
		{
			setFooterAction("Projectile selection only applies to Throw, Shoot, and Magic attack styles.", Color.Orange);
			return;
		}

		OpenSelector(SelectorMode.Projectile);
		setFooterAction("Projectile selector opened. Pick a projectile and you'll return to Stats.", Color.LightBlue);
	}

	private void HandleProjectileSelected(int projectileType)
	{
		if (!UsesProjectileSelector())
		{
			setFooterAction("Projectile selection is inactive for the current attack style.", Color.Orange);
			return;
		}

		buildState.SetProjectileType(projectileType);
		setFooterAction($"Projectile set to {buildState.GetProjectileLabel()}.", Color.LightBlue);
		Refresh();
	}

	private void RebuildProjectileList()
	{
		projectileList.Clear();

		if (!UsesProjectileSelector())
		{
			projectileList.Add(new UITextPanel<string>("No projectile is needed for the current attack style.", 0.56f, false)
			{
				Width = { Pixels = -4f, Percent = 1f },
				Height = { Pixels = 42f, Percent = 0f },
				BackgroundColor = new Color(37, 43, 57) * 0.94f,
				BorderColor = new Color(88, 104, 130),
			});
			projectileList.Recalculate();
			return;
		}

		projectileList.Add(new ProjectileListRow(new DripProjectileEntry(0, "Nothing", "Always available", string.Empty), HandleProjectileSelected));

		var entries = DripProjectileCatalog.Search(projectileSearchText);
		if (entries.Count == 0)
		{
			projectileList.Add(new UITextPanel<string>("No projectiles match the current search.", 0.56f, false)
			{
				Width = { Pixels = -4f, Percent = 1f },
				Height = { Pixels = 42f, Percent = 0f },
				BackgroundColor = new Color(37, 43, 57) * 0.94f,
				BorderColor = new Color(88, 104, 130),
			});
		}
		else
		{
			for (int index = 0; index < entries.Count; index++)
				projectileList.Add(new ProjectileListRow(entries[index], HandleProjectileSelected));
		}

		projectileList.Recalculate();
	}

	private void OpenSelector(SelectorMode mode, int enemyAttackIndex = -1)
	{
		currentSelectorMode = mode;
		activeEnemyAttackIndex = mode == SelectorMode.Projectile && IsEnemyProfile() ? enemyAttackIndex : -1;
		selectorSearchText = string.Empty;
		FocusSelectorSearch(true);
		Refresh();
	}

	private void CloseSelector()
	{
		if (currentSelectorMode == SelectorMode.None)
			return;

		currentSelectorMode = SelectorMode.None;
		activeEnemyAttackIndex = -1;
		selectorSearchText = string.Empty;
		FocusSelectorSearch(false);
		Refresh();
	}

	private void FocusSelectorSearch(bool focused)
	{
		if (selectorSearchBox == null)
			return;

		if (!focused || currentSelectorMode == SelectorMode.None)
		{
			selectorSearchBox.SetFocused(false);
			return;
		}

		ClearTextInputFocus();
		selectorSearchBox.SetFocused(true);

		Main.clrInput();
	}

	private void ClearTextInputFocus()
	{
		nameBox?.SetFocused(false);
		townChatBox?.SetFocused(false);
		projectileSearchBox?.SetFocused(false);
		selectorSearchBox?.SetFocused(false);
		for (int index = 0; index < dialogueLineRows.Length; index++)
			dialogueLineRows[index].SetFocused(false);
		focusedDialogueLineIndex = -1;
	}

	private void ApplyTextInputCapture()
	{
		PlayerInput.WritingText = true;
		Main.instance?.HandleIME();
		Main.LocalPlayer.mouseInterface = true;
		Main.CurrentInputTextTakerOverride = this;
	}

	private void UpdateSelectorView()
	{
		if (selectorPanel == null || selectorTitleText == null || selectorSummaryText == null)
			return;

		if (currentSelectorMode == SelectorMode.None)
		{
			FocusSelectorSearch(false);
			return;
		}

		if (currentSelectorMode == SelectorMode.Projectile && !UsesProjectileSelector())
		{
			currentSelectorMode = SelectorMode.None;
			activeEnemyAttackIndex = -1;
			FocusSelectorSearch(false);
			return;
		}

		selectorTitleText.SetText(GetSelectorTitle());
		selectorSummaryText.SetText(GetSelectorSummary());
		if (!selectorSearchBox.Focused)
			selectorSearchBox.SetText(selectorSearchText);

		RebuildSelectorList();
	}

	private void RebuildSelectorList()
	{
		if (selectorList == null)
			return;

		selectorList.Clear();
		switch (currentSelectorMode)
		{
		case SelectorMode.Projectile:
			selectorList.Add(new ProjectileListRow(new DripProjectileEntry(0, IsEnemyProfile() && activeEnemyAttackIndex >= 0 ? "Keep Vanilla" : "Nothing", "Always available", string.Empty), HandleSelectorProjectileChosen));
			List<DripProjectileEntry> projectiles = DripProjectileCatalog.Search(selectorSearchText);
			if (projectiles.Count == 0)
			{
				selectorList.Add(new UITextPanel<string>("No projectiles match the current search.", 0.56f, false)
				{
					Width = { Pixels = -4f, Percent = 1f },
					Height = { Pixels = 42f, Percent = 0f },
					BackgroundColor = new Color(37, 43, 57) * 0.94f,
					BorderColor = new Color(88, 104, 130),
				});
			}
			else
			{
				for (int index = 0; index < projectiles.Count; index++)
					selectorList.Add(new ProjectileListRow(projectiles[index], HandleSelectorProjectileChosen));
			}
			break;
		case SelectorMode.DropItem1:
		case SelectorMode.DropItem2:
		case SelectorMode.DropItem3:
		case SelectorMode.ShopItem1:
		case SelectorMode.ShopItem2:
		case SelectorMode.ShopItem3:
		case SelectorMode.ShopItem4:
		case SelectorMode.ShopItem5:
		case SelectorMode.ShopItem6:
		case SelectorMode.ShopItem7:
		case SelectorMode.ShopItem8:
			selectorList.Add(new SelectorItemRow(new DripItemEntry(0, "Nothing", "Always available", string.Empty), HandleSelectorItemChosen));
			List<DripItemEntry> items = DripItemCatalog.SearchAllEntries(selectorSearchText);
			if (items.Count == 0)
			{
				selectorList.Add(new UITextPanel<string>("No items match the current search.", 0.56f, false)
				{
					Width = { Pixels = -4f, Percent = 1f },
					Height = { Pixels = 42f, Percent = 0f },
					BackgroundColor = new Color(37, 43, 57) * 0.94f,
					BorderColor = new Color(88, 104, 130),
				});
			}
			else
			{
				for (int index = 0; index < items.Count; index++)
					selectorList.Add(new SelectorItemRow(items[index], HandleSelectorItemChosen));
			}
			break;
		case SelectorMode.HitSound:
		case SelectorMode.DeathSound:
		case SelectorMode.SpawnSound:
		case SelectorMode.AttackSound:
			selectorList.Add(new SelectorSoundRow(null, HandleSelectorSoundChosen));
			List<DripSoundEntry> sounds = DripSoundCatalog.Search(selectorSearchText);
			if (sounds.Count == 0)
			{
				selectorList.Add(new UITextPanel<string>("No sounds match the current search.", 0.56f, false)
				{
					Width = { Pixels = -4f, Percent = 1f },
					Height = { Pixels = 42f, Percent = 0f },
					BackgroundColor = new Color(37, 43, 57) * 0.94f,
					BorderColor = new Color(88, 104, 130),
				});
			}
			else
			{
				for (int index = 0; index < sounds.Count; index++)
					selectorList.Add(new SelectorSoundRow(sounds[index], HandleSelectorSoundChosen));
			}
			break;
		}

		selectorList.Recalculate();
	}

	private void HandleSelectorProjectileChosen(int projectileType)
	{
		if (!UsesProjectileSelector())
		{
			setFooterAction("Projectile selection is inactive for the current attack style.", Color.Orange);
			CloseSelector();
			return;
		}

		if (IsEnemyProfile() && activeEnemyAttackIndex >= 0)
		{
			DripNpcEnemyAttackOverride attack = buildState.GetEnemyAttack(activeEnemyAttackIndex);
			buildState.SetEnemyAttackProjectileType(activeEnemyAttackIndex, projectileType);
			setFooterAction($"{attack.Label} projectile set to {buildState.GetEnemyAttackProjectileLabel(activeEnemyAttackIndex)}.", Color.LightBlue);
		}
		else
		{
			buildState.SetProjectileType(projectileType);
			setFooterAction($"Projectile set to {buildState.GetProjectileLabel()}.", Color.LightBlue);
		}

		CloseSelector();
	}

	private void HandleSelectorItemChosen(int itemType)
	{
		if (TryGetDropSelectorIndex(currentSelectorMode, out int dropSlotIndex))
		{
			buildState.SetDropItemType(dropSlotIndex, itemType);
			setFooterAction($"Drop {dropSlotIndex + 1} set to {buildState.GetDropItemLabel(dropSlotIndex)}.", Color.LightBlue);
			CloseSelector();
			return;
		}

		if (!TryGetShopSelectorIndex(currentSelectorMode, out int shopSlotIndex))
			return;

		buildState.SetShopItemType(shopSlotIndex, itemType);
		setFooterAction($"Shop slot {shopSlotIndex + 1} set to {buildState.GetShopItemLabel(shopSlotIndex)}.", Color.LightBlue);
		CloseSelector();
	}

	private void HandleSelectorSoundChosen(string key)
	{
		DripAudioTrigger? trigger = currentSelectorMode switch
		{
			SelectorMode.HitSound => DripAudioTrigger.Hit,
			SelectorMode.DeathSound => DripAudioTrigger.Death,
			SelectorMode.SpawnSound => DripAudioTrigger.Spawn,
			SelectorMode.AttackSound => DripAudioTrigger.Attack,
			_ => null,
		};

		if (!trigger.HasValue)
			return;

		buildState.SetAudioKey(trigger.Value, key);
		setFooterAction($"{GetAudioTriggerLabel(trigger.Value)} set to {buildState.GetAudioLabel(trigger.Value)}.", Color.LightBlue);
		CloseSelector();
	}

	private string GetSelectorTitle()
	{
		return currentSelectorMode switch
		{
			SelectorMode.Projectile => IsEnemyProfile() && activeEnemyAttackIndex >= 0
				? $"Select {buildState.GetEnemyAttack(activeEnemyAttackIndex).Label} Projectile"
				: "Select Projectile",
			SelectorMode.DropItem1 => "Select Drop 1 Item",
			SelectorMode.DropItem2 => "Select Drop 2 Item",
			SelectorMode.DropItem3 => "Select Drop 3 Item",
			SelectorMode.ShopItem1 => "Select Shop Slot 1 Item",
			SelectorMode.ShopItem2 => "Select Shop Slot 2 Item",
			SelectorMode.ShopItem3 => "Select Shop Slot 3 Item",
			SelectorMode.ShopItem4 => "Select Shop Slot 4 Item",
			SelectorMode.ShopItem5 => "Select Shop Slot 5 Item",
			SelectorMode.ShopItem6 => "Select Shop Slot 6 Item",
			SelectorMode.ShopItem7 => "Select Shop Slot 7 Item",
			SelectorMode.ShopItem8 => "Select Shop Slot 8 Item",
			SelectorMode.HitSound => "Select Hit Sound",
			SelectorMode.DeathSound => "Select Death Sound",
			SelectorMode.SpawnSound => "Select Spawn Sound",
			SelectorMode.AttackSound => "Select Attack Sound",
			_ => "Selector",
		};
	}

	private string GetSelectorSummary()
	{
		return currentSelectorMode switch
		{
			SelectorMode.Projectile => IsEnemyProfile() && activeEnemyAttackIndex >= 0
				? $"Search loaded projectiles by name, mod, #ID, or id:123. Picking one overrides the inherited {buildState.GetEnemyAttack(activeEnemyAttackIndex).Label} projectile and returns you to Stats."
				: "Search loaded projectiles by name, mod, #ID, or id:123. Clicking a projectile returns you to the Stats page.",
			SelectorMode.DropItem1 or SelectorMode.DropItem2 or SelectorMode.DropItem3 => "Search all loaded items by name, mod, #ID, or id:123. Clicking an item returns you to the Drops page.",
			SelectorMode.ShopItem1 or SelectorMode.ShopItem2 or SelectorMode.ShopItem3 or SelectorMode.ShopItem4 or SelectorMode.ShopItem5 or SelectorMode.ShopItem6 or SelectorMode.ShopItem7 or SelectorMode.ShopItem8 => "Search all loaded items by name, mod, #ID, or id:123. Clicking an item returns you to the Shop page.",
			SelectorMode.HitSound or SelectorMode.DeathSound or SelectorMode.SpawnSound or SelectorMode.AttackSound => "Search supported Terraria sound entries by field name or label. Clicking a sound returns you to the Audio page.",
			_ => string.Empty,
		};
	}

	private static bool TryGetDropSelectorIndex(SelectorMode mode, out int slotIndex)
	{
		slotIndex = mode switch
		{
			SelectorMode.DropItem1 => 0,
			SelectorMode.DropItem2 => 1,
			SelectorMode.DropItem3 => 2,
			_ => -1,
		};

		return slotIndex >= 0;
	}

	private static bool TryGetShopSelectorIndex(SelectorMode mode, out int slotIndex)
	{
		slotIndex = mode switch
		{
			SelectorMode.ShopItem1 => 0,
			SelectorMode.ShopItem2 => 1,
			SelectorMode.ShopItem3 => 2,
			SelectorMode.ShopItem4 => 3,
			SelectorMode.ShopItem5 => 4,
			SelectorMode.ShopItem6 => 5,
			SelectorMode.ShopItem7 => 6,
			SelectorMode.ShopItem8 => 7,
			_ => -1,
		};

		return slotIndex >= 0;
	}

	private static bool IsEnemyOnlySelectorMode(SelectorMode mode)
	{
		return mode is SelectorMode.HitSound
			or SelectorMode.DeathSound
			or SelectorMode.SpawnSound
			or SelectorMode.AttackSound
			or SelectorMode.DropItem1
			or SelectorMode.DropItem2
			or SelectorMode.DropItem3;
	}

	private static bool IsTownItemSelectorMode(SelectorMode mode)
	{
		return mode is SelectorMode.ShopItem1
			or SelectorMode.ShopItem2
			or SelectorMode.ShopItem3
			or SelectorMode.ShopItem4
			or SelectorMode.ShopItem5
			or SelectorMode.ShopItem6
			or SelectorMode.ShopItem7
			or SelectorMode.ShopItem8;
	}

	private bool CanUseSelectorMode(SelectorMode mode, bool isEnemyProfile)
	{
		if (mode == SelectorMode.None)
			return true;

		if (mode == SelectorMode.Projectile)
			return isEnemyProfile ? activeEnemyAttackIndex >= 0 || currentPage == SetupPage.Attacks : UsesProjectileSelector();

		if (IsEnemyOnlySelectorMode(mode))
			return isEnemyProfile;

		if (IsTownItemSelectorMode(mode))
			return !isEnemyProfile;

		return true;
	}

	private void StepRuntimeSetting(DripRuntimeStat stat, int delta)
	{
		buildState.StepRuntimeStat(stat, delta);
		setFooterAction($"{GetRuntimeSettingLabel(stat)} updated to {buildState.GetRuntimeStatLabel(stat)}.", Color.LightBlue);
	}

	private void StepDropMoney(int delta)
	{
		buildState.StepDropMoney(delta);
		setFooterAction($"Money drop updated to {GetMoneyLabel()}.", Color.LightBlue);
	}

	private void StepDropSetting(DripDropSetting setting, int slotIndex, int delta)
	{
		buildState.StepDropSetting(setting, slotIndex, delta);
		setFooterAction($"Drop {slotIndex + 1} {GetDropSettingLabel(setting)} updated to {buildState.GetDropSettingLabel(setting, slotIndex)}.", Color.LightBlue);
	}

	private void ToggleRuntimeFlag(DripRuntimeFlag flag)
	{
		buildState.ToggleRuntimeFlag(flag);
		setFooterAction($"{GetRuntimeFlagLabel(flag)} updated.", Color.LightBlue);
	}

	private void StepAttackSetting(DripAttackSetting stat, int delta)
	{
		buildState.StepAttackSetting(stat, delta);
		setFooterAction($"{GetAttackSettingLabel(stat)} updated to {buildState.GetAttackSettingLabel(stat)}.", Color.LightBlue);
	}

	private void ToggleAttackFlag(DripAttackFlag flag)
	{
		buildState.ToggleAttackFlag(flag);
		setFooterAction($"{GetAttackFlagLabel(flag)} updated.", Color.LightBlue);
	}

	private void StepStat(DripBuildStat stat, int delta)
	{
		buildState.StepStat(stat, delta);
		setFooterAction($"{GetStatLabel(stat)} updated to {buildState.GetStatLabel(stat)}.", Color.LightBlue);
	}

	private void ToggleEnemyFlag(DripEnemySpawnFlag flag)
	{
		buildState.ToggleEnemyFlag(flag);
		setFooterAction($"Enemy spawn setting \"{GetEnemyFlagLabel(flag)}\" updated.", Color.LightBlue);
	}

	private void ToggleTownFlag(DripTownSpawnFlag flag)
	{
		if (session.NpcTemplate != DripNpcTemplateId.Guide)
		{
			setFooterAction("Guide town settings only apply when the current sheet is Guide.", Color.Orange);
			return;
		}

		buildState.ToggleTownFlag(flag);
		setFooterAction($"Town spawn setting \"{GetTownFlagLabel(flag)}\" updated.", Color.LightBlue);
	}

	private void UpdateTextInputs()
	{
		if (nameBox?.Focused == true)
		{
			ApplyTextInputCapture();
			string updatedName = Main.GetInputText(nameText, false);
			if (updatedName.Length > 48)
				updatedName = updatedName[..48];

			if (!string.Equals(updatedName, nameText, StringComparison.Ordinal))
			{
				nameText = updatedName;
				buildState.SetDisplayName(nameText);
				nameBox.SetText(nameText);
			}

			if (Main.inputTextEnter || Main.inputTextEscape)
				FocusNameBox(false);
		}
		else if (nameBox != null)
		{
			nameBox.SetText(buildState.DisplayName);
		}

		if (townChatBox?.Focused == true)
		{
			ApplyTextInputCapture();
			string updatedChat = Main.GetInputText(townChatText, false);
			if (updatedChat.Length > 96)
				updatedChat = updatedChat[..96];

			if (!string.Equals(updatedChat, townChatText, StringComparison.Ordinal))
			{
				townChatText = updatedChat;
				buildState.SetTownChatText(townChatText);
				townChatBox.SetText(townChatText);
			}

			if (Main.inputTextEnter || Main.inputTextEscape)
				FocusTownChatBox(false);
		}
		else if (townChatBox != null)
		{
			townChatBox.SetText(buildState.GetTownChatText());
		}

		if (focusedDialogueLineIndex >= 0 && focusedDialogueLineIndex < dialogueLineRows.Length && dialogueLineRows[focusedDialogueLineIndex].Focused)
		{
			ApplyTextInputCapture();
			string currentLine = buildState.GetDialogueLine(focusedDialogueLineIndex);
			string updatedLine = Main.GetInputText(currentLine, false);
			if (updatedLine.Length > 120)
				updatedLine = updatedLine[..120];

			if (!string.Equals(updatedLine, currentLine, StringComparison.Ordinal))
			{
				buildState.SetDialogueLine(focusedDialogueLineIndex, updatedLine);
				dialogueLineRows[focusedDialogueLineIndex].SetText(updatedLine);
				if (focusedDialogueLineIndex == 0 && townChatBox != null && !townChatBox.Focused)
					townChatBox.SetText(updatedLine);
			}

			if (Main.inputTextEnter || Main.inputTextEscape)
				FocusDialogueLine(-1, false);
		}
		else
		{
			for (int index = 0; index < dialogueLineRows.Length; index++)
				dialogueLineRows[index].SetText(buildState.GetDialogueLine(index));
		}

		if (projectileSearchBox?.Focused != true)
		{
			if (projectileSearchBox != null)
				projectileSearchBox.SetText(projectileSearchText);
		}
		else
		{
			ApplyTextInputCapture();
			string updatedQuery = Main.GetInputText(projectileSearchText, false);
			if (updatedQuery.Length > 64)
				updatedQuery = updatedQuery[..64];

			if (!string.Equals(updatedQuery, projectileSearchText, StringComparison.Ordinal))
			{
				projectileSearchText = updatedQuery;
				projectileSearchBox.SetText(projectileSearchText);
				RebuildProjectileList();
			}

			if (Main.inputTextEnter || Main.inputTextEscape)
				FocusProjectileSearch(false);
		}

		if (selectorSearchBox?.Focused != true)
		{
			if (selectorSearchBox != null)
				selectorSearchBox.SetText(selectorSearchText);

			return;
		}

		ApplyTextInputCapture();
		string updatedSelectorQuery = Main.GetInputText(selectorSearchText, false);
		if (updatedSelectorQuery.Length > 64)
			updatedSelectorQuery = updatedSelectorQuery[..64];

		if (!string.Equals(updatedSelectorQuery, selectorSearchText, StringComparison.Ordinal))
		{
			selectorSearchText = updatedSelectorQuery;
			selectorSearchBox.SetText(selectorSearchText);
			RebuildSelectorList();
		}

		if (Main.inputTextEnter || Main.inputTextEscape)
			FocusSelectorSearch(false);
	}

	private bool IsEnemyProfile()
	{
		return DripNpcIdentity.GetRole(session.NpcTemplate) == DripSavedNpcRole.Enemy;
	}

	private bool UsesProjectileSelector()
	{
		if (IsEnemyProfile())
		{
			if (activeEnemyAttackIndex < 0)
				return false;

			return buildState.GetEnemyAttack(activeEnemyAttackIndex).UsesProjectile;
		}

		return buildState.AttackStyle is DripNpcAttackStyle.Throw or DripNpcAttackStyle.Shoot or DripNpcAttackStyle.Magic;
	}

	private DripProjectileEntry GetSelectedProjectileEntry()
	{
		int projectileType = IsEnemyProfile() && activeEnemyAttackIndex >= 0
			? buildState.GetEnemyAttack(activeEnemyAttackIndex).ProjectileType
			: buildState.ProjectileType;

		if (projectileType <= 0)
			return new DripProjectileEntry(0, IsEnemyProfile() && activeEnemyAttackIndex >= 0 ? "Keep Vanilla" : "Nothing", "Always available", string.Empty);

		return DripProjectileCatalog.GetEntry(projectileType)
			?? new DripProjectileEntry(projectileType, $"Projectile #{projectileType}", "Unknown source", string.Empty);
	}

	private string GetRuntimeTypeSummary()
	{
		return IsEnemyProfile()
			? $"This package is meant to live in one of the {DripPackagedNpcSlotService.MaxEnemySlots} hostile NPC slots already built into the mod. Pick the slot in the gallery first, then edit and save here."
			: $"This package is meant to live in one of the {DripPackagedNpcSlotService.MaxTownSlots} town NPC slots already built into the mod. Pick the slot in the gallery first, then edit and save here.";
	}

	private string GetRealNpcStatusLabel()
	{
		string profileId = buildState.CurrentProfileId;
		if (string.IsNullOrWhiteSpace(profileId))
			return "No (package not saved yet)";

		DripSavedNpcProfile? profile = DripSavedNpcRuntimeSystem.GetProfileById(profileId);
		if (profile == null)
			return "No (save package first)";

		return DripNpcRegistrationService.IsRealNpcRegistered(profile)
			? "Yes"
			: profile.PackagedSlotIndex > 0
				? "No (slot exists but is not registered)"
				: "No (not bound to a packaged slot)";
	}

	private string BuildEnemySpawnSummary()
	{
		if (!buildState.EnemySpawn.Enabled)
			return "Enemy spawn package is disabled.";

		string progression = buildState.EnemySpawn.RequireHardmode ? "Hardmode only" : "Any progression";
		return $"{progression} | {BuildTimeSummary(buildState.EnemySpawn.AllowDay, buildState.EnemySpawn.AllowNight)} | {BuildDepthSummary(buildState.EnemySpawn.Surface, buildState.EnemySpawn.Sky, buildState.EnemySpawn.Underground, buildState.EnemySpawn.Underworld)} | {BuildBiomeSummary()} | Weight {buildState.EnemySpawn.SpawnWeight:0.00}";
	}

	private string BuildTownSpawnSummary()
	{
		if (!buildState.TownSpawn.Enabled)
			return "Town NPC package is disabled.";

		string active = buildState.TownSpawn.ActiveTownProfile ? "Active town profile" : "Not active yet";
		string gates = BuildTownRequirementSummary();
		return $"{active} | {gates}";
	}

	private static string BuildTimeSummary(bool day, bool night)
	{
		return (day, night) switch
		{
			(true, true) => "Any time",
			(true, false) => "Day only",
			(false, true) => "Night only",
			_ => "No time enabled",
		};
	}

	private static string BuildDepthSummary(bool surface, bool sky, bool underground, bool underworld)
	{
		string[] names =
		[
			surface ? "Surface" : string.Empty,
			sky ? "Sky" : string.Empty,
			underground ? "Underground" : string.Empty,
			underworld ? "Underworld" : string.Empty,
		];

		string joined = string.Join(", ", Array.FindAll(names, name => !string.IsNullOrWhiteSpace(name)));
		return string.IsNullOrWhiteSpace(joined) ? "No depth enabled" : joined;
	}

	private string BuildBiomeSummary()
	{
		string[] names =
		[
			buildState.EnemySpawn.Forest ? "Forest" : string.Empty,
			buildState.EnemySpawn.Desert ? "Desert" : string.Empty,
			buildState.EnemySpawn.Snow ? "Snow" : string.Empty,
			buildState.EnemySpawn.Jungle ? "Jungle" : string.Empty,
			buildState.EnemySpawn.Hallow ? "Hallow" : string.Empty,
			buildState.EnemySpawn.Corruption ? "Corruption" : string.Empty,
			buildState.EnemySpawn.Crimson ? "Crimson" : string.Empty,
			buildState.EnemySpawn.Dungeon ? "Dungeon" : string.Empty,
			buildState.EnemySpawn.Mushroom ? "Mushroom" : string.Empty,
			buildState.EnemySpawn.Meteor ? "Meteor" : string.Empty,
			buildState.EnemySpawn.Granite ? "Granite" : string.Empty,
			buildState.EnemySpawn.Marble ? "Marble" : string.Empty,
			buildState.EnemySpawn.Hive ? "Hive" : string.Empty,
			buildState.EnemySpawn.Graveyard ? "Graveyard" : string.Empty,
		];

		string joined = string.Join(", ", Array.FindAll(names, name => !string.IsNullOrWhiteSpace(name)));
		return string.IsNullOrWhiteSpace(joined) ? "No biomes enabled" : joined;
	}

	private string BuildTownRequirementSummary()
	{
		string[] names =
		[
			buildState.TownSpawn.RequireBoss1Defeated ? "Boss 1" : string.Empty,
			buildState.TownSpawn.RequireBoss3Defeated ? "Skeletron" : string.Empty,
			buildState.TownSpawn.RequireHardmode ? "Hardmode" : string.Empty,
			buildState.TownSpawn.RequireForestHousing ? "surface housing" : string.Empty,
		];

		string joined = string.Join(", ", Array.FindAll(names, name => !string.IsNullOrWhiteSpace(name)));
		return string.IsNullOrWhiteSpace(joined) ? "No extra requirements" : $"Requires {joined}";
	}

	private static string GetAttackStyleLabel(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.None => "None",
			DripNpcAttackStyle.Throw => "Throw",
			DripNpcAttackStyle.Shoot => "Shoot",
			DripNpcAttackStyle.Magic => "Magic",
			DripNpcAttackStyle.Swing => "Swing",
			_ => style.ToString(),
		};
	}

	private static string GetStatLabel(DripBuildStat stat)
	{
		return stat switch
		{
			DripBuildStat.MaxLife => "Max Life",
			DripBuildStat.KnockBackResist => "Knockback",
			DripBuildStat.SpawnWeight => "Spawn Weight",
			_ => stat.ToString(),
		};
	}

	private static string GetRuntimeSettingLabel(DripRuntimeStat stat)
	{
		return stat switch
		{
			DripRuntimeStat.Width => "Hitbox Width",
			DripRuntimeStat.Height => "Hitbox Height",
			DripRuntimeStat.NpcSlots => "NPC Slots",
			DripRuntimeStat.SpriteScale => "Sprite Size",
			_ => stat.ToString(),
		};
	}

	private static string GetRuntimeFlagLabel(DripRuntimeFlag flag)
	{
		return flag switch
		{
			DripRuntimeFlag.NoGravity => "No Gravity",
			DripRuntimeFlag.NoTileCollide => "No Tile Collide",
			DripRuntimeFlag.LavaImmune => "Lava Immune",
			_ => flag.ToString(),
		};
	}

	private static string GetAttackSettingLabel(DripAttackSetting stat)
	{
		return stat switch
		{
			DripAttackSetting.ProjectileSpeed => "Projectile Speed",
			DripAttackSetting.EnemyAttackCooldown => "Enemy Cooldown",
			DripAttackSetting.EnemyAttackVisualTime => "Enemy Visual Time",
			DripAttackSetting.TownAttackTime => "Town Attack Time",
			DripAttackSetting.TownAttackAverageChance => "Town Attack Chance",
			DripAttackSetting.TownDangerDetectRange => "Town Danger Range",
			DripAttackSetting.TownAttackCooldown => "Town Cooldown",
			DripAttackSetting.TownRandomExtraCooldown => "Town Extra Cooldown",
			DripAttackSetting.TownProjectileDelay => "Town Projectile Delay",
			DripAttackSetting.TownGravityCorrection => "Town Gravity",
			DripAttackSetting.TownRandomOffset => "Town Aim Offset",
			DripAttackSetting.TownAuraLightMultiplier => "Town Aura Light",
			DripAttackSetting.TownSwingItemWidth => "Town Swing Width",
			DripAttackSetting.TownSwingItemHeight => "Town Swing Height",
			DripAttackSetting.TownHatOffsetY => "Town Hat Offset",
			_ => stat.ToString(),
		};
	}

	private static string GetAttackFlagLabel(DripAttackFlag flag)
	{
		return flag switch
		{
			DripAttackFlag.TownInBetweenShots => "Town In-Between Shots",
			_ => flag.ToString(),
		};
	}

	private string GetMoneyLabel()
	{
		int copper = buildState.LootSettings.Money;
		if (copper <= 0)
			return "0c";

		int platinum = copper / 1000000;
		copper %= 1000000;
		int gold = copper / 10000;
		copper %= 10000;
		int silver = copper / 100;
		copper %= 100;

		var parts = new System.Collections.Generic.List<string>(4);
		if (platinum > 0)
			parts.Add($"{platinum}p");
		if (gold > 0)
			parts.Add($"{gold}g");
		if (silver > 0)
			parts.Add($"{silver}s");
		if (copper > 0 || parts.Count == 0)
			parts.Add($"{copper}c");

		return string.Join(" ", parts);
	}

	private static string GetDropSettingLabel(DripDropSetting setting)
	{
		return setting switch
		{
			DripDropSetting.MinStack => "min stack",
			DripDropSetting.MaxStack => "max stack",
			DripDropSetting.ChanceDenominator => "chance",
			_ => "drop",
		};
	}

	private static string GetAudioTriggerLabel(DripAudioTrigger trigger)
	{
		return trigger switch
		{
			DripAudioTrigger.Hit => "Hit sound",
			DripAudioTrigger.Death => "Death sound",
			DripAudioTrigger.Spawn => "Spawn sound",
			DripAudioTrigger.Attack => "Attack sound",
			_ => "Audio",
		};
	}

	private static string GetEnemyFlagLabel(DripEnemySpawnFlag flag)
	{
		return flag switch
		{
			DripEnemySpawnFlag.RequireHardmode => "Hardmode Only",
			DripEnemySpawnFlag.AllowDay => "Day",
			DripEnemySpawnFlag.AllowNight => "Night",
			DripEnemySpawnFlag.Surface => "Surface",
			DripEnemySpawnFlag.Sky => "Sky",
			DripEnemySpawnFlag.Underground => "Underground",
			DripEnemySpawnFlag.Underworld => "Underworld",
			DripEnemySpawnFlag.Forest => "Forest",
			DripEnemySpawnFlag.Desert => "Desert",
			DripEnemySpawnFlag.Snow => "Snow",
			DripEnemySpawnFlag.Jungle => "Jungle",
			DripEnemySpawnFlag.Hallow => "Hallow",
			DripEnemySpawnFlag.Corruption => "Corrupt",
			DripEnemySpawnFlag.Crimson => "Crimson",
			DripEnemySpawnFlag.Dungeon => "Dungeon",
			DripEnemySpawnFlag.Mushroom => "Mushroom",
			DripEnemySpawnFlag.Meteor => "Meteor",
			DripEnemySpawnFlag.Granite => "Granite",
			DripEnemySpawnFlag.Marble => "Marble",
			DripEnemySpawnFlag.Hive => "Hive",
			DripEnemySpawnFlag.Graveyard => "Graveyard",
			_ => "Enabled",
		};
	}

	private static string GetTownFlagLabel(DripTownSpawnFlag flag)
	{
		return flag switch
		{
			DripTownSpawnFlag.ActiveTownProfile => "Active",
			DripTownSpawnFlag.RequireBoss1 => "Boss 1",
			DripTownSpawnFlag.RequireBoss3 => "Skeletron",
			DripTownSpawnFlag.RequireHardmode => "Hardmode",
			DripTownSpawnFlag.RequireForestHousing => "Surface House",
			_ => "Enabled",
		};
	}

	private static int WrapIndex(int value, int count)
	{
		if (count <= 0)
			return 0;

		int wrapped = value % count;
		return wrapped < 0 ? wrapped + count : wrapped;
	}

	private static void DrawProjectileIcon(SpriteBatch spriteBatch, Rectangle bounds, int projectileType, Color color)
	{
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		if (projectileType > ProjectileID.None && Main.netMode != NetmodeID.Server && projectileType < TextureAssets.Projectile.Length)
		{
			Texture2D texture = TextureAssets.Projectile[projectileType].Value;
			Rectangle frame = texture.Frame();
			float scale = MathF.Min(bounds.Width / (float)frame.Width, bounds.Height / (float)frame.Height);
			Vector2 origin = frame.Size() * 0.5f;
			Vector2 position = new(bounds.Center.X, bounds.Center.Y);
			spriteBatch.Draw(texture, position, frame, color, 0f, origin, scale, SpriteEffects.None, 0f);
			return;
		}

		spriteBatch.Draw(pixel, bounds, new Color(22, 28, 39));
		spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Center.Y, bounds.Width, 1), new Color(180, 112, 112));
	}

	private sealed class EnemyAttackRowSet
	{
		public SectionHeaderRow Header = null!;
		public InfoRow Source = null!;
		public ValueButtonRow? Projectile;
		public StepButtonRow Damage = null!;
		public StepButtonRow? ProjectileSpeed;
		public StepButtonRow Cooldown = null!;
		public StepButtonRow Visual = null!;
		public StepButtonRow? ProjectileScale;
	}

	private sealed class SectionHeaderRow : UIPanel
	{
		private readonly UIText subtitleText;

		public SectionHeaderRow(string title, string subtitle)
		{
			BackgroundColor = new Color(31, 40, 56) * 0.94f;
			BorderColor = new Color(90, 113, 147);
			Width.Set(-6f, 1f);
			Height.Set(54f, 0f);

			var titleText = new UIText(title, 0.58f, false);
			titleText.Left.Set(10f, 0f);
			titleText.Top.Set(4f, 0f);
			Append(titleText);

			subtitleText = new UIText(subtitle, 0.42f, false)
			{
				IsWrapped = true,
			};
			subtitleText.Left.Set(10f, 0f);
			subtitleText.Top.Set(24f, 0f);
			subtitleText.Width.Set(-20f, 1f);
			Append(subtitleText);
		}

		public void SetSubtitle(string subtitle)
		{
			subtitleText.SetText(subtitle);
		}
	}

	private sealed class InfoRow : UIPanel
	{
		private readonly UIText valueText;

		public InfoRow(string label, string value, float height = 54f)
		{
			BackgroundColor = new Color(29, 37, 51) * 0.94f;
			BorderColor = new Color(86, 107, 138);
			Width.Set(-6f, 1f);
			Height.Set(height, 0f);

			var labelText = new UIText(label, 0.5f, false);
			labelText.Left.Set(10f, 0f);
			labelText.Top.Set(5f, 0f);
			Append(labelText);

			valueText = new UIText(value, 0.46f, false)
			{
				IsWrapped = true,
			};
			valueText.Left.Set(10f, 0f);
			valueText.Top.Set(22f, 0f);
			valueText.Width.Set(-20f, 1f);
			Append(valueText);
		}

		public void SetValue(string value)
		{
			valueText.SetText(value);
		}
	}

	private sealed class ValueButtonRow : UIElement
	{
		private readonly UITextPanel<string> button;

		public ValueButtonRow(string label, Action onClick, Action? onRightClick = null)
		{
			Width.Set(-6f, 1f);
			Height.Set(34f, 0f);

			var labelText = new UIText(label, 0.54f, false);
			labelText.Left.Set(2f, 0f);
			labelText.Top.Set(6f, 0f);
			labelText.Width.Set(112f, 0f);
			Append(labelText);

			button = CreateValueButton(string.Empty);
			button.Left.Set(120f, 0f);
			button.Width.Set(-120f, 1f);
			button.OnLeftClick += (_, _) => onClick();
			if (onRightClick != null)
				button.OnRightClick += (_, _) => onRightClick();
			Append(button);
		}

		public void SetValue(string value)
		{
			button.SetText(value);
		}

		public void SetMuted(bool muted)
		{
			button.BackgroundColor = muted ? new Color(37, 42, 53) * 0.94f : new Color(43, 54, 74) * 0.94f;
			button.BorderColor = muted ? new Color(82, 96, 120) : new Color(96, 121, 156);
			button.TextColor = muted ? new Color(194, 199, 210) : Color.White;
		}
	}

	private sealed class StepButtonRow : UIElement
	{
		private readonly UITextPanel<string> minusButton;
		private readonly UITextPanel<string> plusButton;
		private readonly UITextPanel<string> valueButton;

		public StepButtonRow(string label, Action onDecrease, Action onIncrease)
		{
			Width.Set(-6f, 1f);
			Height.Set(34f, 0f);

			var labelText = new UIText(label, 0.54f, false);
			labelText.Left.Set(2f, 0f);
			labelText.Top.Set(6f, 0f);
			labelText.Width.Set(92f, 0f);
			Append(labelText);

			minusButton = CreateValueButton("-");
			minusButton.Left.Set(98f, 0f);
			minusButton.Width.Set(30f, 0f);
			minusButton.OnLeftClick += (_, _) => onDecrease();
			Append(minusButton);

			valueButton = CreateValueButton(string.Empty);
			valueButton.Left.Set(134f, 0f);
			valueButton.Width.Set(-172f, 1f);
			Append(valueButton);

			plusButton = CreateValueButton("+");
			plusButton.Left.Set(-32f, 1f);
			plusButton.Width.Set(30f, 0f);
			plusButton.OnLeftClick += (_, _) => onIncrease();
			Append(plusButton);
		}

		public void SetValue(string value)
		{
			valueButton.SetText(value);
		}

		public void SetMuted(bool muted)
		{
			Color background = muted ? new Color(37, 42, 53) * 0.94f : new Color(43, 54, 74) * 0.94f;
			Color border = muted ? new Color(82, 96, 120) : new Color(96, 121, 156);
			Color textColor = muted ? new Color(194, 199, 210) : Color.White;

			foreach (UITextPanel<string> button in new[] { minusButton, valueButton, plusButton })
			{
				button.BackgroundColor = background;
				button.BorderColor = border;
				button.TextColor = textColor;
			}
		}
	}

	private sealed class TextInputRow : UIElement
	{
		private readonly DripTextBox textBox;
		public Action? OnFocusRequested;

		public TextInputRow(string label, string placeholderText)
		{
			Width.Set(-6f, 1f);
			Height.Set(42f, 0f);

			var labelText = new UIText(label, 0.54f, false);
			labelText.Left.Set(2f, 0f);
			labelText.Top.Set(10f, 0f);
			labelText.Width.Set(92f, 0f);
			Append(labelText);

			textBox = new DripTextBox(placeholderText, "Click to edit this town NPC dialog line.");
			textBox.Left.Set(98f, 0f);
			textBox.Top.Set(4f, 0f);
			textBox.Width.Set(-100f, 1f);
			textBox.Height.Set(32f, 0f);
			textBox.OnLeftClick += (_, _) => OnFocusRequested?.Invoke();
			Append(textBox);
		}

		public bool Focused => textBox.Focused;

		public void SetFocused(bool focused)
		{
			textBox.SetFocused(focused);
		}

		public void SetText(string text)
		{
			textBox.SetText(text);
		}

		public void SetPlaceholder(string text)
		{
			textBox.SetPlaceholderText(text);
		}
	}

	private sealed class ToggleButtonRow : UIElement
	{
		private readonly UITextPanel<string> button;

		public ToggleButtonRow(string label, string buttonText, Action onClick)
		{
			Width.Set(-6f, 1f);
			Height.Set(34f, 0f);

			var labelText = new UIText(label, 0.54f, false);
			labelText.Left.Set(2f, 0f);
			labelText.Top.Set(6f, 0f);
			labelText.Width.Set(112f, 0f);
			Append(labelText);

			button = CreateValueButton(buttonText);
			button.Left.Set(120f, 0f);
			button.Width.Set(-120f, 1f);
			button.OnLeftClick += (_, _) => onClick();
			Append(button);
		}

		public void SetState(string buttonText, bool isOn)
		{
			button.SetText(buttonText);
			ApplyToggleStyle(button, isOn);
		}
	}

	private sealed class DualToggleButtonRow : UIElement
	{
		private readonly UITextPanel<string> leftButton;
		private readonly UITextPanel<string> rightButton;

		public DualToggleButtonRow(string label, Action onLeftClick, Action onRightClick)
		{
			Width.Set(-6f, 1f);
			Height.Set(34f, 0f);

			var labelText = new UIText(label, 0.54f, false);
			labelText.Left.Set(2f, 0f);
			labelText.Top.Set(6f, 0f);
			labelText.Width.Set(98f, 0f);
			Append(labelText);

			leftButton = CreateValueButton(string.Empty);
			leftButton.Left.Set(104f, 0f);
			leftButton.Width.Set(-160f, 0.5f);
			leftButton.OnLeftClick += (_, _) => onLeftClick();
			Append(leftButton);

			rightButton = CreateValueButton(string.Empty);
			rightButton.Left.Set(6f, 0.5f);
			rightButton.Width.Set(-6f, 0.5f);
			rightButton.OnLeftClick += (_, _) => onRightClick();
			Append(rightButton);
		}

		public void SetState((string Text, bool On) left, (string Text, bool On) right)
		{
			leftButton.SetText(left.Text);
			ApplyToggleStyle(leftButton, left.On);
			rightButton.SetText(right.Text);
			ApplyToggleStyle(rightButton, right.On);
		}
	}

	private sealed class ProjectilePreviewCard : UIElement
	{
		private DripProjectileEntry entry;
		private bool enabled;

		public void SetEntry(DripProjectileEntry entry, bool enabled)
		{
			this.entry = entry;
			this.enabled = enabled;
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);

			CalculatedStyle dimensions = GetDimensions();
			Rectangle bounds = dimensions.ToRectangle();
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Color background = enabled ? new Color(39, 49, 67) : new Color(32, 36, 44);
			Color border = enabled ? new Color(118, 154, 201) : new Color(84, 97, 118);
			Color textColor = enabled ? Color.White : new Color(190, 195, 205);

			spriteBatch.Draw(pixel, bounds, background * 0.96f);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 1, bounds.Height), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.Right - 1, bounds.Y, 1, bounds.Height), border);

			Utils.DrawBorderString(spriteBatch, "Selected Projectile", new Vector2(bounds.X + 62f, bounds.Y + 7f), textColor, 0.62f);
			Utils.DrawBorderString(spriteBatch, entry.Name, new Vector2(bounds.X + 62f, bounds.Y + 26f), textColor, 0.82f);
			string detail = entry.Type > 0 ? $"#{entry.Type}  {entry.SourceMod}" : entry.SourceMod;
			Utils.DrawBorderString(spriteBatch, detail, new Vector2(bounds.X + 62f, bounds.Y + 46f), new Color(198, 211, 235), 0.6f);

			Rectangle iconBounds = new(bounds.X + 12, bounds.Y + 12, 40, 40);
			DrawProjectileIcon(spriteBatch, iconBounds, entry.Type, enabled ? Color.White : Color.Gray);
		}
	}

	private sealed class ProjectileListRow : UIElement
	{
		private readonly Action<int> onSelect;
		private readonly DripProjectileEntry entry;

		public ProjectileListRow(DripProjectileEntry entry, Action<int> onSelect)
		{
			this.entry = entry;
			this.onSelect = onSelect;
			Width.Set(-4f, 1f);
			Height.Set(52f, 0f);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);

			CalculatedStyle dimensions = GetDimensions();
			Rectangle bounds = dimensions.ToRectangle();
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Color background = IsMouseHovering ? new Color(63, 82, 111) : new Color(39, 49, 67);
			Color border = IsMouseHovering ? new Color(156, 190, 240) : new Color(91, 114, 145);

			spriteBatch.Draw(pixel, bounds, background * 0.96f);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 1, bounds.Height), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.Right - 1, bounds.Y, 1, bounds.Height), border);

			Rectangle iconBounds = new(bounds.X + 10, bounds.Center.Y - 16, 32, 32);
			DrawProjectileIcon(spriteBatch, iconBounds, entry.Type, Color.White);

			Utils.DrawBorderString(spriteBatch, entry.Name, new Vector2(bounds.X + 50f, bounds.Y + 7f), Color.White, 0.78f);
			string detailText = entry.Type > 0 ? $"#{entry.Type}  {entry.SourceMod}" : entry.SourceMod;
			Utils.DrawBorderString(spriteBatch, detailText, new Vector2(bounds.X + 50f, bounds.Y + 28f), new Color(198, 211, 235), 0.62f);

			if (IsMouseHovering)
				Main.instance.MouseText(entry.Type > 0 ? $"{entry.Name} ({entry.SourceMod}) [ID: {entry.Type}]" : "Clear the selected projectile.");
		}

		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);
			onSelect(entry.Type);
		}
	}

	private sealed class SelectorItemRow : UIElement
	{
		private readonly DripItemEntry entry;
		private readonly Action<int> onSelect;

		public SelectorItemRow(DripItemEntry entry, Action<int> onSelect)
		{
			this.entry = entry;
			this.onSelect = onSelect;
			Width.Set(-4f, 1f);
			Height.Set(52f, 0f);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);

			CalculatedStyle dimensions = GetDimensions();
			Rectangle bounds = dimensions.ToRectangle();
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Color background = IsMouseHovering ? new Color(63, 82, 111) : new Color(39, 49, 67);
			Color border = IsMouseHovering ? new Color(156, 190, 240) : new Color(91, 114, 145);

			spriteBatch.Draw(pixel, bounds, background * 0.96f);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 1, bounds.Height), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.Right - 1, bounds.Y, 1, bounds.Height), border);

			Vector2 iconPosition = new(bounds.X + 8f, bounds.Center.Y - 16f);
			if (entry.Type > 0)
			{
				Main.instance.LoadItem(entry.Type);
				Item item = CreateDisplayItem(entry.Type);
				ItemSlot.DrawItemIcon(item, ItemSlot.Context.InventoryItem, spriteBatch, iconPosition, 1f, 32f, Color.White);
			}
			else
			{
				Rectangle emptyIconBounds = new(bounds.X + 8, bounds.Center.Y - 12, 24, 24);
				spriteBatch.Draw(pixel, emptyIconBounds, new Color(22, 28, 39));
				spriteBatch.Draw(pixel, new Rectangle(emptyIconBounds.X, emptyIconBounds.Center.Y, emptyIconBounds.Width, 1), new Color(180, 112, 112));
			}

			Utils.DrawBorderString(spriteBatch, entry.Name, new Vector2(bounds.X + 48f, bounds.Y + 7f), Color.White, 0.78f);
			string detailText = entry.Type > 0 ? $"#{entry.Type}  {entry.SourceMod}" : entry.SourceMod;
			Utils.DrawBorderString(spriteBatch, detailText, new Vector2(bounds.X + 48f, bounds.Y + 28f), new Color(198, 211, 235), 0.62f);
		}

		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);
			onSelect(entry.Type);
		}

		private static Item CreateDisplayItem(int itemType)
		{
			if (itemType <= 0)
				return new Item();

			if (ContentSamples.ItemsByType.TryGetValue(itemType, out Item? sample) && sample != null && !sample.IsAir)
				return sample;

			var item = new Item();
			item.SetDefaults(itemType);
			return item;
		}
	}

	private sealed class SelectorSoundRow : UIElement
	{
		private readonly DripSoundEntry? entry;
		private readonly Action<string> onSelect;

		public SelectorSoundRow(DripSoundEntry? entry, Action<string> onSelect)
		{
			this.entry = entry;
			this.onSelect = onSelect;
			Width.Set(-4f, 1f);
			Height.Set(52f, 0f);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);

			CalculatedStyle dimensions = GetDimensions();
			Rectangle bounds = dimensions.ToRectangle();
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Color background = IsMouseHovering ? new Color(63, 82, 111) : new Color(39, 49, 67);
			Color border = IsMouseHovering ? new Color(156, 190, 240) : new Color(91, 114, 145);

			spriteBatch.Draw(pixel, bounds, background * 0.96f);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 1, bounds.Height), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.Right - 1, bounds.Y, 1, bounds.Height), border);

			string name = entry?.Label ?? "None";
			string detail = entry?.Key ?? "Clear this trigger";
			Utils.DrawBorderString(spriteBatch, name, new Vector2(bounds.X + 12f, bounds.Y + 7f), Color.White, 0.78f);
			Utils.DrawBorderString(spriteBatch, detail, new Vector2(bounds.X + 12f, bounds.Y + 28f), new Color(198, 211, 235), 0.62f);
		}

		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);
			onSelect(entry?.Key ?? string.Empty);
		}
	}
}
