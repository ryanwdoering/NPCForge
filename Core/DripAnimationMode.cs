using Microsoft.Xna.Framework;

namespace NPCForge.Core;

public enum DripAnimationMode
{
	Idle,
	Walk,
	Jump,
	GuideSheet,
}

public enum DripBrowserCategory
{
	Head,
	Body,
	Legs,
	Accessory,
	Dye,
	HeldItem,
}

public enum DripColorSlot
{
	Hair,
	Eyes,
	Skin,
	Shirt,
	Undershirt,
	Pants,
	Shoes,
}

public enum DripStorageKind
{
	Armor,
	Dye,
	HeldItem,
}

public enum DripSlotId
{
	Head,
	Body,
	Legs,
	Accessory1,
	Accessory2,
	Accessory3,
	Accessory4,
	Accessory5,
	Accessory6,
	Accessory7,
	VanityHead,
	VanityBody,
	VanityLegs,
	VanityAccessory1,
	VanityAccessory2,
	VanityAccessory3,
	VanityAccessory4,
	VanityAccessory5,
	VanityAccessory6,
	VanityAccessory7,
	HeadDye,
	BodyDye,
	LegsDye,
	AccessoryDye1,
	AccessoryDye2,
	AccessoryDye3,
	AccessoryDye4,
	AccessoryDye5,
	AccessoryDye6,
	AccessoryDye7,
	HeldItem,
}

public readonly record struct DripColorOption(string Name, Color Value);

public readonly record struct DripSlotDefinition(
	DripSlotId Id,
	string Label,
	DripBrowserCategory Category,
	DripStorageKind StorageKind,
	int ArrayIndex
);
