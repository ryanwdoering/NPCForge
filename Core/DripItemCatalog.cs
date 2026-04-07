using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NPCForge.Core;

public readonly record struct DripItemEntry(int Type, string Name, string SourceMod, string SearchText);

public static class DripItemCatalog
{
	private static readonly Dictionary<DripBrowserCategory, List<DripItemEntry>> ItemsByCategory = new();
	private static readonly Dictionary<int, DripItemEntry> AllEntriesByType = new();
	private static readonly List<DripItemEntry> AllEntries = new();
	private static bool built;

	public static IReadOnlyList<DripItemEntry> GetEntries(DripBrowserCategory category)
	{
		EnsureBuilt();
		return ItemsByCategory[category];
	}

	public static List<DripItemEntry> SearchEntries(DripBrowserCategory category, string? query)
	{
		EnsureBuilt();
		List<DripItemEntry> source = ItemsByCategory[category];
		if (string.IsNullOrWhiteSpace(query))
			return new List<DripItemEntry>(source);

		string normalizedQuery = NormalizeQuery(query);
		bool hasNumericLookup = TryParseItemId(normalizedQuery, out int itemId);
		string[] terms = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var matches = new List<DripItemEntry>(source.Count);

		for (int index = 0; index < source.Count; index++)
		{
			DripItemEntry entry = source[index];
			if (hasNumericLookup)
			{
				if (entry.Type == itemId)
					matches.Add(entry);

				continue;
			}

			if (MatchesTerms(entry.SearchText, terms))
				matches.Add(entry);
		}

		return matches;
	}

	public static IReadOnlyList<DripItemEntry> GetAllEntries()
	{
		EnsureBuilt();
		return AllEntries;
	}

	public static DripItemEntry? GetAllEntry(int itemType)
	{
		EnsureBuilt();
		return AllEntriesByType.TryGetValue(itemType, out DripItemEntry entry) ? entry : null;
	}

	public static List<DripItemEntry> SearchAllEntries(string? query)
	{
		EnsureBuilt();
		if (string.IsNullOrWhiteSpace(query))
			return new List<DripItemEntry>(AllEntries);

		string normalizedQuery = NormalizeQuery(query);
		bool hasNumericLookup = TryParseItemId(normalizedQuery, out int itemId);
		string[] terms = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var matches = new List<DripItemEntry>(AllEntries.Count);

		for (int index = 0; index < AllEntries.Count; index++)
		{
			DripItemEntry entry = AllEntries[index];
			if (hasNumericLookup)
			{
				if (entry.Type == itemId)
					matches.Add(entry);

				continue;
			}

			if (MatchesTerms(entry.SearchText, terms))
				matches.Add(entry);
		}

		return matches;
	}

	public static void ClearCache()
	{
		ItemsByCategory.Clear();
		AllEntriesByType.Clear();
		AllEntries.Clear();
		built = false;
	}

	private static void EnsureBuilt()
	{
		if (built)
			return;

		ItemsByCategory.Clear();
		AllEntriesByType.Clear();
		AllEntries.Clear();

		foreach (DripBrowserCategory category in Enum.GetValues<DripBrowserCategory>())
			ItemsByCategory[category] = new List<DripItemEntry>();

		for (int type = 1; type < ItemLoader.ItemCount; type++)
		{
			if (!TryCreateSample(type, out Item? sample) || sample == null || sample.IsAir)
				continue;

			DripItemEntry entry = CreateEntry(type, sample);
			AllEntriesByType[type] = entry;
			AllEntries.Add(entry);

			if (sample.headSlot >= 0)
				ItemsByCategory[DripBrowserCategory.Head].Add(entry);

			if (sample.bodySlot >= 0)
				ItemsByCategory[DripBrowserCategory.Body].Add(entry);

			if (sample.legSlot >= 0)
				ItemsByCategory[DripBrowserCategory.Legs].Add(entry);

			if (sample.accessory)
				ItemsByCategory[DripBrowserCategory.Accessory].Add(entry);

			if (sample.dye > 0)
				ItemsByCategory[DripBrowserCategory.Dye].Add(entry);

			if (IsHeldItemCandidate(sample))
				ItemsByCategory[DripBrowserCategory.HeldItem].Add(entry);
		}

		foreach ((DripBrowserCategory _, List<DripItemEntry> entries) in ItemsByCategory)
			entries.Sort(static (left, right) =>
			{
				int nameComparison = string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase);
				return nameComparison != 0 ? nameComparison : left.Type.CompareTo(right.Type);
			});

		AllEntries.Sort(static (left, right) =>
		{
			int nameComparison = string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase);
			return nameComparison != 0 ? nameComparison : left.Type.CompareTo(right.Type);
		});

		built = true;
	}

	private static DripItemEntry CreateEntry(int type, Item sample)
	{
		string name = string.IsNullOrWhiteSpace(sample.Name) ? $"Item {type}" : sample.Name;
		string sourceMod = sample.ModItem?.Mod.Name ?? "Terraria";
		string searchText = NormalizeQuery($"{name} {sourceMod} {type}");
		return new DripItemEntry(type, name, sourceMod, searchText);
	}

	private static bool MatchesTerms(string haystack, string[] terms)
	{
		for (int index = 0; index < terms.Length; index++)
		{
			if (!haystack.Contains(terms[index], StringComparison.Ordinal))
				return false;
		}

		return true;
	}

	private static string NormalizeQuery(string query)
	{
		return query.Trim().ToLowerInvariant();
	}

	private static bool TryCreateSample(int type, out Item? sample)
	{
		if (ContentSamples.ItemsByType.TryGetValue(type, out Item? cachedSample) && cachedSample != null && !cachedSample.IsAir)
		{
			sample = cachedSample;
			return true;
		}

		try
		{
			sample = new Item();
			sample.SetDefaults(type);
			return !sample.IsAir;
		}
		catch
		{
			sample = null;
			return false;
		}
	}

	private static bool TryParseItemId(string query, out int itemId)
	{
		string text = query;
		if (text.StartsWith("id:", StringComparison.Ordinal))
			text = text[3..].Trim();
		else if (text.StartsWith('#'))
			text = text[1..].Trim();

		return int.TryParse(text, out itemId) && itemId > 0;
	}

	private static bool IsHeldItemCandidate(Item item)
	{
		if (item.IsAir)
			return false;

		return item.useStyle > ItemUseStyleID.None
			|| item.holdStyle > 0
			|| item.fishingPole > 0
			|| item.shoot > ProjectileID.None
			|| Item.staff[item.type];
	}
}
