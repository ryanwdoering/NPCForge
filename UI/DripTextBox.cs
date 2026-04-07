using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class DripTextBox : UIElement
{
	private string placeholderText;
	private readonly string hoverText;
	private string currentText = string.Empty;

	public DripTextBox(string placeholderText, string hoverText)
	{
		this.placeholderText = placeholderText;
		this.hoverText = hoverText;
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

	public void SetPlaceholderText(string text)
	{
		placeholderText = text ?? string.Empty;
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

		if (IsMouseHovering && !string.IsNullOrWhiteSpace(hoverText))
			Main.instance.MouseText(hoverText);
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
