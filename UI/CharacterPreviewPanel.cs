using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.Rendering;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace NPCForge.UI;

internal sealed class CharacterPreviewPanel : UIPanel
{
	private readonly Action exportAction;
	private readonly Func<DripNpcAttackStyle> attackStyleProvider;
	private readonly PlayerPreviewRenderer previewRenderer;
	private readonly DripEditorSession session;
	private Action? openGalleryAction;
	private Action? openSetupAction;
	private UIText detailsText = null!;
	private UIText statusText = null!;

	public CharacterPreviewPanel(DripEditorSession session, PlayerPreviewRenderer previewRenderer, Func<DripNpcAttackStyle> attackStyleProvider, Action exportAction)
	{
		this.session = session;
		this.previewRenderer = previewRenderer;
		this.attackStyleProvider = attackStyleProvider;
		this.exportAction = exportAction;
	}

	public void SetOpenSetupAction(Action action)
	{
		openSetupAction = action;
	}

	public void SetOpenGalleryAction(Action action)
	{
		openGalleryAction = action;
	}

	public override void OnInitialize()
	{
		BackgroundColor = new Color(23, 28, 37) * 0.96f;
		BorderColor = new Color(78, 104, 138);

		var title = new UIText("Character Preview", 0.82f, true);
		title.Left.Set(16f, 0f);
		title.Top.Set(14f, 0f);
		Append(title);

		detailsText = new UIText(string.Empty, 0.66f);
		detailsText.Left.Set(18f, 0f);
		detailsText.Top.Set(42f, 0f);
		detailsText.Width.Set(-36f, 1f);
		Append(detailsText);

		Append(CreateButtonRow(
			74f,
			("Face Left", () => session.SetDirection(-1)),
			("Face Right", () => session.SetDirection(1)),
			("Idle", () => session.SetAnimationMode(DripAnimationMode.Idle)),
			("Walk", () => session.SetAnimationMode(DripAnimationMode.Walk))));

		Append(CreateButtonRow(
			118f,
			("Jump", () => session.SetAnimationMode(DripAnimationMode.Jump)),
			("Sheet", () => session.SetAnimationMode(DripAnimationMode.GuideSheet)),
			("Zoom -", () => session.StepZoom(-0.2f)),
			("Zoom +", () => session.StepZoom(0.2f))));

		Append(CreateButtonRow(
			162f,
			("Back to Gallery", () => openGalleryAction?.Invoke()),
			("NPC Setup", () => openSetupAction?.Invoke()),
			("Export Sheet", exportAction)));

		statusText = new UIText("Export builds the selected NPC-style transparent vertical sprite sheet.", 0.5f, false);
		statusText.Left.Set(18f, 0f);
		statusText.Top.Set(-42f, 1f);
		statusText.Width.Set(-36f, 1f);
		Append(statusText);
	}

	public override void Update(GameTime gameTime)
	{
		base.Update(gameTime);

		if (detailsText == null)
			return;

		Rectangle previewArea = GetPreviewArea();
		DripNpcAttackStyle attackStyle = attackStyleProvider();
		previewRenderer.UpdatePreview(session, attackStyle, previewArea.Width, previewArea.Height, gameTime.TotalGameTime.TotalSeconds);
		detailsText.SetText($"Facing: {(session.Direction == 1 ? "Right" : "Left")} | Preview: {GetAnimationLabel(session.AnimationMode)} | Sheet: {session.GetNpcTemplate().Label} | Attack: {GetAttackLabel(attackStyle)} | Zoom: {session.Zoom:0.0}x");
	}

	public void SetStatus(string message, Color color)
	{
		if (statusText == null)
			return;

		statusText.SetText(Truncate(message, 88));
		statusText.TextColor = color;
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		base.DrawSelf(spriteBatch);

		if (detailsText == null)
			return;

		Rectangle previewArea = GetPreviewArea();
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Color backgroundColor = new Color(16, 19, 27, 210);
		Color guidelineColor = new Color(90, 117, 160, 80);

		spriteBatch.Draw(pixel, previewArea, backgroundColor);

		Rectangle centerLineVertical = new Rectangle(previewArea.Center.X, previewArea.Y + 12, 1, previewArea.Height - 24);
		Rectangle centerLineHorizontal = new Rectangle(previewArea.X + 12, previewArea.Center.Y, previewArea.Width - 24, 1);
		spriteBatch.Draw(pixel, centerLineVertical, guidelineColor);
		spriteBatch.Draw(pixel, centerLineHorizontal, guidelineColor);

		if (previewRenderer.PreviewTexture != null)
		{
			Rectangle sourceBounds = previewRenderer.PreviewOpaqueBounds;
			if (sourceBounds.Width <= 0 || sourceBounds.Height <= 0)
				sourceBounds = new Rectangle(0, 0, previewRenderer.PreviewTexture.Width, previewRenderer.PreviewTexture.Height);

			float scale = MathF.Min(
				(previewArea.Width - 24f) / sourceBounds.Width,
				(previewArea.Height - 24f) / sourceBounds.Height);
			scale = MathF.Min(scale, 1f);

			int destinationWidth = Math.Max(1, (int)MathF.Round(sourceBounds.Width * scale));
			int destinationHeight = Math.Max(1, (int)MathF.Round(sourceBounds.Height * scale));
			var destination = new Rectangle(
				previewArea.Center.X - destinationWidth / 2,
				previewArea.Center.Y - destinationHeight / 2,
				destinationWidth,
				destinationHeight);

			spriteBatch.Draw(previewRenderer.PreviewTexture, destination, sourceBounds, Color.White);
		}
	}

	private UIElement CreateButtonRow(float top, params (string Label, Action OnClick)[] buttons)
	{
		var row = new UIElement();
		row.Left.Set(18f, 0f);
		row.Top.Set(top, 0f);
		row.Width.Set(-36f, 1f);
		row.Height.Set(34f, 0f);

		const float gap = 6f;
		float widthPercent = 1f / buttons.Length;
		for (int index = 0; index < buttons.Length; index++)
		{
			UITextPanel<string> button = CreateButton(buttons[index].Label, buttons[index].OnClick);
			button.Left.Set(gap * index, widthPercent * index);
			button.Width.Set(-(gap * (buttons.Length - 1)), widthPercent);
			row.Append(button);
		}

		return row;
	}

	private UIElement CreateCenteredButton(string text, float top, float width, Action onClick)
	{
		var row = new UIElement();
		row.Left.Set(18f, 0f);
		row.Top.Set(top, 0f);
		row.Width.Set(-36f, 1f);
		row.Height.Set(34f, 0f);

		UITextPanel<string> button = CreateButton(text, onClick);
		button.Left.Set(-width * 0.5f, 0.5f);
		button.Width.Set(width, 0f);
		row.Append(button);
		return row;
	}

	private UITextPanel<string> CreateButton(string text, Action onClick)
	{
		var button = new UITextPanel<string>(text, 0.62f, false)
		{
			BackgroundColor = new Color(46, 62, 87) * 0.9f,
			BorderColor = new Color(116, 150, 195),
		};

		button.Top.Set(0f, 0f);
		button.Height.Set(34f, 0f);
		button.OnLeftClick += (_, _) => onClick();
		return button;
	}

	private Rectangle GetPreviewArea()
	{
		CalculatedStyle dimensions = GetInnerDimensions();
		int x = (int)dimensions.X + 16;
		int y = (int)dimensions.Y + 208;
		int width = Math.Max(64, (int)dimensions.Width - 32);
		int height = Math.Max(64, (int)dimensions.Height - 256);
		return new Rectangle(x, y, width, height);
	}

	private static string GetAnimationLabel(DripAnimationMode mode)
	{
		return mode switch
		{
			DripAnimationMode.GuideSheet => "Sheet",
			_ => mode.ToString(),
		};
	}

	private static string GetAttackLabel(DripNpcAttackStyle style)
	{
		return style switch
		{
			DripNpcAttackStyle.Throw => "Throw",
			DripNpcAttackStyle.Shoot => "Shoot",
			DripNpcAttackStyle.Magic => "Magic",
			DripNpcAttackStyle.Swing => "Swing",
			_ => "None",
		};
	}

	private static string Truncate(string text, int maxLength)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
			return text;

		return text[..Math.Max(1, maxLength - 3)] + "...";
	}
}
