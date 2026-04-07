using System;
using System.Collections.Generic;

namespace NPCForge.Core;

public enum DripNpcTemplateFamily
{
	Guide,
	Fighter,
	Caster,
	Archer,
	Gunner,
}

public enum DripNpcTemplateId
{
	Guide,
	GoblinPeon,
	GoblinThief,
	GoblinWarrior,
	GoblinScout,
	Zombie,
	Skeleton,
	AngryBones,
	PirateDeckhand,
	PirateCorsair,
	PirateCaptain,
	GoblinSorcerer,
	DarkCaster,
	Tim,
	RaggedCaster,
	Necromancer,
	Diabolist,
	GoblinArcher,
	SkeletonArcher,
	ElfArcher,
	CultistArcherBlue,
	CultistArcherWhite,
	PirateDeadeye,
	PirateCrossbower,
	SkeletonSniper,
	TacticalSkeleton,
	VortexRifleman,
	ArmedZombie,
}

public readonly record struct DripNpcTemplateDefinition(
	DripNpcTemplateId Id,
	string Label,
	string Slug,
	DripNpcTemplateFamily Family
);

public static class DripNpcTemplateCatalog
{
	private static readonly DripNpcTemplateDefinition[] DefinitionsInternal =
	[
		new(DripNpcTemplateId.Guide, "Guide (Town NPC)", "guide-town", DripNpcTemplateFamily.Guide),
		new(DripNpcTemplateId.GoblinPeon, "Goblin Peon", "goblin-peon", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.GoblinThief, "Goblin Thief", "goblin-thief", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.GoblinWarrior, "Goblin Warrior", "goblin-warrior", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.GoblinScout, "Goblin Scout", "goblin-scout", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.Zombie, "Zombie", "zombie", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.Skeleton, "Skeleton", "skeleton", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.AngryBones, "Angry Bones", "angry-bones", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.PirateDeckhand, "Pirate Deckhand", "pirate-deckhand", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.PirateCorsair, "Pirate Corsair", "pirate-corsair", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.PirateCaptain, "Pirate Captain", "pirate-captain", DripNpcTemplateFamily.Fighter),
		new(DripNpcTemplateId.GoblinSorcerer, "Goblin Sorcerer", "goblin-sorcerer", DripNpcTemplateFamily.Caster),
		new(DripNpcTemplateId.DarkCaster, "Dark Caster", "dark-caster", DripNpcTemplateFamily.Caster),
		new(DripNpcTemplateId.Tim, "Tim", "tim", DripNpcTemplateFamily.Caster),
		new(DripNpcTemplateId.RaggedCaster, "Ragged Caster", "ragged-caster", DripNpcTemplateFamily.Caster),
		new(DripNpcTemplateId.Necromancer, "Necromancer", "necromancer", DripNpcTemplateFamily.Caster),
		new(DripNpcTemplateId.Diabolist, "Diabolist", "diabolist", DripNpcTemplateFamily.Caster),
		new(DripNpcTemplateId.GoblinArcher, "Goblin Archer", "goblin-archer", DripNpcTemplateFamily.Archer),
		new(DripNpcTemplateId.SkeletonArcher, "Skeleton Archer", "skeleton-archer", DripNpcTemplateFamily.Archer),
		new(DripNpcTemplateId.ElfArcher, "Elf Archer", "elf-archer", DripNpcTemplateFamily.Archer),
		new(DripNpcTemplateId.CultistArcherBlue, "Cultist Archer Blue", "cultist-archer-blue", DripNpcTemplateFamily.Archer),
		new(DripNpcTemplateId.CultistArcherWhite, "Cultist Archer White", "cultist-archer-white", DripNpcTemplateFamily.Archer),
		new(DripNpcTemplateId.PirateCrossbower, "Pirate Crossbower", "pirate-crossbower", DripNpcTemplateFamily.Archer),
		new(DripNpcTemplateId.PirateDeadeye, "Pirate Deadeye", "pirate-deadeye", DripNpcTemplateFamily.Gunner),
		new(DripNpcTemplateId.SkeletonSniper, "Skeleton Sniper", "skeleton-sniper", DripNpcTemplateFamily.Gunner),
		new(DripNpcTemplateId.TacticalSkeleton, "Tactical Skeleton", "tactical-skeleton", DripNpcTemplateFamily.Gunner),
		new(DripNpcTemplateId.VortexRifleman, "Vortex Rifleman", "vortex-rifleman", DripNpcTemplateFamily.Gunner),
		new(DripNpcTemplateId.ArmedZombie, "Armed Zombie", "armed-zombie", DripNpcTemplateFamily.Gunner),
	];

	private static readonly Dictionary<DripNpcTemplateId, int> IndexById = BuildIndexLookup();

	public static IReadOnlyList<DripNpcTemplateDefinition> Definitions => DefinitionsInternal;

	public static DripNpcTemplateDefinition GetDefinition(DripNpcTemplateId id)
	{
		return DefinitionsInternal[IndexById[id]];
	}

	public static DripNpcTemplateDefinition Step(DripNpcTemplateId current, int delta)
	{
		int currentIndex = IndexById[current];
		int nextIndex = WrapIndex(currentIndex + delta, DefinitionsInternal.Length);
		return DefinitionsInternal[nextIndex];
	}

	public static DripNpcTemplateDefinition GetDefaultForRole(DripSavedNpcRole role)
	{
		return role == DripSavedNpcRole.TownGuide
			? GetDefinition(DripNpcTemplateId.Guide)
			: GetDefinition(DripNpcTemplateId.Zombie);
	}

	public static bool MatchesRole(DripNpcTemplateId templateId, DripSavedNpcRole role)
	{
		return DripNpcIdentity.GetRole(templateId) == role;
	}

	public static DripNpcTemplateDefinition StepForRole(DripNpcTemplateId current, int delta, DripSavedNpcRole role)
	{
		if (role == DripSavedNpcRole.TownGuide)
			return GetDefinition(DripNpcTemplateId.Guide);

		int currentIndex = IndexById[current];
		int definitionCount = DefinitionsInternal.Length;
		for (int offset = 1; offset <= definitionCount; offset++)
		{
			int nextIndex = WrapIndex(currentIndex + delta * offset, definitionCount);
			DripNpcTemplateDefinition definition = DefinitionsInternal[nextIndex];
			if (MatchesRole(definition.Id, role))
				return definition;
		}

		return GetDefaultForRole(role);
	}

	private static Dictionary<DripNpcTemplateId, int> BuildIndexLookup()
	{
		var lookup = new Dictionary<DripNpcTemplateId, int>(DefinitionsInternal.Length);

		for (int index = 0; index < DefinitionsInternal.Length; index++)
			lookup[DefinitionsInternal[index].Id] = index;

		return lookup;
	}

	private static int WrapIndex(int value, int count)
	{
		if (count <= 0)
			return 0;

		int wrapped = value % count;
		return wrapped < 0 ? wrapped + count : wrapped;
	}
}
