using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NPCForge.Rendering;

internal static class DripOpaqueBoundsHelper
{
	private readonly record struct Component(Rectangle Bounds, int PixelCount);

	public static Rectangle FindPrimaryOpaqueBounds(Color[] pixels, int width, int height)
	{
		if (pixels.Length == 0 || width <= 0 || height <= 0)
			return Rectangle.Empty;

		var visited = new bool[pixels.Length];
		var components = new List<Component>(8);

		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				int startIndex = y * width + x;
				if (visited[startIndex] || pixels[startIndex].A <= 0)
					continue;

				components.Add(FloodComponent(pixels, visited, width, height, x, y));
			}
		}

		if (components.Count == 0)
			return Rectangle.Empty;

		Component anchor = components[0];
		for (int index = 1; index < components.Count; index++)
		{
			if (components[index].PixelCount > anchor.PixelCount)
				anchor = components[index];
		}

		Rectangle union = anchor.Bounds;
		bool changed;
		do
		{
			changed = false;
			Rectangle expandedUnion = Expand(union, 20);
			for (int index = 0; index < components.Count; index++)
			{
				Component component = components[index];
				if (component.Bounds == anchor.Bounds)
					continue;

				if (!expandedUnion.Intersects(component.Bounds))
					continue;

				Rectangle merged = Rectangle.Union(union, component.Bounds);
				if (merged != union)
				{
					union = merged;
					changed = true;
				}
			}
		}
		while (changed);

		return union;
	}

	private static Component FloodComponent(Color[] pixels, bool[] visited, int width, int height, int startX, int startY)
	{
		var queue = new Queue<Point>();
		queue.Enqueue(new Point(startX, startY));
		visited[startY * width + startX] = true;

		int minX = startX;
		int minY = startY;
		int maxX = startX;
		int maxY = startY;
		int pixelCount = 0;

		while (queue.Count > 0)
		{
			Point point = queue.Dequeue();
			pixelCount++;

			if (point.X < minX)
				minX = point.X;
			if (point.X > maxX)
				maxX = point.X;
			if (point.Y < minY)
				minY = point.Y;
			if (point.Y > maxY)
				maxY = point.Y;

			for (int offsetY = -1; offsetY <= 1; offsetY++)
			{
				for (int offsetX = -1; offsetX <= 1; offsetX++)
				{
					if (offsetX == 0 && offsetY == 0)
						continue;

					int nextX = point.X + offsetX;
					int nextY = point.Y + offsetY;
					if (nextX < 0 || nextY < 0 || nextX >= width || nextY >= height)
						continue;

					int nextIndex = nextY * width + nextX;
					if (visited[nextIndex] || pixels[nextIndex].A <= 0)
						continue;

					visited[nextIndex] = true;
					queue.Enqueue(new Point(nextX, nextY));
				}
			}
		}

		return new Component(new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1), pixelCount);
	}

	private static Rectangle Expand(Rectangle bounds, int amount)
	{
		return new Rectangle(
			bounds.X - amount,
			bounds.Y - amount,
			bounds.Width + amount * 2,
			bounds.Height + amount * 2);
	}
}
