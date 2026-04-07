using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using NPCForge.Rendering;
using Terraria;

namespace NPCForge.Exporting;

public readonly record struct DripExportResult(string FilePath, int FrameCount, int FrameWidth, int FrameHeight);

public sealed class SpriteExportService
{
	private const int SheetCaptureWidth = 192;
	private const int SheetCaptureHeight = 160;
	private const int HorizontalPadding = 6;
	private const int TopPadding = 6;
	private const int HeadCaptureSize = 96;
	private const int HeadOutputSize = 40;
	private const int HeadPadding = 4;

	private readonly PlayerPreviewRenderer renderer;

	public SpriteExportService(PlayerPreviewRenderer renderer)
	{
		this.renderer = renderer;
	}

	public DripExportResult Export(DripEditorSession session, DripNpcAttackStyle attackStyle)
	{
		string exportDirectory = NPCForgeDataPaths.ExportDirectory;
		Directory.CreateDirectory(exportDirectory);
		string fileName = $"npc-drip-{session.GetNpcTemplate().Slug}-{DateTime.Now:yyyyMMdd-HHmmss}.png";
		return ExportToFile(session, attackStyle, Path.Combine(exportDirectory, fileName));
	}

	public DripExportResult ExportToFile(DripEditorSession session, DripNpcAttackStyle attackStyle, string filePath)
	{
		if (Main.instance?.GraphicsDevice == null)
			throw new InvalidOperationException("The graphics device is not ready yet.");

		List<DripPreviewFrameRequest> frameRequests = BuildFrameRequests(session, attackStyle);
		var capturedFrames = new List<Color[]>(frameRequests.Count);
		int maxHorizontalExtent = DripNpcSheetCatalog.SheetFrameWidth / 2;
		int maxTopExtent = DripNpcSheetCatalog.SheetFrameHeight;
		int anchorX = SheetCaptureWidth / 2;
		int anchorY = SheetCaptureHeight;

		for (int frameIndex = 0; frameIndex < frameRequests.Count; frameIndex++)
		{
			Color[] pixels = renderer.CaptureSheetFramePixels(session, attackStyle, frameRequests[frameIndex], SheetCaptureWidth, SheetCaptureHeight);
			capturedFrames.Add(pixels);
		}

		RepairLeadingBlankFrame(capturedFrames);

		for (int frameIndex = 0; frameIndex < capturedFrames.Count; frameIndex++)
		{
			Color[] pixels = capturedFrames[frameIndex];
			Rectangle bounds = DripOpaqueBoundsHelper.FindPrimaryOpaqueBounds(pixels, SheetCaptureWidth, SheetCaptureHeight);
			if (bounds.Width <= 0 || bounds.Height <= 0)
				continue;

			int leftExtent = Math.Max(0, anchorX - bounds.Left);
			int rightExtent = Math.Max(0, bounds.Right - anchorX);
			int topExtent = Math.Max(0, anchorY - bounds.Top);
			maxHorizontalExtent = Math.Max(maxHorizontalExtent, Math.Max(leftExtent, rightExtent));
			maxTopExtent = Math.Max(maxTopExtent, topExtent);
		}

		int frameWidth = Math.Max(DripNpcSheetCatalog.SheetFrameWidth, maxHorizontalExtent * 2 + HorizontalPadding * 2);
		if ((frameWidth & 1) != 0)
			frameWidth++;

		int frameHeight = Math.Max(DripNpcSheetCatalog.SheetFrameHeight, maxTopExtent + TopPadding);
		frameWidth = Math.Min(frameWidth, SheetCaptureWidth);
		frameHeight = Math.Min(frameHeight, SheetCaptureHeight);

		var captureArea = new Rectangle(
			Math.Max(0, anchorX - frameWidth / 2),
			Math.Max(0, SheetCaptureHeight - frameHeight),
			frameWidth,
			frameHeight);
		Color[] spriteSheetPixels = new Color[frameWidth * frameHeight * frameRequests.Count];

		for (int frameIndex = 0; frameIndex < capturedFrames.Count; frameIndex++)
			CopyFrame(capturedFrames[frameIndex], spriteSheetPixels, frameIndex, SheetCaptureWidth, captureArea, frameWidth, frameHeight);

		string? exportDirectory = Path.GetDirectoryName(filePath);
		if (string.IsNullOrWhiteSpace(exportDirectory))
			throw new InvalidOperationException("A valid export path is required.");

		Directory.CreateDirectory(exportDirectory);

			SavePixelsAsPng(filePath, spriteSheetPixels, frameWidth, frameHeight * frameRequests.Count);

			return new DripExportResult(filePath, frameRequests.Count, frameWidth, frameHeight);
		}

	public void ExportTownHeadToFile(DripEditorSession session, DripNpcAttackStyle attackStyle, string filePath)
	{
		if (Main.instance?.GraphicsDevice == null)
			throw new InvalidOperationException("The graphics device is not ready yet.");

		DripPreviewFrameRequest request = new(DripAnimationMode.GuideSheet, session.Direction, 0);
		Color[] pixels = renderer.CaptureSheetFramePixels(session, attackStyle, request, HeadCaptureSize, HeadCaptureSize);
		Rectangle bodyBounds = DripOpaqueBoundsHelper.FindPrimaryOpaqueBounds(pixels, HeadCaptureSize, HeadCaptureSize);
		if (bodyBounds.Width <= 0 || bodyBounds.Height <= 0)
			throw new InvalidOperationException("Unable to capture a valid town NPC head render.");

		int headSearchHeight = Math.Clamp(bodyBounds.Height / 2 + 6, 18, 40);
		Rectangle headSearchArea = new(bodyBounds.X, bodyBounds.Y, bodyBounds.Width, Math.Min(headSearchHeight, HeadCaptureSize - bodyBounds.Y));
		Rectangle headBounds = FindOpaqueBoundsInArea(pixels, HeadCaptureSize, HeadCaptureSize, headSearchArea);
		if (headBounds.Width <= 0 || headBounds.Height <= 0)
			headBounds = headSearchArea;

		headBounds = ExpandBounds(headBounds, HeadPadding, HeadCaptureSize, HeadCaptureSize);
		int copyWidth = Math.Min(headBounds.Width, HeadOutputSize);
		int copyHeight = Math.Min(headBounds.Height, HeadOutputSize);
		int sourceX = headBounds.X + Math.Max(0, (headBounds.Width - copyWidth) / 2);
		int sourceY = headBounds.Y + Math.Max(0, (headBounds.Height - copyHeight) / 2);
		int destinationX = Math.Max(0, (HeadOutputSize - copyWidth) / 2);
		int destinationY = Math.Max(0, (HeadOutputSize - copyHeight) / 2);
		Color[] headPixels = new Color[HeadOutputSize * HeadOutputSize];

		for (int y = 0; y < copyHeight; y++)
		{
			int sourceIndex = (sourceY + y) * HeadCaptureSize + sourceX;
			int destinationIndex = (destinationY + y) * HeadOutputSize + destinationX;
			Array.Copy(pixels, sourceIndex, headPixels, destinationIndex, copyWidth);
		}

		SavePixelsAsPng(filePath, headPixels, HeadOutputSize, HeadOutputSize);
	}

	private static List<DripPreviewFrameRequest> BuildFrameRequests(DripEditorSession session, DripNpcAttackStyle attackStyle)
	{
		int frameCount = DripNpcSheetCatalog.GetFrameCount(session.NpcTemplate, attackStyle);
		var frames = new List<DripPreviewFrameRequest>(frameCount);
		for (int step = 0; step < frameCount; step++)
			frames.Add(new DripPreviewFrameRequest(DripAnimationMode.GuideSheet, session.Direction, step));

		return frames;
	}

	private static void CopyFrame(Color[] sourcePixels, Color[] destinationPixels, int frameIndex, int sourceWidth, Rectangle captureArea, int frameWidth, int frameHeight)
	{
		for (int y = 0; y < frameHeight; y++)
		{
			int sourceIndex = (captureArea.Y + y) * sourceWidth + captureArea.X;
			int destinationIndex = (frameIndex * frameHeight + y) * frameWidth;
			Array.Copy(sourcePixels, sourceIndex, destinationPixels, destinationIndex, frameWidth);
		}
	}

	private static void RepairLeadingBlankFrame(List<Color[]> frames)
	{
		if (frames.Count < 2 || !IsNearlyBlank(frames[0]))
			return;

		for (int index = 1; index < frames.Count; index++)
		{
			if (IsNearlyBlank(frames[index]))
				continue;

			Array.Copy(frames[index], frames[0], frames[index].Length);
			return;
		}
	}

	private static bool IsNearlyBlank(Color[] pixels)
	{
		int opaquePixels = 0;
		for (int index = 0; index < pixels.Length; index++)
		{
			if (pixels[index].A <= 10)
				continue;

			opaquePixels++;
			if (opaquePixels > 48)
				return false;
		}

		return true;
	}

	private static Rectangle FindOpaqueBoundsInArea(Color[] pixels, int width, int height, Rectangle area)
	{
		int left = Math.Clamp(area.Left, 0, width);
		int top = Math.Clamp(area.Top, 0, height);
		int right = Math.Clamp(area.Right, 0, width);
		int bottom = Math.Clamp(area.Bottom, 0, height);
		int minX = int.MaxValue;
		int minY = int.MaxValue;
		int maxX = -1;
		int maxY = -1;

		for (int y = top; y < bottom; y++)
		{
			for (int x = left; x < right; x++)
			{
				if (pixels[y * width + x].A <= 10)
					continue;

				if (x < minX)
					minX = x;
				if (y < minY)
					minY = y;
				if (x > maxX)
					maxX = x;
				if (y > maxY)
					maxY = y;
			}
		}

		return maxX < minX || maxY < minY
			? Rectangle.Empty
			: new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
	}

	private static Rectangle ExpandBounds(Rectangle bounds, int padding, int width, int height)
	{
		int left = Math.Max(0, bounds.Left - padding);
		int top = Math.Max(0, bounds.Top - padding);
		int right = Math.Min(width, bounds.Right + padding);
		int bottom = Math.Min(height, bounds.Bottom + padding);
		return new Rectangle(left, top, Math.Max(1, right - left), Math.Max(1, bottom - top));
	}

	private static void SavePixelsAsPng(string filePath, Color[] pixels, int width, int height)
	{
		string? exportDirectory = Path.GetDirectoryName(filePath);
		if (string.IsNullOrWhiteSpace(exportDirectory))
			throw new InvalidOperationException("A valid export path is required.");

		Directory.CreateDirectory(exportDirectory);
		using var texture = new Texture2D(Main.instance.GraphicsDevice, width, height);
		texture.SetData(pixels);
		using FileStream fileStream = File.Create(filePath);
		texture.SaveAsPng(fileStream, width, height);
	}

}
