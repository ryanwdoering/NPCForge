using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using NPCForge.Core;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class EquipmentPanel : UIPanel
{
	private readonly Action onSessionChanged;
	private readonly Action<DripSlotId> openBrowserAction;
	private readonly Action<int> stepTemplateAction;
	private readonly DripEditorSession session;
	private readonly Dictionary<DripColorSlot, UITextPanel<string>> colorButtons = new();
	private readonly Dictionary<DripSlotId, UITextPanel<string>> slotButtons = new();
	private readonly Dictionary<DripSlotId, string> slotPrefixes = new();
	private UITextPanel<string> hairButton = null!;
	private UITextPanel<string> sexButton = null!;
	private UITextPanel<string> templateButton = null!;

	public EquipmentPanel(DripEditorSession session, Action<DripSlotId> openBrowserAction, Action<int> stepTemplateAction, Action onSessionChanged)
	{
		this.session = session;
		this.openBrowserAction = openBrowserAction;
		this.stepTemplateAction = stepTemplateAction;
		this.onSessionChanged = onSessionChanged;
	}

	public override void OnInitialize()
	{
		BackgroundColor = new Color(23, 28, 37) * 0.96f;
		BorderColor = new Color(78, 104, 138);

		var title = new UIText("Equipment Editor", 0.82f, true);
		title.Left.Set(16f, 0f);
		title.Top.Set(14f, 0f);
		Append(title);

		var hint = new UIText("Equip and dye stay together. NPC Sheet changes poses only. Right click sheet, hair, and colors to cycle backward.", 0.48f, false);
		hint.Left.Set(16f, 0f);
		hint.Top.Set(44f, 0f);
		hint.Width.Set(-28f, 1f);
		Append(hint);

		var list = new UIList();
		list.Left.Set(14f, 0f);
		list.Top.Set(92f, 0f);
		list.Width.Set(-34f, 1f);
		list.Height.Set(-106f, 1f);
		list.ListPadding = 6f;
		list.ManualSortMethod = _ => { };
		Append(list);

		var scrollbar = new UIScrollbar();
		scrollbar.Left.Set(-20f, 1f);
		scrollbar.Top.Set(92f, 0f);
		scrollbar.Height.Set(-106f, 1f);
		Append(scrollbar);
		list.SetScrollbar(scrollbar);

		list.AddRange(
		[
			CreateSectionHeader("Armor"),
			CreateSlotRow("Head", DripSlotId.Head, DripSlotId.HeadDye),
			CreateSlotRow("Body", DripSlotId.Body, DripSlotId.BodyDye),
			CreateSlotRow("Legs", DripSlotId.Legs, DripSlotId.LegsDye),
			CreateSectionHeader("Accessories"),
			CreateSlotRow("Accessory 1", DripSlotId.Accessory1, DripSlotId.AccessoryDye1),
			CreateSlotRow("Accessory 2", DripSlotId.Accessory2, DripSlotId.AccessoryDye2),
			CreateSlotRow("Accessory 3", DripSlotId.Accessory3, DripSlotId.AccessoryDye3),
			CreateSlotRow("Accessory 4", DripSlotId.Accessory4, DripSlotId.AccessoryDye4),
			CreateSlotRow("Accessory 5", DripSlotId.Accessory5, DripSlotId.AccessoryDye5),
			CreateSlotRow("Accessory 6", DripSlotId.Accessory6, DripSlotId.AccessoryDye6),
			CreateSlotRow("Accessory 7", DripSlotId.Accessory7, DripSlotId.AccessoryDye7),
			CreateSectionHeader("Appearance"),
		]);

		templateButton = CreateValueButton();
		templateButton.OnLeftClick += (_, _) => CycleTemplate(1);
		templateButton.OnRightClick += (_, _) => CycleTemplate(-1);
		templateButton.OnMouseOver += (_, _) => Main.instance.MouseText($"NPC Sheet: {session.GetNpcTemplateLabel()} (outfit stays as selected)");
		list.Add(CreateSingleButtonRow("NPC Sheet", templateButton));

		list.Add(CreateSingleSlotRow("Held Item", DripSlotId.HeldItem, "Browse"));

		sexButton = CreateValueButton();
		sexButton.OnLeftClick += (_, _) => CycleSex(1);
		sexButton.OnRightClick += (_, _) => CycleSex(-1);
		sexButton.OnMouseOver += (_, _) => Main.instance.MouseText($"Body Type: {session.GetSexLabel()}");
		list.Add(CreateSingleButtonRow("Body Type", sexButton));

		hairButton = CreateValueButton();
		hairButton.OnLeftClick += (_, _) => CycleHair(1);
		hairButton.OnRightClick += (_, _) => CycleHair(-1);
		hairButton.OnMouseOver += (_, _) => Main.instance.MouseText($"Hair Style: {session.GetHairLabel()}");
		list.Add(CreateSingleButtonRow("Hair Style", hairButton));
		list.Add(CreateSingleButtonRow("Hair", CreateColorButton(DripColorSlot.Hair)));
		list.Add(CreateSingleButtonRow("Eyes", CreateColorButton(DripColorSlot.Eyes)));
		list.Add(CreateSingleButtonRow("Skin", CreateColorButton(DripColorSlot.Skin)));
		list.Add(CreateSingleButtonRow("Shirt", CreateColorButton(DripColorSlot.Shirt)));
		list.Add(CreateSingleButtonRow("Undershirt", CreateColorButton(DripColorSlot.Undershirt)));
		list.Add(CreateSingleButtonRow("Pants", CreateColorButton(DripColorSlot.Pants)));
		list.Add(CreateSingleButtonRow("Shoes", CreateColorButton(DripColorSlot.Shoes)));

		Refresh();
	}

	public void Refresh()
	{
		if (templateButton == null || hairButton == null || sexButton == null)
			return;

		foreach ((DripSlotId slotId, UITextPanel<string> button) in slotButtons)
		{
			string value = session.GetSlotDisplayName(slotId);
			button.SetText($"{slotPrefixes[slotId]}: {Truncate(value, 12)}");
		}

		templateButton.SetText(Truncate(session.GetNpcTemplateLabel(), 20));
		sexButton.SetText(Truncate(session.GetSexLabel(), 16));
		hairButton.SetText(Truncate(session.GetHairLabel(), 16));

		foreach ((DripColorSlot slot, UITextPanel<string> button) in colorButtons)
			button.SetText(Truncate(session.GetColorLabel(slot), 12));
	}

	private UIPanel CreateSectionHeader(string text)
	{
		var panel = new UIPanel
		{
			BackgroundColor = new Color(31, 40, 56) * 0.94f,
			BorderColor = new Color(90, 113, 147),
		};
		panel.Width.Set(-6f, 1f);
		panel.Height.Set(28f, 0f);

		var label = new UIText(text, 0.56f, false);
		label.Left.Set(10f, 0f);
		label.Top.Set(4f, 0f);
		panel.Append(label);
		return panel;
	}

	private UIElement CreateSlotRow(string label, DripSlotId equipSlot, DripSlotId dyeSlot)
	{
		var row = new UIElement();
		row.Width.Set(-6f, 1f);
		row.Height.Set(34f, 0f);

		var labelText = new UIText(label, 0.54f, false);
		labelText.Left.Set(2f, 0f);
		labelText.Top.Set(6f, 0f);
		labelText.Width.Set(90f, 0f);
		row.Append(labelText);

		UITextPanel<string> equipButton = CreateValueButton();
		equipButton.Left.Set(98f, 0f);
		equipButton.Width.Set(-174f, 0.62f);
		BindSlotButton(equipButton, equipSlot, "Equip", label);
		row.Append(equipButton);

		UITextPanel<string> dyeButton = CreateValueButton();
		dyeButton.Left.Set(6f, 0.62f);
		dyeButton.Width.Set(-6f, 0.38f);
		BindSlotButton(dyeButton, dyeSlot, "Dye", label);
		row.Append(dyeButton);

		return row;
	}

	private UIElement CreateSingleSlotRow(string label, DripSlotId slotId, string prefix)
	{
		var row = new UIElement();
		row.Width.Set(-6f, 1f);
		row.Height.Set(34f, 0f);

		var labelText = new UIText(label, 0.54f, false);
		labelText.Left.Set(2f, 0f);
		labelText.Top.Set(6f, 0f);
		labelText.Width.Set(112f, 0f);
		row.Append(labelText);

		UITextPanel<string> button = CreateValueButton();
		button.Left.Set(120f, 0f);
		button.Width.Set(-120f, 1f);
		BindSlotButton(button, slotId, prefix, label);
		row.Append(button);
		return row;
	}

	private UIElement CreateSingleButtonRow(string label, UITextPanel<string> button)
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

	private void BindSlotButton(UITextPanel<string> button, DripSlotId slotId, string prefix, string groupLabel)
	{
		button.OnLeftClick += (_, _) => openBrowserAction(slotId);
		button.OnMouseOver += (_, _) => Main.instance.MouseText($"{groupLabel} {prefix}: {session.GetSlotDisplayName(slotId)}");
		slotButtons[slotId] = button;
		slotPrefixes[slotId] = prefix;
	}

	private UITextPanel<string> CreateColorButton(DripColorSlot slot)
	{
		var button = CreateValueButton();
		button.OnLeftClick += (_, _) => CycleColor(slot, 1);
		button.OnRightClick += (_, _) => CycleColor(slot, -1);
		button.OnMouseOver += (_, _) => Main.instance.MouseText($"{GetColorLabel(slot)}: {session.GetColorLabel(slot)}");
		colorButtons[slot] = button;
		return button;
	}

	private void CycleColor(DripColorSlot slot, int delta)
	{
		session.CycleColor(slot, delta);
		onSessionChanged();
		Refresh();
	}

	private void CycleHair(int delta)
	{
		session.CycleHair(delta);
		onSessionChanged();
		Refresh();
	}

	private void CycleSex(int delta)
	{
		session.CycleSex(delta);
		onSessionChanged();
		Refresh();
	}

	private void CycleTemplate(int delta)
	{
		stepTemplateAction(delta);
	}

	private static UITextPanel<string> CreateValueButton()
	{
		var button = new UITextPanel<string>(string.Empty, 0.5f, false)
		{
			BackgroundColor = new Color(43, 54, 74) * 0.94f,
			BorderColor = new Color(96, 121, 156),
		};
		button.Top.Set(0f, 0f);
		button.Height.Set(28f, 0f);
		return button;
	}

	private static string Truncate(string text, int maxLength)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
			return text;

		return text[..Math.Max(1, maxLength - 3)] + "...";
	}

	private static string GetColorLabel(DripColorSlot slot)
	{
		return slot switch
		{
			DripColorSlot.Hair => "Hair",
			DripColorSlot.Eyes => "Eyes",
			DripColorSlot.Skin => "Skin",
			DripColorSlot.Shirt => "Shirt",
			DripColorSlot.Undershirt => "Under",
			DripColorSlot.Pants => "Pants",
			DripColorSlot.Shoes => "Shoes",
			_ => slot.ToString(),
		};
	}
}
