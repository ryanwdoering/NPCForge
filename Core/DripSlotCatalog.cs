using System.Collections.Generic;

namespace NPCForge.Core;

public static class DripSlotCatalog
{
	public const int AccessorySlotCount = 7;

	private static readonly DripSlotDefinition[] DefinitionsInternal =
	[
		new(DripSlotId.Head, "Head", DripBrowserCategory.Head, DripStorageKind.Armor, 0),
		new(DripSlotId.Body, "Body", DripBrowserCategory.Body, DripStorageKind.Armor, 1),
		new(DripSlotId.Legs, "Legs", DripBrowserCategory.Legs, DripStorageKind.Armor, 2),
		new(DripSlotId.Accessory1, "Accessory 1", DripBrowserCategory.Accessory, DripStorageKind.Armor, 3),
		new(DripSlotId.Accessory2, "Accessory 2", DripBrowserCategory.Accessory, DripStorageKind.Armor, 4),
		new(DripSlotId.Accessory3, "Accessory 3", DripBrowserCategory.Accessory, DripStorageKind.Armor, 5),
		new(DripSlotId.Accessory4, "Accessory 4", DripBrowserCategory.Accessory, DripStorageKind.Armor, 6),
		new(DripSlotId.Accessory5, "Accessory 5", DripBrowserCategory.Accessory, DripStorageKind.Armor, 7),
		new(DripSlotId.Accessory6, "Accessory 6", DripBrowserCategory.Accessory, DripStorageKind.Armor, 8),
		new(DripSlotId.Accessory7, "Accessory 7", DripBrowserCategory.Accessory, DripStorageKind.Armor, 9),
		new(DripSlotId.VanityHead, "Vanity Head", DripBrowserCategory.Head, DripStorageKind.Armor, 10),
		new(DripSlotId.VanityBody, "Vanity Body", DripBrowserCategory.Body, DripStorageKind.Armor, 11),
		new(DripSlotId.VanityLegs, "Vanity Legs", DripBrowserCategory.Legs, DripStorageKind.Armor, 12),
		new(DripSlotId.VanityAccessory1, "Vanity Accessory 1", DripBrowserCategory.Accessory, DripStorageKind.Armor, 13),
		new(DripSlotId.VanityAccessory2, "Vanity Accessory 2", DripBrowserCategory.Accessory, DripStorageKind.Armor, 14),
		new(DripSlotId.VanityAccessory3, "Vanity Accessory 3", DripBrowserCategory.Accessory, DripStorageKind.Armor, 15),
		new(DripSlotId.VanityAccessory4, "Vanity Accessory 4", DripBrowserCategory.Accessory, DripStorageKind.Armor, 16),
		new(DripSlotId.VanityAccessory5, "Vanity Accessory 5", DripBrowserCategory.Accessory, DripStorageKind.Armor, 17),
		new(DripSlotId.VanityAccessory6, "Vanity Accessory 6", DripBrowserCategory.Accessory, DripStorageKind.Armor, 18),
		new(DripSlotId.VanityAccessory7, "Vanity Accessory 7", DripBrowserCategory.Accessory, DripStorageKind.Armor, 19),
		new(DripSlotId.HeadDye, "Head Dye", DripBrowserCategory.Dye, DripStorageKind.Dye, 0),
		new(DripSlotId.BodyDye, "Body Dye", DripBrowserCategory.Dye, DripStorageKind.Dye, 1),
		new(DripSlotId.LegsDye, "Legs Dye", DripBrowserCategory.Dye, DripStorageKind.Dye, 2),
		new(DripSlotId.AccessoryDye1, "Accessory Dye 1", DripBrowserCategory.Dye, DripStorageKind.Dye, 3),
		new(DripSlotId.AccessoryDye2, "Accessory Dye 2", DripBrowserCategory.Dye, DripStorageKind.Dye, 4),
		new(DripSlotId.AccessoryDye3, "Accessory Dye 3", DripBrowserCategory.Dye, DripStorageKind.Dye, 5),
		new(DripSlotId.AccessoryDye4, "Accessory Dye 4", DripBrowserCategory.Dye, DripStorageKind.Dye, 6),
		new(DripSlotId.AccessoryDye5, "Accessory Dye 5", DripBrowserCategory.Dye, DripStorageKind.Dye, 7),
		new(DripSlotId.AccessoryDye6, "Accessory Dye 6", DripBrowserCategory.Dye, DripStorageKind.Dye, 8),
		new(DripSlotId.AccessoryDye7, "Accessory Dye 7", DripBrowserCategory.Dye, DripStorageKind.Dye, 9),
		new(DripSlotId.HeldItem, "Held Item", DripBrowserCategory.HeldItem, DripStorageKind.HeldItem, 0),
	];

	private static readonly Dictionary<DripSlotId, DripSlotDefinition> DefinitionLookup = BuildLookup();

	public static IReadOnlyList<DripSlotDefinition> Definitions => DefinitionsInternal;

	public static DripSlotDefinition GetDefinition(DripSlotId id)
	{
		return DefinitionLookup[id];
	}

	private static Dictionary<DripSlotId, DripSlotDefinition> BuildLookup()
	{
		var lookup = new Dictionary<DripSlotId, DripSlotDefinition>(DefinitionsInternal.Length);

		for (int index = 0; index < DefinitionsInternal.Length; index++)
			lookup[DefinitionsInternal[index].Id] = DefinitionsInternal[index];

		return lookup;
	}
}
