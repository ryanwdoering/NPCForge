using System;
using System.IO;
using Microsoft.Xna.Framework;
using NPCForge.Core;
using NPCForge.Exporting;
using NPCForge.Rendering;
using NPCForge.Systems;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class DripMenuState : UIState
{
	private enum DripMenuPage
	{
		Editor,
		Setup,
		Gallery,
	}

	private readonly Action closeAction;
	private readonly SpriteExportService exportService;
	private readonly PlayerPreviewRenderer previewRenderer;
	private readonly DripEditorSession session;
	private readonly DripNpcBuildState buildState;
	private UIPanel backdrop = null!;
	private UIElement editorPage = null!;
	private NpcSetupPanel setupPanel = null!;
	private NpcGalleryPanel galleryPanel = null!;
	private UIText footerText = null!;
	private CharacterPreviewPanel previewPanel = null!;
	private EquipmentPanel equipmentPanel = null!;
	private ItemBrowserPanel itemBrowserPanel = null!;
	private UIElement currentPageElement = null!;
	private DripMenuPage currentPage;

	public DripMenuState(DripEditorSession session, PlayerPreviewRenderer previewRenderer, Action closeAction)
	{
		this.session = session;
		this.previewRenderer = previewRenderer;
		this.closeAction = closeAction;
		exportService = new SpriteExportService(previewRenderer);
		buildState = new DripNpcBuildState();
		buildState.ResetForNewProfile(session);
	}

	public override void OnInitialize()
	{
		backdrop = new UIPanel
		{
			BackgroundColor = new Color(12, 16, 24) * 0.96f,
			BorderColor = new Color(78, 104, 138),
		};

		backdrop.Width.Set(-40f, 1f);
		backdrop.Height.Set(-40f, 1f);
		backdrop.Left.Set(20f, 0f);
		backdrop.Top.Set(20f, 0f);
		Append(backdrop);

		var title = new UIText("NPC Forge", 1f, true);
		title.Left.Set(20f, 0f);
		title.Top.Set(16f, 0f);
		backdrop.Append(title);

		var subtitle = new UIText("Build the outfit, export the sheet, save NPC packages, and wire them into runtime AI/spawn behavior.", 0.66f)
		{
			IsWrapped = true,
		};
		subtitle.Left.Set(22f, 0f);
		subtitle.Top.Set(48f, 0f);
		subtitle.Width.Set(-150f, 1f);
		backdrop.Append(subtitle);

		var closeButton = new UITextPanel<string>("Close", 0.68f, false)
		{
			BackgroundColor = new Color(94, 56, 56) * 0.94f,
			BorderColor = new Color(173, 107, 107),
		};
		closeButton.Width.Set(92f, 0f);
		closeButton.Height.Set(34f, 0f);
		closeButton.Left.Set(-112f, 1f);
		closeButton.Top.Set(18f, 0f);
		closeButton.OnLeftClick += (_, _) => closeAction();
		backdrop.Append(closeButton);

		editorPage = new UIElement();
		editorPage.Left.Set(0f, 0f);
		editorPage.Top.Set(84f, 0f);
		editorPage.Width.Set(0f, 1f);
		editorPage.Height.Set(-134f, 1f);

		previewPanel = new CharacterPreviewPanel(session, previewRenderer, () => buildState.AttackStyle, HandleExportRequested);
		previewPanel.SetOpenGalleryAction(HandleReturnToGalleryRequested);
		previewPanel.SetOpenSetupAction(HandleOpenSetupRequested);
		previewPanel.Left.Set(20f, 0f);
		previewPanel.Top.Set(0f, 0f);
		previewPanel.Width.Set(-42f, 0.36f);
		previewPanel.Height.Set(0f, 1f);
		editorPage.Append(previewPanel);

		equipmentPanel = new EquipmentPanel(session, OpenBrowserForSlot, StepTemplateForCurrentSlot, HandleSessionChanged);
		equipmentPanel.Left.Set(0f, 0.36f);
		equipmentPanel.Top.Set(0f, 0f);
		equipmentPanel.Width.Set(-22f, 0.28f);
		equipmentPanel.Height.Set(0f, 1f);
		editorPage.Append(equipmentPanel);

		itemBrowserPanel = new ItemBrowserPanel(HandleItemSelected);
		itemBrowserPanel.Left.Set(0f, 0.64f);
		itemBrowserPanel.Top.Set(0f, 0f);
		itemBrowserPanel.Width.Set(-20f, 0.36f);
		itemBrowserPanel.Height.Set(0f, 1f);
		editorPage.Append(itemBrowserPanel);

		setupPanel = new NpcSetupPanel(session, buildState, HandleSavePackageRequested, HandleReturnToEditorRequested, SetFooter);
		setupPanel.Left.Set(20f, 0f);
		setupPanel.Top.Set(84f, 0f);
		setupPanel.Width.Set(-40f, 1f);
		setupPanel.Height.Set(-134f, 1f);

		galleryPanel = new NpcGalleryPanel(HandleProfileLoadedFromGallery, HandleEmptySlotSelected, SetFooter, () => setupPanel.Refresh());
		galleryPanel.Left.Set(20f, 0f);
		galleryPanel.Top.Set(84f, 0f);
		galleryPanel.Width.Set(-40f, 1f);
		galleryPanel.Height.Set(-134f, 1f);

		previewPanel.Activate();
		equipmentPanel.Activate();
		itemBrowserPanel.Activate();
		setupPanel.Activate();
		galleryPanel.Activate();

		footerText = new UIText("Start in the gallery. Pick a slot to create or continue an NPC package, finish the outfit in the editor, then move on to NPC Setup.", 0.66f);
		footerText.Left.Set(22f, 0f);
		footerText.Top.Set(-32f, 1f);
		backdrop.Append(footerText);

		SwitchPage(DripMenuPage.Gallery);
	}

	public void RefreshAll()
	{
		equipmentPanel.Refresh();
		itemBrowserPanel.RefreshCurrentSelection();
		setupPanel.Refresh();
		galleryPanel.RefreshProfiles();
	}

	public void ShowGallery()
	{
		SwitchPage(DripMenuPage.Gallery);
	}

	private void HandleExportRequested()
	{
		try
		{
			DripExportResult result = exportService.Export(session, buildState.AttackStyle);
			string fileName = Path.GetFileName(result.FilePath);
			string status = $"Exported {session.GetNpcTemplate().Label} with {result.FrameCount} frames to {fileName} ({result.FrameWidth}x{result.FrameHeight} per frame).";
			SetFooter(status, Color.LightGreen);
			previewPanel.SetStatus(status, Color.LightGreen);
		}
		catch (Exception exception)
		{
			string status = $"Export failed: {exception.Message}";
			SetFooter(status, Color.OrangeRed);
			previewPanel.SetStatus(status, Color.OrangeRed);
		}
	}

	private void HandleItemSelected(DripSlotId slotId, int itemType)
	{
		session.SetSlotItem(slotId, itemType);
		HandleSessionChanged();
		itemBrowserPanel.RefreshCurrentSelection();
		SetFooter($"{session.GetDefinition(slotId).Label} set to {session.GetSlotDisplayName(slotId)}.", Color.LightBlue);
	}

	private void HandleProfileLoadedFromGallery(DripSavedNpcProfile profile)
	{
		session.LoadVisualState(profile.VisualState);
		buildState.LoadFromProfile(profile);
		NormalizeSessionTemplateForCurrentSlot();
		previewRenderer.Invalidate();
		equipmentPanel.Refresh();
		itemBrowserPanel.RefreshCurrentSelection();
		setupPanel.Refresh();
		SwitchPage(DripMenuPage.Editor);
		SetFooter($"Loaded \"{profile.DisplayName}\" into the editor. Finish the look here, then move on to NPC Setup.", Color.LightGreen);
	}

	private void HandleEmptySlotSelected(bool isTownSlot, int slotIndex)
	{
		DripNpcTemplateId defaultTemplate = DripNpcTemplateCatalog.GetDefaultForRole(isTownSlot ? DripSavedNpcRole.TownGuide : DripSavedNpcRole.Enemy).Id;
		session.ResetToDefaults(defaultTemplate);
		buildState.ResetForNewProfile(session);
		buildState.SetPreferredPackagedSlot(isTownSlot, slotIndex);
		previewRenderer.Invalidate();
		equipmentPanel.Refresh();
		itemBrowserPanel.RefreshCurrentSelection();
		setupPanel.Refresh();
		SwitchPage(DripMenuPage.Editor);
		SetFooter($"Opened {(isTownSlot ? "town" : "hostile")} slot {slotIndex:00}. Build the outfit here, then continue to NPC Setup.", Color.LightBlue);
	}

	private void HandleOpenSetupRequested()
	{
		setupPanel.Refresh();
		SwitchPage(DripMenuPage.Setup);
		SetFooter("Moved from the editor into NPC Setup. Use the left-side page buttons to edit stats and spawn behavior.", Color.LightBlue);
	}

	private void HandleReturnToGalleryRequested()
	{
		galleryPanel.RefreshProfiles();
		SwitchPage(DripMenuPage.Gallery);
		SetFooter("Returned to the slot gallery. Pick any slot to create or continue an NPC package.", Color.LightBlue);
	}

	private void HandleReturnToEditorRequested()
	{
		equipmentPanel.Refresh();
		itemBrowserPanel.RefreshCurrentSelection();
		SwitchPage(DripMenuPage.Editor);
		SetFooter("Returned to the editor. Finish the outfit here before saving the NPC package.", Color.LightBlue);
	}

	private void HandleSavePackageRequested()
	{
		try
		{
				DripSavedNpcProfile? previousProfile = DripSavedNpcRuntimeSystem.GetProfileById(buildState.CurrentProfileId);
				string profileId = buildState.EnsureProfileId();
				string sheetPath = DripSavedNpcStore.GetSheetPath(profileId, "sheet.png");
				DripExportResult result = exportService.ExportToFile(session, buildState.AttackStyle, sheetPath);
				DripSavedNpcProfile profile = buildState.CreateProfile(session, result, Path.GetFileName(sheetPath), "head.png");
				if (profile.IsTownProfile)
				{
					exportService.ExportTownHeadToFile(session, buildState.AttackStyle, profile.GetHeadPath());
					if (profile.PackagedSlotIndex > 0)
						exportService.ExportTownHeadToFile(session, buildState.AttackStyle, DripSavedNpcStore.GetGeneratedTownHeadSourcePath(profile.PackagedSlotIndex));
				}

				string requestedDisplayName = profile.DisplayName;
				DripSavedNpcStore.SaveProfile(profile);
			DripProfileSaveRefreshResult refreshResult = DripSavedNpcRuntimeSystem.HandleProfileSaved(previousProfile, profile);
			buildState.SetDisplayName(profile.DisplayName);
			string packagedStatus = profile.PackagedSlotIndex > 0
				? $" Saved into packaged slot {profile.PackagedSlotIndex:00}, which is the shipped in-game NPC path for this package."
				: " This profile does not currently own a packaged slot, so it stays on the legacy unslotted path.";

			setupPanel.Refresh();
			galleryPanel.RefreshProfiles();
			string renameStatus = string.Equals(requestedDisplayName, profile.DisplayName, StringComparison.Ordinal)
				? string.Empty
				: $" Name adjusted from \"{requestedDisplayName}\" to \"{profile.DisplayName}\" to avoid NPC name conflicts.";
			string liveRefreshStatus = refreshResult.ToStatusSuffix();
			string status = $"Saved NPC package \"{profile.DisplayName}\" to {DripSavedNpcStore.GetProfileDirectory(profile.Id)}.{renameStatus}{packagedStatus}{liveRefreshStatus}";
			SwitchPage(DripMenuPage.Gallery);
			SetFooter(status, Color.LightGreen);
			previewPanel.SetStatus(status, Color.LightGreen);
		}
		catch (Exception exception)
		{
			string status = $"Save failed: {exception.Message}";
			SetFooter(status, Color.OrangeRed);
		}
	}

	private void HandleSessionChanged()
	{
		NormalizeSessionTemplateForCurrentSlot();
		buildState.SyncTemplateIdentity(session.NpcTemplate);
		previewRenderer.Invalidate();
		equipmentPanel.Refresh();
		itemBrowserPanel.RefreshCurrentSelection();
		setupPanel.Refresh();
	}

	private void OpenBrowserForSlot(DripSlotId slotId)
	{
		DripSlotDefinition definition = session.GetDefinition(slotId);
		itemBrowserPanel.OpenFor(definition, session);
		SetFooter($"Browsing {definition.Label}. Click an item to apply it immediately.", Color.LightBlue);
	}

	private void SetFooter(string text, Color color)
	{
		footerText.SetText(text);
		footerText.TextColor = color;
	}

	private void StepTemplateForCurrentSlot(int delta)
	{
		DripNpcTemplateId nextTemplate = DripNpcTemplateCatalog.StepForRole(session.NpcTemplate, delta, buildState.SlotRole).Id;
		session.SetNpcTemplate(nextTemplate);
		HandleSessionChanged();
	}

	private void NormalizeSessionTemplateForCurrentSlot()
	{
		// keep town and hostile slot identity glued to the slot. the sheet picker should never
		// quietly turn a town package into an enemy package or the other way around.
		DripNpcTemplateId normalizedTemplate = buildState.NormalizeTemplateForSlot(session.NpcTemplate);
		if (normalizedTemplate != session.NpcTemplate)
			session.SetNpcTemplate(normalizedTemplate);
	}

	private void SwitchPage(DripMenuPage page)
	{
		if (currentPageElement?.Parent != null)
			currentPageElement.Remove();

		currentPage = page;
		currentPageElement = page switch
		{
			DripMenuPage.Setup => setupPanel,
			DripMenuPage.Gallery => galleryPanel,
			_ => editorPage,
		};

		backdrop.Append(currentPageElement);

		if (page == DripMenuPage.Gallery)
			galleryPanel.RefreshProfiles();
		else if (page == DripMenuPage.Setup)
			setupPanel.Refresh();
		else
			equipmentPanel.Refresh();
	}
}
