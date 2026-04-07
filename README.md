# NPC Forge

## Introduction

NPC Forge is a main-menu NPC builder for tModLoader. It lets you kitbash a Terraria-style NPC using the real player renderer (armor, vanity, accessories, dyes, held items, hair, body colors), then save and test it as either a hostile NPC or a town NPC—all without leaving the main menu. You can swap between supported sheet templates while keeping the outfit, preview poses, and export transparent vertical sprite sheets for runtime use or external workflows.

**Main menu entry:** Once the mod is enabled, a new **NPC Forge** button appears on the tModLoader main menu. Launching it opens a fullscreen workspace with three core areas:
- **Gallery** (pick a packaged slot first: 24 hostile slots, 8 town slots)
- **Editor** (build the look with equipment, dyes, hair/body options, template switching, and live pose playback)
- **NPC Setup** (tune stats, behavior, spawning, audio, drops, town move-in rules, shop, and dialogue)

The goal is to remove the friction from “I want this character’s look as an NPC.” Instead of hand-drawing full sheets and wiring boilerplate, you assemble the outfit, pick a template, finish gameplay setup, and save or export directly.

## What The Mod Does

- Opens from the main menu into a fullscreen editor
- Uses Terraria's real player renderer for armor, vanity, accessories, dyes, held items, hair, and body colors
- Supports vanilla and modded equipment
- Lets you keep the outfit while swapping between supported NPC sheet templates
- Offers preview controls for facing, idle, walk, jump, sheet playback, and zoom
- Exports transparent vertical sprite sheets for runtime use or manual workflows
- Repairs malformed leading frames and keeps larger held weapons from getting clipped during export
- Pushes ranged and caster sheet poses closer to vanilla-style pose blocks and weapon orientation
- Saves NPC packages into fixed packaged slots so they can be reopened and reused
- Supports both hostile NPC packages and town NPC packages
- Generates town head PNGs when town packages are saved

## Main Flow

1. Open NPC Forge from the main menu.
2. Start in the gallery and choose a packaged slot.
3. Build the outfit in the editor.
4. Open `NPC Setup`.
5. Configure stats, attacks, spawn settings, and town/shop/dialog settings as needed.
6. Save the package.
7. Test it in-game through normal spawning or the debug commands.

For most workflows, that breaks down into two loops:

- hostile loop:
  - choose a hostile slot
  - build the look
  - set stats, AI-facing attacks, drops, audio, and spawn filters
  - save
  - test with natural spawning or `/dripnpc <enemy name>`
- town loop:
  - choose a town slot
  - build the look
  - set stats, town move-in requirements, shop items, and dialogue lines
  - save
  - test with housing rules or `/spawn town`

## Gallery

The gallery is slot-first: you always pick the target slot before editing. This keeps hostile and town packages organized and reloadable.

- Slot counts: **24 hostile slots**, **8 town slots**.
- Selecting a slot loads its saved package (profile JSON + sheet + head if town) into the editor and setup pages.
- Hostile slots include a spawn **Enabled** toggle per saved package so you can stage content without spawning it yet.
- Town slots include the **Use This Profile / Town Candidate** flags; usually only one town package should be active at a time.
- Slot tiles show which profiles are populated; empty slots are ready for new packages.
- After picking a slot, switch to **Editor** to change the outfit, then **NPC Setup** to tune behavior and save.

## Character Editor

The character editor is where you build the NPC’s look. It uses Terraria’s real player renderer, so armor, vanity, accessories, dyes, hair, body colors, and held items all display exactly as they would in-game—modded equipment included.

**Equipment & vanity:**
- Armor slots, vanity slots, and accessories each have their own pickers. Vanity overrides armor visuals while keeping armor stats for the package where appropriate.
- Dyes can be applied per slot to recolor armor/vanity/accessories.
- Held items render in-hand with proper orientation; larger weapons get export-safe padding later in the pipeline.

**Hair & body:**
- Hair style picker and hair dye support.
- Body colors: skin, eye, and other body tint controls so NPC tones match your target look.

**Template switching (role-aware):**
- Hostile slots: choose among supported enemy sheet templates; the outfit stays while you swap templates.
- Town slots: currently use the Guide-based town template.

**Preview controls:**
- Facing: left / right.
- Poses: idle / walk / jump.
- Animation playback: full-sheet playback for a quick sanity check.
- Zoom: zoom in/out to inspect details before saving or exporting.

**Sprite sheet export (from the editor):**
- Exports a transparent vertical sprite sheet using the current outfit and template.
- Auto-repairs malformed leading frames and adds padding so large weapons don’t clip.
- Ranged/caster poses are nudged toward vanilla-style blocks and weapon orientation.
- Sheets are written to `Main.SavePath/ModLoader/NPCForge/Exports/*.png`; re-export if you change the outfit or template.

**Workflow tips:**
- Build the look first, then switch templates to see how it fits different roles without re-equipping items.
- Use playback to verify that cloaks, wings, and big weapons sit correctly before export.
- When you leave the editor for NPC Setup and save, the current look is written into the packaged slot (sheet + profile, and head for town NPCs).

## Editor Features

- Armor, accessory, vanity, dye, and held-item browsing
- Hair style, body type, and body color controls
- Template switching by role:
  - hostile slots can use the supported enemy templates
  - town slots currently use the Guide-based town pipeline
- Preview controls:
  - face left / face right
  - idle / walk / jump
  - full sheet playback
  - zoom in / out

## NPC Setup Features

### Shared

- display name
- hitbox width / height
- sprite scale
- physics flags
- combat stats

### Hostile Packages

- inherited vanilla-AI attack overrides
- projectile selection and projectile speed
- enemy cooldown / windup tuning
- drops page:
  - coin payout
  - up to 3 item drops with stack and chance controls
- audio page:
  - hit
  - death
  - spawn
  - attack
- spawn filters:
  - day / night
  - surface / sky / underground / underworld
  - forest / desert / snow / jungle / hallow / corruption / crimson / dungeon
  - mushroom / meteor / granite / marble / hive / graveyard
- packaged-slot save/load flow in the gallery, with spawn enable toggles per saved hostile package

### Town Packages

- town attack settings wired into the proper town attack hooks
- move-in gating:
  - enabled
  - active town profile
  - Boss 1 requirement
  - Skeletron requirement
  - Hardmode requirement
  - optional surface-house requirement
- `Shop` tab with 8 configurable shop items
- `Lines` tab with 6 configurable dialogue lines
- automatic town head PNG generation on save
- debug spawning through `/dripnpc town` or `/spawn town`

## Commands

- `/dripnpc list`
  - lists saved profiles
- `/dripnpc town`
  - spawns the active town profile for testing
- `/spawn town`
  - short alias for the active town-profile test spawn
- `/dripnpc <enemy profile name> [count]`
  - spawns one or more hostile copies for testing

## Saved Files

NPC Forge stores data under `Main.SavePath/ModLoader/NPCForge`.

- saved packages:
  - `SavedNPCs/<profile-id>/profile.json`
  - `SavedNPCs/<profile-id>/sheet.png`
  - `SavedNPCs/<profile-id>/head.png` for town packages
- exports:
  - `Exports/*.png`

Generated packaged town heads are also written into the mod source tree under:

- `Main.SavePath/ModSources/NPCForge/GeneratedHeads`

## Packaged Slot Layout

- hostile packaged slots: 24
- town packaged slots: 8

The gallery is slot-first. You choose the target slot first, then build or edit the package that belongs to that slot.

## Notes

- Town NPC packages currently run through the Guide-based town NPC path.
- Only one town package should be marked as the active town profile at a time.
- Existing saved/exported sheets do not automatically rebuild when export logic changes. Re-save or re-export them to pick up new sheet behavior.

## Troubleshooting

- town NPC will not move in:
  - make sure the package is in a town slot
  - turn on `Town Candidate`
  - turn on `Use This Profile`
  - give it a valid empty house
  - wait for daytime move-in or use `/spawn town` to force-test it
- hostile NPC will not spawn:
  - make sure `Enabled` is on in the Spawn page
  - check time/depth/biome filters
  - check progression gates like Hardmode
- sprite sheet still looks old after a fix:
  - re-save or re-export that package so it picks up the newer export logic

## Good Uses For The Mod

- quickly building NPC looks from Terraria gear
- prototyping hostile NPC variants without drawing full animation sheets by hand
- making town NPC mockups with shop/dialog support
- exporting sheets for later use in other mod content workflows

## Conclusion

Thanks for using NPC Forge. If it helped you build or prototype NPCs faster, consider checking out my other mods and tools on the Workshop. Start in the gallery, build the look in the editor, wire stats and behavior in NPC Setup, then save or export—and re-export after outfit or template changes to keep sheets current.
