using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using NPCForge.Core;
using NPCForge.Rendering;
using NPCForge.UI;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace NPCForge.Systems;

public sealed class NpcDripMenuSystem : ModSystem
{
	private const int RootMenuMode = 0;
	private const int EditorMenuMode = 888;
	private const string RootButtonText = "NPC Creator";
	private const string RootHintText = "Open the slot gallery, edit a package, and wire it into NPC setup.";
	private DripMenuState? editorState;
	private string rootHintText = RootHintText;
	private PlayerPreviewRenderer? previewRenderer;
	private DripEditorSession? session;

	public override void Load()
	{
		if (Main.dedServ)
			return;

		previewRenderer = new PlayerPreviewRenderer();
		session = new DripEditorSession();

		editorState = new DripMenuState(session, previewRenderer, () => CloseEditor());

		On_Main.UpdateMenu += HookUpdateMenu;
		On_Main.DrawMenu += HookDrawMenu;
	}

	public override void Unload()
	{
		if (Main.dedServ)
			return;

		On_Main.UpdateMenu -= HookUpdateMenu;
		On_Main.DrawMenu -= HookDrawMenu;

		try
		{
			var menuUi = Main.MenuUI;
			if (menuUi != null && menuUi.CurrentState == editorState)
				menuUi.SetState(null);
		}
		catch
		{
			// Terraria may already be tearing down menu state during unload.
		}

		try
		{
			previewRenderer?.Dispose();
		}
		catch
		{
			// Defensive unload: graphics resources may already be mid-shutdown.
		}

		previewRenderer = null;
		session = null;
		editorState = null;
	}

	private void CloseEditor()
	{
		var menuUi = Main.MenuUI;
		if (menuUi is not null && menuUi.CurrentState == editorState)
			menuUi.SetState(null);

		if (Main.gameMenu)
			Main.menuMode = RootMenuMode;
	}

	private static bool IsRootMenuPage()
	{
		return !Main.dedServ && Main.gameMenu && Main.menuMode == RootMenuMode;
	}

	private void HookDrawMenu(On_Main.orig_DrawMenu orig, Main self, GameTime gameTime)
	{
		orig(self, gameTime);

		if (!IsRootMenuPage())
			return;

		bool began = false;
		try
		{
			Main.spriteBatch.Begin(
				SpriteSortMode.Deferred,
				BlendState.AlphaBlend,
				SamplerState.LinearClamp,
				DepthStencilState.None,
				RasterizerState.CullCounterClockwise);
			began = true;

			DrawRootMenuEntry();

			Main.instance.DrawMouseOver();
			Main.DrawCursor(Vector2.Zero, false);
		}
		catch (Exception exception)
		{
			rootHintText = $"Menu draw failed: {exception.GetType().Name}. Check client.log.";
			NPCForge.Instance?.Logger.Error($"NPC Forge root menu draw failure: {exception}");
		}
		finally
		{
			if (began)
			{
				try
				{
					Main.spriteBatch.End();
				}
				catch
				{
					// Keep menu cleanup defensive so one bad draw doesn't poison the next frame.
				}
			}
		}
	}

	private void HookUpdateMenu(On_Main.orig_UpdateMenu orig)
	{
		bool isRootMenuPage = IsRootMenuPage();
		bool hoveringRootEntry = isRootMenuPage && GetRootEntryBounds().Contains(Main.mouseX, Main.mouseY);
		bool rootEntryClicked = hoveringRootEntry && Main.mouseLeft && Main.mouseLeftRelease;
		bool mouseLeftRelease = Main.mouseLeftRelease;

		if (hoveringRootEntry)
		{
			Main.mouseLeftRelease = false;
			Main.LocalPlayer.mouseInterface = true;
		}
		orig();

		if (hoveringRootEntry)
			Main.mouseLeftRelease = mouseLeftRelease;

		if (!IsRootMenuPage())
			return;

		if (rootEntryClicked)
			OpenEditor();
	}

	private void OpenEditor()
	{
		if (editorState == null || Main.MenuUI == null)
			return;

		rootHintText = RootHintText;
		Main.menuMode = EditorMenuMode;
		Main.clrInput();
		Main.MenuUI.SetState(editorState);
		editorState.RefreshAll();
		editorState.ShowGallery();
	}

	private static Rectangle GetRootEntryBounds()
	{
		Vector2 size = FontAssets.DeathText.Value.MeasureString(RootButtonText) * 0.42f;
		Vector2 center = new(Main.screenWidth * 0.5f, Main.screenHeight - 176f);
		return CreateCenteredBounds(center, size, 34f, 12f);
	}

	private Rectangle GetRootHintBounds()
	{
		Rectangle buttonBounds = GetRootEntryBounds();
		Vector2 size = FontAssets.MouseText.Value.MeasureString(rootHintText) * 0.75f;
		Vector2 center = new(buttonBounds.Center.X, buttonBounds.Bottom + 22f);
		return CreateCenteredBounds(center, size, 10f, 4f);
	}

	private static Rectangle CreateCenteredBounds(Vector2 center, Vector2 size, float horizontalPadding, float verticalPadding)
	{
		return new Rectangle(
			(int)MathF.Round(center.X - size.X * 0.5f - horizontalPadding),
			(int)MathF.Round(center.Y - size.Y * 0.5f - verticalPadding),
			(int)MathF.Round(size.X + horizontalPadding * 2f),
			(int)MathF.Round(size.Y + verticalPadding * 2f));
	}

	private static void DrawEditorPageBackground()
	{
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Main.spriteBatch.Draw(pixel, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), new Color(7, 10, 18));
	}

	private void DrawRootMenuEntry()
	{
		Rectangle buttonBounds = GetRootEntryBounds();
		Rectangle hintBounds = GetRootHintBounds();
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		bool hovering = buttonBounds.Contains(Main.mouseX, Main.mouseY);

		Color buttonBackground = hovering ? new Color(44, 70, 102) : new Color(28, 42, 64) * 0.92f;
		Color border = new Color(112, 162, 212);

		Main.spriteBatch.Draw(pixel, buttonBounds, buttonBackground);
		Main.spriteBatch.Draw(pixel, new Rectangle(buttonBounds.X, buttonBounds.Y, buttonBounds.Width, 2), border);
		Main.spriteBatch.Draw(pixel, new Rectangle(buttonBounds.X, buttonBounds.Bottom - 2, buttonBounds.Width, 2), border);
		Main.spriteBatch.Draw(pixel, new Rectangle(buttonBounds.X, buttonBounds.Y, 2, buttonBounds.Height), border);
		Main.spriteBatch.Draw(pixel, new Rectangle(buttonBounds.Right - 2, buttonBounds.Y, 2, buttonBounds.Height), border);

		Vector2 textSize = FontAssets.DeathText.Value.MeasureString(RootButtonText) * 0.42f;
		Vector2 textPosition = new Vector2(buttonBounds.Center.X, buttonBounds.Center.Y) - textSize * 0.5f;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.DeathText.Value, RootButtonText, textPosition, Color.White, 0f, Vector2.Zero, Vector2.One * 0.42f);

		Vector2 hintSize = FontAssets.MouseText.Value.MeasureString(rootHintText) * 0.75f;
		Vector2 hintPosition = new Vector2(hintBounds.Center.X, hintBounds.Center.Y) - hintSize * 0.5f;
		ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, rootHintText, hintPosition, Color.White, 0f, Vector2.Zero, Vector2.One * 0.75f);
	}

}
