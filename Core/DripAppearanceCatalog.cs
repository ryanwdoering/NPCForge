using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace NPCForge.Core;

public static class DripAppearanceCatalog
{
	private static readonly DripColorOption[] HairColors =
	[
		new("Brown", new Color(101, 69, 46)),
		new("Black", new Color(34, 31, 40)),
		new("Blonde", new Color(228, 198, 115)),
		new("White", new Color(240, 240, 240)),
		new("Silver", new Color(173, 182, 196)),
		new("Red", new Color(178, 57, 52)),
		new("Blue", new Color(69, 110, 194)),
		new("Green", new Color(73, 154, 98)),
		new("Pink", new Color(220, 110, 161)),
	];

	private static readonly DripColorOption[] EyeColors =
	[
		new("Blue", new Color(55, 105, 181)),
		new("Green", new Color(70, 141, 79)),
		new("Brown", new Color(105, 72, 52)),
		new("Amber", new Color(173, 117, 48)),
		new("Gray", new Color(120, 132, 148)),
		new("Violet", new Color(126, 96, 166)),
	];

	private static readonly DripColorOption[] SkinColors =
	[
		new("Fair", new Color(255, 218, 196)),
		new("Warm", new Color(233, 186, 150)),
		new("Tan", new Color(204, 150, 111)),
		new("Bronze", new Color(159, 110, 73)),
		new("Deep", new Color(109, 73, 53)),
	];

	private static readonly DripColorOption[] ShirtColors =
	[
		new("Blue", new Color(69, 110, 194)),
		new("Red", new Color(166, 70, 64)),
		new("Green", new Color(66, 138, 92)),
		new("Gold", new Color(185, 145, 67)),
		new("Purple", new Color(114, 85, 168)),
		new("Charcoal", new Color(58, 64, 78)),
		new("White", new Color(236, 236, 236)),
	];

	private static readonly DripColorOption[] UndershirtColors =
	[
		new("Cream", new Color(225, 214, 184)),
		new("Gray", new Color(141, 148, 160)),
		new("Black", new Color(42, 44, 52)),
		new("Blue", new Color(100, 124, 182)),
		new("Red", new Color(168, 92, 87)),
	];

	private static readonly DripColorOption[] PantsColors =
	[
		new("Brown", new Color(97, 67, 50)),
		new("Navy", new Color(52, 74, 122)),
		new("Black", new Color(39, 42, 50)),
		new("Green", new Color(63, 108, 76)),
		new("White", new Color(222, 222, 228)),
	];

	private static readonly DripColorOption[] ShoeColors =
	[
		new("Leather", new Color(77, 49, 34)),
		new("Black", new Color(24, 25, 29)),
		new("Gray", new Color(109, 110, 118)),
		new("White", new Color(222, 222, 222)),
		new("Blue", new Color(68, 92, 146)),
	];

	public static IReadOnlyList<DripColorOption> GetOptions(DripColorSlot slot)
	{
		return slot switch
		{
			DripColorSlot.Hair => HairColors,
			DripColorSlot.Eyes => EyeColors,
			DripColorSlot.Skin => SkinColors,
			DripColorSlot.Shirt => ShirtColors,
			DripColorSlot.Undershirt => UndershirtColors,
			DripColorSlot.Pants => PantsColors,
			DripColorSlot.Shoes => ShoeColors,
			_ => HairColors,
		};
	}

	public static int GetDefaultIndex(DripColorSlot slot)
	{
		return slot switch
		{
			DripColorSlot.Hair => 0,
			DripColorSlot.Eyes => 0,
			DripColorSlot.Skin => 1,
			DripColorSlot.Shirt => 0,
			DripColorSlot.Undershirt => 0,
			DripColorSlot.Pants => 1,
			DripColorSlot.Shoes => 0,
			_ => 0,
		};
	}
}
