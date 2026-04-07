using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NPCForge.Core;

public sealed class DripEditorSession
{
	private readonly int[] armorTypes = new int[20];
	private readonly int[] dyeTypes = new int[10];
	private readonly int[] colorSelections = new int[7];
	private int heldItemType;
	private bool isMale = true;

	public DripEditorSession()
	{
		ResetToDefaults(DripNpcTemplateId.Guide);
	}

	public DripAnimationMode AnimationMode { get; private set; } = DripAnimationMode.Idle;

	public int Direction { get; private set; } = 1;

	public int HairStyle { get; private set; }

	public bool IsMale => isMale;

	public DripNpcTemplateId NpcTemplate { get; private set; } = DripNpcTemplateId.Guide;

	public int Version { get; private set; } = 1;

	public float Zoom { get; private set; } = 2.35f;

	public int MaxHairStyles => HairLoader.Count > 0 ? HairLoader.Count : HairID.Count;

	public void ApplyTo(Player player)
	{
		for (int index = 0; index < armorTypes.Length; index++)
		{
			EnsureItem(player.armor, index);
			ApplyItemType(player.armor[index], armorTypes[index]);
		}

		for (int index = 0; index < dyeTypes.Length; index++)
		{
			EnsureItem(player.dye, index);
			ApplyItemType(player.dye[index], dyeTypes[index]);
		}

		for (int index = 0; index < player.miscDyes.Length; index++)
		{
			EnsureItem(player.miscDyes, index);
			player.miscDyes[index].TurnToAir();
		}

		if (player.lastVisualizedSelectedItem == null)
			player.lastVisualizedSelectedItem = new Item();

		for (int index = 0; index < player.inventory.Length; index++)
		{
			EnsureItem(player.inventory, index);
			player.inventory[index].TurnToAir();
		}

		ApplyItemType(player.inventory[0], heldItemType);
		player.selectedItem = 0;
		player.lastVisualizedSelectedItem = player.inventory[0].Clone();

		for (int index = 0; index < player.hideVisibleAccessory.Length; index++)
			player.hideVisibleAccessory[index] = false;

		player.Male = isMale;
		player.skinVariant = player.Male ? 0 : 4;
		player.hair = HairStyle;
		player.hairColor = GetColorValue(DripColorSlot.Hair);
		player.eyeColor = GetColorValue(DripColorSlot.Eyes);
		player.skinColor = GetColorValue(DripColorSlot.Skin);
		player.shirtColor = GetColorValue(DripColorSlot.Shirt);
		player.underShirtColor = GetColorValue(DripColorSlot.Undershirt);
		player.pantsColor = GetColorValue(DripColorSlot.Pants);
		player.shoeColor = GetColorValue(DripColorSlot.Shoes);
		player.hairDye = 0;
		player.width = 20;
		player.height = 42;
		player.direction = Direction;
		player.velocity = Vector2.Zero;
		player.gravDir = 1f;
		player.fullRotation = 0f;
		player.dead = false;
		player.ghost = false;
		player.invis = false;
		player.frozen = false;
		player.stoned = false;
		player.webbed = false;
		player.mount.Reset();
		player.ResetEffects();
		player.ResetVisibleAccessories();
		player.ResetAdvancedShadows();
	}

	public DripVisualStateData CreateVisualState()
	{
		return new DripVisualStateData
		{
			ArmorTypes = (int[])armorTypes.Clone(),
			DyeTypes = (int[])dyeTypes.Clone(),
			ColorSelections = (int[])colorSelections.Clone(),
			Direction = Direction,
			IsMale = isMale,
			HairStyle = HairStyle,
			HeldItemType = heldItemType,
			NpcTemplate = NpcTemplate,
			Zoom = Zoom,
		};
	}

	public void CycleColor(DripColorSlot slot, int delta)
	{
		var options = DripAppearanceCatalog.GetOptions(slot);
		int slotIndex = (int)slot;
		int nextIndex = WrapIndex(colorSelections[slotIndex] + delta, options.Count);

		if (nextIndex == colorSelections[slotIndex])
			return;

		colorSelections[slotIndex] = nextIndex;
		Touch();
	}

	public void CycleHair(int delta)
	{
		int maxHair = MaxHairStyles;
		if (maxHair <= 0)
			return;

		int nextHair = WrapIndex(HairStyle + delta, maxHair);
		if (nextHair == HairStyle)
			return;

		HairStyle = nextHair;
		Touch();
	}

	public DripColorOption GetColorOption(DripColorSlot slot)
	{
		var options = DripAppearanceCatalog.GetOptions(slot);
		return options[colorSelections[(int)slot]];
	}

	public Color GetColorValue(DripColorSlot slot)
	{
		return GetColorOption(slot).Value;
	}

	public string GetColorLabel(DripColorSlot slot)
	{
		return GetColorOption(slot).Name;
	}

	public DripNpcTemplateDefinition GetNpcTemplate()
	{
		return DripNpcTemplateCatalog.GetDefinition(NpcTemplate);
	}

	public string GetNpcTemplateLabel()
	{
		return GetNpcTemplate().Label;
	}

	public DripSlotDefinition GetDefinition(DripSlotId id)
	{
		return DripSlotCatalog.GetDefinition(id);
	}

	public string GetHairLabel()
	{
		return $"Style {HairStyle + 1}";
	}

	public string GetSexLabel()
	{
		return isMale ? "Male" : "Female";
	}

	public int GetSlotItemType(DripSlotId id)
	{
		DripSlotDefinition definition = GetDefinition(id);
		return definition.StorageKind switch
		{
			DripStorageKind.Armor => armorTypes[definition.ArrayIndex],
			DripStorageKind.Dye => dyeTypes[definition.ArrayIndex],
			DripStorageKind.HeldItem => heldItemType,
			_ => 0,
		};
	}

	public string GetSlotDisplayName(DripSlotId id)
	{
		int itemType = GetSlotItemType(id);
		if (itemType <= 0)
			return id == DripSlotId.HeldItem ? "Nothing" : "(Empty)";

		if (ContentSamples.ItemsByType.TryGetValue(itemType, out Item? sample) && sample != null && !sample.IsAir)
			return sample.Name;

		return $"Item {itemType}";
	}

	public void LoadVisualState(DripVisualStateData? state)
	{
		if (state == null)
			return;

		CopyArray(state.ArmorTypes, armorTypes);
		CopyArray(state.DyeTypes, dyeTypes);
		CopyArray(state.ColorSelections, colorSelections);
		Direction = state.Direction >= 0 ? 1 : -1;
		isMale = state.IsMale;
		HairStyle = WrapIndex(state.HairStyle, Math.Max(1, MaxHairStyles));
		heldItemType = Math.Max(0, state.HeldItemType);
		NpcTemplate = state.NpcTemplate;
		Zoom = MathHelper.Clamp(state.Zoom, 1.2f, 4.25f);
		Touch();
	}

	public void ResetToDefaults(DripNpcTemplateId templateId)
	{
		Array.Clear(armorTypes, 0, armorTypes.Length);
		Array.Clear(dyeTypes, 0, dyeTypes.Length);
		for (int index = 0; index < colorSelections.Length; index++)
			colorSelections[index] = DripAppearanceCatalog.GetDefaultIndex((DripColorSlot)index);

		heldItemType = 0;
		AnimationMode = DripAnimationMode.Idle;
		Direction = 1;
		isMale = true;
		HairStyle = 0;
		NpcTemplate = templateId;
		Zoom = 2.35f;
		Touch();
	}

	public void SetAnimationMode(DripAnimationMode mode)
	{
		if (AnimationMode == mode)
			return;

		AnimationMode = mode;
		Touch();
	}

	public void SetDirection(int direction)
	{
		int normalizedDirection = direction >= 0 ? 1 : -1;
		if (Direction == normalizedDirection)
			return;

		Direction = normalizedDirection;
		Touch();
	}

	public void SetNpcTemplate(DripNpcTemplateId templateId)
	{
		if (NpcTemplate == templateId)
			return;

		NpcTemplate = templateId;
		Touch();
	}

	public void CycleSex(int delta)
	{
		if (delta == 0)
			return;

		isMale = !isMale;
		Touch();
	}

	public void SetSlotItem(DripSlotId id, int itemType)
	{
		DripSlotDefinition definition = GetDefinition(id);
		int normalizedType = itemType > 0 ? itemType : 0;

		switch (definition.StorageKind)
		{
		case DripStorageKind.Armor:
			if (armorTypes[definition.ArrayIndex] == normalizedType)
				return;

			armorTypes[definition.ArrayIndex] = normalizedType;
			break;

		case DripStorageKind.Dye:
			if (dyeTypes[definition.ArrayIndex] == normalizedType)
				return;

			dyeTypes[definition.ArrayIndex] = normalizedType;
			break;

		case DripStorageKind.HeldItem:
			if (heldItemType == normalizedType)
				return;

			heldItemType = normalizedType;
			break;
		}

		Touch();
	}

	public void StepZoom(float delta)
	{
		float clampedZoom = MathHelper.Clamp(Zoom + delta, 1.2f, 4.25f);
		if (Math.Abs(clampedZoom - Zoom) < 0.001f)
			return;

		Zoom = clampedZoom;
		Touch();
	}

	private static void ApplyItemType(Item item, int itemType)
	{
		if (itemType <= 0)
		{
			item.TurnToAir();
			return;
		}

		item.SetDefaults(itemType);
		item.stack = 1;
	}

	private static void EnsureItem(Item[] items, int index)
	{
		items[index] ??= new Item();
	}

	private static int WrapIndex(int value, int count)
	{
		if (count <= 0)
			return 0;

		int wrapped = value % count;
		return wrapped < 0 ? wrapped + count : wrapped;
	}

	private static void CopyArray(int[]? source, int[] destination)
	{
		Array.Clear(destination, 0, destination.Length);
		if (source == null)
			return;

		Array.Copy(source, destination, Math.Min(source.Length, destination.Length));
	}

	private void Touch()
	{
		Version++;
	}
}
