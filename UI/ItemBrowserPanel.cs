using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class ItemBrowserPanel : UIPanel
{
	private readonly Action<DripSlotId, int> selectItemAction;
	private DripEditorSession? currentSession;
	private UIList itemList = null!;
	private SearchTextBox searchBox = null!;
	private UIText summaryText = null!;
	private UIText titleText = null!;
	private DripSlotDefinition? currentSlot;
	private string searchQuery = string.Empty;

	public ItemBrowserPanel(Action<DripSlotId, int> selectItemAction)
	{
		this.selectItemAction = selectItemAction;
	}

	public override void OnInitialize()
	{
		BackgroundColor = new Color(23, 28, 37) * 0.96f;
		BorderColor = new Color(78, 104, 138);

		titleText = new UIText("Item Browser", 0.82f, true);
		titleText.Left.Set(16f, 0f);
		titleText.Top.Set(14f, 0f);
		Append(titleText);

		summaryText = new UIText("Select a slot from the equipment panel to browse matching items.", 0.5f, false);
		summaryText.Left.Set(16f, 0f);
		summaryText.Top.Set(44f, 0f);
		summaryText.Width.Set(-28f, 1f);
		Append(summaryText);

		searchBox = new SearchTextBox("Search by item name, mod, #ID, or id:123");
		searchBox.Left.Set(16f, 0f);
		searchBox.Top.Set(86f, 0f);
		searchBox.Width.Set(-144f, 1f);
		searchBox.Height.Set(32f, 0f);
		searchBox.OnLeftClick += (_, _) => SetSearchFocused(true);
		searchBox.OnRightClick += (_, _) => ClearSearch();
		Append(searchBox);

		var clearSearchButton = new UITextPanel<string>("Clear Search", 0.56f, false)
		{
			BackgroundColor = new Color(62, 74, 95) * 0.94f,
			BorderColor = new Color(118, 147, 187),
		};
		clearSearchButton.Left.Set(-120f, 1f);
		clearSearchButton.Top.Set(86f, 0f);
		clearSearchButton.Width.Set(104f, 0f);
		clearSearchButton.Height.Set(32f, 0f);
		clearSearchButton.OnLeftClick += (_, _) => ClearSearch();
		Append(clearSearchButton);

		var clearSlotButton = new UITextPanel<string>("Clear Slot", 0.62f, false)
		{
			BackgroundColor = new Color(92, 58, 58) * 0.92f,
			BorderColor = new Color(166, 105, 105),
		};
		clearSlotButton.Left.Set(16f, 0f);
		clearSlotButton.Top.Set(126f, 0f);
		clearSlotButton.Width.Set(112f, 0f);
		clearSlotButton.Height.Set(32f, 0f);
		clearSlotButton.OnLeftClick += (_, _) =>
		{
			if (currentSlot.HasValue)
				selectItemAction(currentSlot.Value.Id, 0);
		};
		Append(clearSlotButton);

		itemList = new UIList();
		itemList.Left.Set(14f, 0f);
		itemList.Top.Set(168f, 0f);
		itemList.Width.Set(-34f, 1f);
		itemList.Height.Set(-182f, 1f);
		itemList.ListPadding = 8f;
		Append(itemList);

		var scrollbar = new UIScrollbar();
		scrollbar.Left.Set(-20f, 1f);
		scrollbar.Top.Set(168f, 0f);
		scrollbar.Height.Set(-182f, 1f);
		Append(scrollbar);
		itemList.SetScrollbar(scrollbar);

		ClearSelection();
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		UpdateSearchInput();
	}

	public override void LeftMouseDown(UIMouseEvent evt)
	{
		base.LeftMouseDown(evt);
		if (!searchBox.ContainsPoint(evt.MousePosition))
			SetSearchFocused(false);
	}

	public void ClearSelection()
	{
		currentSlot = null;
		currentSession = null;
		SetSearchFocused(false);
		titleText.SetText("Item Browser");
		summaryText.SetText("Select a slot from the equipment panel to browse all matching items.");
		itemList.Clear();
		itemList.Add(new InfoListRow("No slot selected yet."));
		itemList.Recalculate();
	}

	public void OpenFor(DripSlotDefinition slotDefinition, DripEditorSession session)
	{
		currentSlot = slotDefinition;
		currentSession = session;
		RebuildEntries();
	}

	public void RefreshCurrentSelection()
	{
		if (currentSlot.HasValue && currentSession != null)
		{
			UpdateSummaryText(
				DripItemCatalog.GetEntries(currentSlot.Value.Category).Count,
				DripItemCatalog.SearchEntries(currentSlot.Value.Category, searchQuery).Count);
		}
	}

	private void RebuildEntries()
	{
		itemList.Clear();

		if (!currentSlot.HasValue || currentSession == null)
		{
			ClearSelection();
			return;
		}

		DripSlotDefinition slotDefinition = currentSlot.Value;
		var allEntries = DripItemCatalog.GetEntries(slotDefinition.Category);
		var filteredEntries = DripItemCatalog.SearchEntries(slotDefinition.Category, searchQuery);

		titleText.SetText(slotDefinition.Label);
		UpdateSummaryText(allEntries.Count, filteredEntries.Count);
		itemList.Add(new DripItemListRow(
			new DripItemEntry(0, "Nothing", "Always available", string.Empty),
			slotDefinition.Id,
			selectItemAction));

		if (filteredEntries.Count == 0)
		{
			itemList.Add(new InfoListRow("No items match the current search."));
		}
		else
		{
			for (int index = 0; index < filteredEntries.Count; index++)
				itemList.Add(new DripItemListRow(filteredEntries[index], slotDefinition.Id, selectItemAction));
		}

		itemList.Recalculate();
	}

	private void ClearSearch()
	{
		SetSearchQuery(string.Empty);
		SetSearchFocused(true);
		Main.clrInput();
	}

	private void SetSearchFocused(bool focused)
	{
		if (searchBox.Focused == focused)
			return;

		searchBox.SetFocused(focused);
		if (focused)
			Main.clrInput();
	}

	private void SetSearchQuery(string value)
	{
		if (string.Equals(searchQuery, value, StringComparison.Ordinal))
			return;

		searchQuery = value;
		searchBox.SetText(searchQuery);

		if (currentSlot.HasValue && currentSession != null)
			RebuildEntries();
	}

	private void UpdateSearchInput()
	{
		searchBox.SetText(searchQuery);
		if (!searchBox.Focused)
			return;

		PlayerInput.WritingText = true;
		Main.instance?.HandleIME();
		Main.LocalPlayer.mouseInterface = true;
		Main.CurrentInputTextTakerOverride = this;

		string updatedQuery = Main.GetInputText(searchQuery, false);
		if (updatedQuery.Length > 64)
			updatedQuery = updatedQuery[..64];

		if (!string.Equals(updatedQuery, searchQuery, StringComparison.Ordinal))
			SetSearchQuery(updatedQuery);

		if (Main.inputTextEnter || Main.inputTextEscape)
			SetSearchFocused(false);
	}

	private void UpdateSummaryText(int totalCount, int filteredCount)
	{
		if (!currentSlot.HasValue || currentSession == null)
			return;

		string currentText = Truncate(currentSession.GetSlotDisplayName(currentSlot.Value.Id), 26);
		string filterText = string.IsNullOrWhiteSpace(searchQuery)
			? "All matches + Nothing"
			: $"Filter: {Truncate(searchQuery, 18)}";

		summaryText.SetText($"{filteredCount}/{totalCount} shown | Current: {currentText} | {filterText}");
	}

	private static string Truncate(string text, int maxLength)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
			return text;

		return text[..Math.Max(1, maxLength - 3)] + "...";
	}

	private sealed class DripItemListRow : UIElement
	{
		private readonly Action<DripSlotId, int> onSelect;
		private readonly DripItemEntry entry;
		private readonly DripSlotId slotId;

		public DripItemListRow(DripItemEntry entry, DripSlotId slotId, Action<DripSlotId, int> onSelect)
		{
			this.entry = entry;
			this.slotId = slotId;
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

			if (IsMouseHovering)
				Main.instance.MouseText(entry.Type > 0 ? $"{entry.Name} ({entry.SourceMod}) [ID: {entry.Type}]" : "Clear the current slot.");
		}

		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);
			onSelect(slotId, entry.Type);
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

	private sealed class InfoListRow : UITextPanel<string>
	{
		public InfoListRow(string text)
			: base(text, 0.62f, false)
		{
			Width.Set(-4f, 1f);
			Height.Set(38f, 0f);
			BackgroundColor = new Color(42, 50, 66) * 0.94f;
			BorderColor = new Color(83, 104, 133);
		}
	}

	private sealed class SearchTextBox : UIElement
	{
		private readonly string placeholderText;
		private string currentText = string.Empty;

		public SearchTextBox(string placeholderText)
		{
			this.placeholderText = placeholderText;
		}

		public bool Focused { get; private set; }

		public void SetFocused(bool focused)
		{
			Focused = focused;
		}

		public void SetText(string text)
		{
			currentText = text ?? string.Empty;
		}

		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);

			CalculatedStyle dimensions = GetDimensions();
			Rectangle bounds = dimensions.ToRectangle();
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Color background = Focused ? new Color(43, 61, 86) : new Color(33, 42, 58);
			Color border = Focused ? new Color(166, 202, 255) : new Color(98, 124, 161);

			spriteBatch.Draw(pixel, bounds, background * 0.96f);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 1, bounds.Height), border);
			spriteBatch.Draw(pixel, new Rectangle(bounds.Right - 1, bounds.Y, 1, bounds.Height), border);

			bool showPlaceholder = string.IsNullOrWhiteSpace(currentText);
			string rawText = showPlaceholder ? placeholderText : currentText;
			if (Focused && !showPlaceholder && Main.GameUpdateCount / 20 % 2 == 0)
				rawText += "|";
			else if (Focused && showPlaceholder)
				rawText = "|";

			string visibleText = TrimToWidth(rawText, bounds.Width - 20f, 0.72f);
			Color textColor = showPlaceholder ? new Color(158, 171, 192) : Color.White;
			Utils.DrawBorderString(spriteBatch, visibleText, new Vector2(bounds.X + 9f, bounds.Y + 7f), textColor, 0.72f);

			if (IsMouseHovering)
				Main.instance.MouseText("Search loaded items by name, source mod, #ID, or id:123. Right click to clear.");
		}

		private static string TrimToWidth(string text, float maxWidth, float scale)
		{
			if (string.IsNullOrEmpty(text))
				return string.Empty;

			string visible = text;
			while (visible.Length > 1 && FontAssets.MouseText.Value.MeasureString(visible).X * scale > maxWidth)
				visible = visible[1..];

			return visible;
		}
	}
}
