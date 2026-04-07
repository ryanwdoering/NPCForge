using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Terraria.Audio;
using Terraria.ID;

namespace NPCForge.Core;

public readonly record struct DripSoundEntry(string Key, string Label, string SearchText, SoundStyle Style);

public static class DripSoundCatalog
{
	private static readonly Dictionary<string, DripSoundEntry> EntriesByKey = new(StringComparer.Ordinal);
	private static readonly List<DripSoundEntry> OrderedEntries = new();
	private static bool built;

	public static IReadOnlyList<DripSoundEntry> GetEntries()
	{
		EnsureBuilt();
		return OrderedEntries;
	}

	public static DripSoundEntry? GetEntry(string? key)
	{
		EnsureBuilt();
		if (string.IsNullOrWhiteSpace(key))
			return null;

		return EntriesByKey.TryGetValue(key, out DripSoundEntry entry) ? entry : null;
	}

	public static SoundStyle? GetSoundStyle(string? key)
	{
		return GetEntry(key)?.Style;
	}

	public static List<DripSoundEntry> Search(string? query)
	{
		EnsureBuilt();
		if (string.IsNullOrWhiteSpace(query))
			return new List<DripSoundEntry>(OrderedEntries);

		string normalizedQuery = NormalizeQuery(query);
		string[] terms = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var matches = new List<DripSoundEntry>(OrderedEntries.Count);

		for (int index = 0; index < OrderedEntries.Count; index++)
		{
			DripSoundEntry entry = OrderedEntries[index];
			bool allMatch = true;
			for (int termIndex = 0; termIndex < terms.Length; termIndex++)
			{
				if (!entry.SearchText.Contains(terms[termIndex], StringComparison.Ordinal))
				{
					allMatch = false;
					break;
				}
			}

			if (allMatch)
				matches.Add(entry);
		}

		return matches;
	}

	public static void ClearCache()
	{
		EntriesByKey.Clear();
		OrderedEntries.Clear();
		built = false;
	}

	private static void EnsureBuilt()
	{
		if (built)
			return;

		EntriesByKey.Clear();
		OrderedEntries.Clear();

		FieldInfo[] fields = typeof(SoundID).GetFields(BindingFlags.Public | BindingFlags.Static);
		for (int index = 0; index < fields.Length; index++)
		{
			FieldInfo field = fields[index];
			if (!typeof(SoundStyle).IsAssignableFrom(field.FieldType))
				continue;

			if (field.GetValue(null) is not SoundStyle style)
				continue;

			string key = field.Name;
			string label = Humanize(key);
			string searchText = NormalizeQuery($"{key} {label}");
			var entry = new DripSoundEntry(key, label, searchText, style);
			EntriesByKey[key] = entry;
			OrderedEntries.Add(entry);
		}

		OrderedEntries.Sort((left, right) => string.Compare(left.Label, right.Label, StringComparison.OrdinalIgnoreCase));
		built = true;
	}

	private static string NormalizeQuery(string query)
	{
		return query.Trim().ToLowerInvariant();
	}

	private static string Humanize(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
			return "Sound";

		var builder = new StringBuilder(text.Length + 8);
		for (int index = 0; index < text.Length; index++)
		{
			char character = text[index];
			bool addSpace =
				index > 0
				&& ((char.IsUpper(character) && !char.IsUpper(text[index - 1]))
					|| (char.IsDigit(character) && !char.IsDigit(text[index - 1])));

			if (addSpace)
				builder.Append(' ');

			builder.Append(character);
		}

		return builder.ToString();
	}
}
