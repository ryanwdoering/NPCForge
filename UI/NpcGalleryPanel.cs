using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.Systems;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class NpcGalleryPanel : UIPanel
{
	private readonly Action<bool, int> openEmptySlotAction;
	private readonly Action<DripSavedNpcProfile> loadProfileAction;
	private readonly Action<string, Color> setFooterAction;
	private readonly Action? profilesChangedAction;
	private UIList profileList = null!;
	private UIText summaryText = null!;
	private List<DripSavedNpcProfile> profiles = new();

	public NpcGalleryPanel(Action<DripSavedNpcProfile> loadProfileAction, Action<bool, int> openEmptySlotAction, Action<string, Color> setFooterAction, Action? profilesChangedAction = null)
	{
		this.loadProfileAction = loadProfileAction;
		this.openEmptySlotAction = openEmptySlotAction;
		this.setFooterAction = setFooterAction;
		this.profilesChangedAction = profilesChangedAction;
	}

	public override void OnInitialize()
	{
		BackgroundColor = new Color(23, 28, 37) * 0.96f;
		BorderColor = new Color(78, 104, 138);

		var title = new UIText("NPC Creator Gallery", 0.82f, true);
		title.Left.Set(16f, 0f);
		title.Top.Set(14f, 0f);
		Append(title);

		summaryText = new UIText("Pick a packaged NPC slot. Full slots load their saved package, and empty slots open a fresh editor session for that slot.", 0.58f, false)
		{
			IsWrapped = true,
		};
		summaryText.Left.Set(16f, 0f);
		summaryText.Top.Set(44f, 0f);
		summaryText.Width.Set(-134f, 1f);
		Append(summaryText);

		var refreshButton = new UITextPanel<string>("Refresh", 0.6f, false)
		{
			BackgroundColor = new Color(62, 74, 95) * 0.94f,
			BorderColor = new Color(118, 147, 187),
		};
		refreshButton.Left.Set(-108f, 1f);
		refreshButton.Top.Set(18f, 0f);
		refreshButton.Width.Set(92f, 0f);
		refreshButton.Height.Set(32f, 0f);
		refreshButton.OnLeftClick += (_, _) => RefreshProfiles(reloadFromDisk: true);
		Append(refreshButton);

		profileList = new UIList();
		profileList.Left.Set(14f, 0f);
		profileList.Top.Set(92f, 0f);
		profileList.Width.Set(-34f, 1f);
		profileList.Height.Set(-106f, 1f);
		profileList.ListPadding = 8f;
		profileList.ManualSortMethod = _ => { };
		Append(profileList);

		var scrollbar = new UIScrollbar();
		scrollbar.Left.Set(-20f, 1f);
		scrollbar.Top.Set(92f, 0f);
		scrollbar.Height.Set(-106f, 1f);
		Append(scrollbar);
		profileList.SetScrollbar(scrollbar);

		RefreshProfiles(reloadFromDisk: true);
	}

	public void RefreshProfiles(bool reloadFromDisk = false)
	{
		if (profileList == null || summaryText == null)
			return;

		if (reloadFromDisk)
			DripSavedNpcRuntimeSystem.ReloadProfiles();

		profiles = new List<DripSavedNpcProfile>(DripSavedNpcRuntimeSystem.GetProfiles());
		profileList.Clear();

		int activeTownProfiles = 0;
		int enabledProfiles = 0;
		for (int index = 0; index < profiles.Count; index++)
		{
			DripSavedNpcProfile profile = profiles[index];
			if (IsSpawnEnabled(profile))
				enabledProfiles++;

			if (profile.IsTownProfile && profile.TownSpawn.ActiveTownProfile)
				activeTownProfiles++;
		}

		summaryText.SetText($"{profiles.Count} saved NPC package(s). Enemy slots: {DripPackagedNpcSlotService.MaxEnemySlots}. Town slots: {DripPackagedNpcSlotService.MaxTownSlots}. Enabled: {enabledProfiles}. Active town profiles: {activeTownProfiles}.");
		AddSectionHeader("Hostile NPC Slots");
		for (int slotIndex = 1; slotIndex <= DripPackagedNpcSlotService.MaxEnemySlots; slotIndex++)
			AddSlotRow(isTownSlot: false, slotIndex);

		AddSectionHeader("Town NPC Slots");
		for (int slotIndex = 1; slotIndex <= DripPackagedNpcSlotService.MaxTownSlots; slotIndex++)
			AddSlotRow(isTownSlot: true, slotIndex);

		profileList.Recalculate();
	}

	private void AddSectionHeader(string text)
	{
		var header = new UITextPanel<string>(text, 0.62f, false)
		{
			Width = { Pixels = -4f, Percent = 1f },
			Height = { Pixels = 36f, Percent = 0f },
			BackgroundColor = new Color(31, 40, 56) * 0.94f,
			BorderColor = new Color(90, 113, 147),
		};
		profileList.Add(header);
	}

	private void AddSlotRow(bool isTownSlot, int slotIndex)
	{
		DripSavedNpcProfile? profile = FindProfileBySlot(isTownSlot, slotIndex);
		var row = new ProfileRow(profile, isTownSlot, slotIndex, HandleLoadProfile, HandleOpenEmptySlot, HandleToggleSpawn, HandleDeleteProfile);
		row.Activate();
		profileList.Add(row);
	}

	private DripSavedNpcProfile? FindProfileBySlot(bool isTownSlot, int slotIndex)
	{
		for (int index = 0; index < profiles.Count; index++)
		{
			DripSavedNpcProfile profile = profiles[index];
			if (profile.IsTownProfile == isTownSlot && profile.PackagedSlotIndex == slotIndex)
				return profile;
		}

		return null;
	}

	private void HandleDeleteProfile(DripSavedNpcProfile profile)
	{
		DripSavedNpcStore.DeleteProfile(profile.Id);
		DripSavedNpcRuntimeSystem.ReloadProfiles();
		profilesChangedAction?.Invoke();
		setFooterAction($"Deleted saved NPC profile \"{profile.DisplayName}\" from its packaged slot.", Color.Orange);
		RefreshProfiles();
	}

	private void HandleLoadProfile(DripSavedNpcProfile profile)
	{
		loadProfileAction(profile);
	}

	private void HandleOpenEmptySlot(bool isTownSlot, int slotIndex)
	{
		openEmptySlotAction(isTownSlot, slotIndex);
	}

	private void HandleToggleSpawn(DripSavedNpcProfile profile)
	{
		bool enable = !IsSpawnEnabled(profile);
		if (profile.IsTownProfile)
			profile.TownSpawn.Enabled = enable;
		else
			profile.EnemySpawn.Enabled = enable;

		DripSavedNpcStore.SaveProfile(profile);
		DripSavedNpcRuntimeSystem.ReloadProfiles();
		profilesChangedAction?.Invoke();

		string roleLabel = profile.IsTownProfile ? "town" : "enemy";
		string stateLabel = enable ? "enabled" : "disabled";
		setFooterAction($"{stateLabel} {roleLabel} spawning for \"{profile.DisplayName}\".", enable ? Color.LightGreen : Color.Orange);
		RefreshProfiles();
	}

	private static bool IsSpawnEnabled(DripSavedNpcProfile profile)
	{
		return profile.IsTownProfile ? profile.TownSpawn.Enabled : profile.EnemySpawn.Enabled;
	}

	private sealed class ProfileRow : UIPanel
	{
		private readonly bool isTownSlot;
		private readonly int slotIndex;
		private readonly Action<bool, int> openEmptySlotAction;
		private readonly Action<DripSavedNpcProfile> deleteAction;
		private readonly Action<DripSavedNpcProfile> loadAction;
		private readonly Action<DripSavedNpcProfile> toggleSpawnAction;
		private readonly DripSavedNpcProfile? profile;
		private UITextPanel<string> deleteButton = null!;
		private UITextPanel<string> loadButton = null!;
		private UITextPanel<string> toggleButton = null!;

		public ProfileRow(DripSavedNpcProfile? profile, bool isTownSlot, int slotIndex, Action<DripSavedNpcProfile> loadAction, Action<bool, int> openEmptySlotAction, Action<DripSavedNpcProfile> toggleSpawnAction, Action<DripSavedNpcProfile> deleteAction)
		{
			this.profile = profile;
			this.isTownSlot = isTownSlot;
			this.slotIndex = slotIndex;
			this.loadAction = loadAction;
			this.openEmptySlotAction = openEmptySlotAction;
			this.toggleSpawnAction = toggleSpawnAction;
			this.deleteAction = deleteAction;

			Width.Set(-4f, 1f);
			Height.Set(134f, 0f);
			BackgroundColor = new Color(39, 49, 67) * 0.96f;
			BorderColor = new Color(91, 114, 145);
		}

		public override void OnInitialize()
		{
			bool isEmpty = profile == null;
			DripSavedNpcProfile? savedProfile = profile;
			string slotLabel = isTownSlot ? $"Town Slot {slotIndex:00}" : $"Enemy Slot {slotIndex:00}";
			var previewSpacer = new UIElement();
			previewSpacer.Left.Set(10f, 0f);
			previewSpacer.Top.Set(10f, 0f);
			previewSpacer.Width.Set(64f, 0f);
			previewSpacer.Height.Set(92f, 0f);
			Append(previewSpacer);

			var title = new UIText(isEmpty ? slotLabel : $"Name: {savedProfile!.DisplayName}", 0.62f, true);
			title.Left.Set(86f, 0f);
			title.Top.Set(8f, 0f);
			title.Width.Set(-362f, 1f);
			Append(title);

			string roleLabel = isEmpty ? (isTownSlot ? "Empty town slot" : "Empty hostile slot") : DripNpcIdentity.GetLabel(savedProfile!.Template);
			string extra = !isEmpty && savedProfile!.IsTownProfile && savedProfile.TownSpawn.ActiveTownProfile ? " | Active Town" : string.Empty;
			string templateLabel = isEmpty ? "No package saved" : DripNpcTemplateCatalog.GetDefinition(savedProfile!.Template).Label;
			string baseAiLabel = isEmpty ? "Pick a sheet in the editor" : Lang.GetNPCNameValue(savedProfile!.InheritVanillaNpcId);
			bool enabled = !isEmpty && IsSpawnEnabled(savedProfile!);
			string spawnLabel = isEmpty ? "Ready to create" : enabled ? "Spawn: Enabled" : "Spawn: Disabled";
			var roleText = new UIText($"Role: {roleLabel}", 0.5f, false);
			roleText.Left.Set(86f, 0f);
			roleText.Top.Set(32f, 0f);
			roleText.Width.Set(-362f, 1f);
			Append(roleText);

			var aiText = new UIText($"AI Type: {baseAiLabel}", 0.5f, false);
			aiText.Left.Set(86f, 0f);
			aiText.Top.Set(50f, 0f);
			aiText.Width.Set(-362f, 1f);
			Append(aiText);

			string realNpcLabel = isEmpty ? "No package yet" : DripNpcRegistrationService.IsRealNpcRegistered(savedProfile!) ? "Yes" : "No";
			var realNpcText = new UIText($"Real NPC: {realNpcLabel}", 0.5f, false);
			realNpcText.Left.Set(86f, 0f);
			realNpcText.Top.Set(68f, 0f);
			realNpcText.Width.Set(-362f, 1f);
			Append(realNpcText);

			var detail = new UIText($"Sheet: {templateLabel} | {spawnLabel}{extra}", 0.48f, false)
			{
				IsWrapped = true,
			};
			detail.Left.Set(86f, 0f);
			detail.Top.Set(86f, 0f);
			detail.Width.Set(-362f, 1f);
			Append(detail);

			string savedText = isEmpty
				? "Click to create a new NPC package in this slot."
				: $"Saved: {savedProfile!.SavedUtc.ToLocalTime():yyyy-MM-dd HH:mm} | {(System.IO.File.Exists(savedProfile.GetSheetPath()) ? $"{savedProfile.FrameCount} frames" : "Missing sheet")}";
			var savedAt = new UIText(savedText, 0.48f, false);
			savedAt.Left.Set(86f, 0f);
			savedAt.Top.Set(106f, 0f);
			savedAt.Width.Set(-362f, 1f);
			Append(savedAt);

			toggleButton = new UITextPanel<string>(enabled ? "Disable" : "Enable", 0.56f, false)
			{
				BackgroundColor = enabled ? new Color(92, 58, 58) * 0.92f : new Color(47, 88, 72) * 0.96f,
				BorderColor = enabled ? new Color(166, 105, 105) : new Color(126, 202, 160),
			};
			toggleButton.Left.Set(-264f, 1f);
			toggleButton.Top.Set(20f, 0f);
			toggleButton.Width.Set(76f, 0f);
			toggleButton.Height.Set(32f, 0f);
			if (!isEmpty)
			{
				toggleButton.OnLeftClick += (_, _) => toggleSpawnAction(savedProfile!);
				Append(toggleButton);
			}

			loadButton = new UITextPanel<string>(isEmpty ? "Create" : "Edit", 0.56f, false)
			{
				BackgroundColor = new Color(45, 73, 103) * 0.94f,
				BorderColor = new Color(118, 154, 201),
			};
			loadButton.Left.Set(-182f, 1f);
			loadButton.Top.Set(20f, 0f);
			loadButton.Width.Set(76f, 0f);
			loadButton.Height.Set(32f, 0f);
			loadButton.OnLeftClick += (_, _) =>
			{
				if (isEmpty)
					openEmptySlotAction(isTownSlot, slotIndex);
				else
					loadAction(savedProfile!);
			};
			Append(loadButton);

			deleteButton = new UITextPanel<string>("Delete Pkg", 0.52f, false)
			{
				BackgroundColor = new Color(92, 58, 58) * 0.92f,
				BorderColor = new Color(166, 105, 105),
			};
			deleteButton.Left.Set(-96f, 1f);
			deleteButton.Top.Set(20f, 0f);
			deleteButton.Width.Set(88f, 0f);
			deleteButton.Height.Set(32f, 0f);
			if (!isEmpty)
			{
				deleteButton.OnLeftClick += (_, _) => deleteAction(savedProfile!);
				Append(deleteButton);
			}
		}

		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);

			if ((toggleButton?.ContainsPoint(evt.MousePosition) ?? false)
				|| (loadButton?.ContainsPoint(evt.MousePosition) ?? false)
				|| (deleteButton?.ContainsPoint(evt.MousePosition) ?? false))
				return;

			if (profile == null)
				openEmptySlotAction(isTownSlot, slotIndex);
			else
				loadAction(profile);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);

			CalculatedStyle dimensions = GetDimensions();
			string slotLabel = isTownSlot ? $"Town Slot {slotIndex:00}" : $"Enemy Slot {slotIndex:00}";
			Rectangle previewBounds = new((int)dimensions.X + 10, (int)dimensions.Y + 10, 64, 92);
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			spriteBatch.Draw(pixel, previewBounds, new Color(28, 35, 48) * 0.96f);
			spriteBatch.Draw(pixel, new Rectangle(previewBounds.X, previewBounds.Y, previewBounds.Width, 1), new Color(101, 128, 163));
			spriteBatch.Draw(pixel, new Rectangle(previewBounds.X, previewBounds.Bottom - 1, previewBounds.Width, 1), new Color(101, 128, 163));
			spriteBatch.Draw(pixel, new Rectangle(previewBounds.X, previewBounds.Y, 1, previewBounds.Height), new Color(101, 128, 163));
			spriteBatch.Draw(pixel, new Rectangle(previewBounds.Right - 1, previewBounds.Y, 1, previewBounds.Height), new Color(101, 128, 163));

			DripSavedNpcProfile? savedProfile = profile;
			Texture2D? texture = savedProfile == null ? null : DripSavedNpcRuntimeSystem.GetTexture(savedProfile);
			if (texture != null && savedProfile != null && savedProfile.FrameWidth > 0 && savedProfile.FrameHeight > 0)
			{
				Rectangle source = new(0, 0, Math.Min(savedProfile.FrameWidth, texture.Width), Math.Min(savedProfile.FrameHeight, texture.Height));
				Vector2 sourceSize = source.Size();
				float scale = MathF.Min((previewBounds.Width - 8f) / sourceSize.X, (previewBounds.Height - 8f) / sourceSize.Y);
				Vector2 position = new(previewBounds.Center.X, previewBounds.Center.Y);
				Vector2 origin = sourceSize * 0.5f;
				spriteBatch.Draw(texture, position, source, Color.White, 0f, origin, scale, SpriteEffects.None, 0f);
			}
			else
			{
				Utils.DrawBorderString(spriteBatch, "No\nSheet", new Vector2(previewBounds.X + 13f, previewBounds.Y + 18f), new Color(212, 180, 180), 0.55f);
			}

			if (IsMouseHovering)
			{
				string hoverText = profile == null
					? $"Click to create a package in {slotLabel}."
					: $"Click to edit \"{savedProfile!.DisplayName}\". Sheet: {savedProfile.GetSheetPath()}";
				Main.instance.MouseText(hoverText);
			}
		}
	}
}
