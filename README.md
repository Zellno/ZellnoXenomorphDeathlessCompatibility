# Zellno Xenomorph Deathless Compatibility

Independent compatibility mod for RimWorld 1.7
and Alien: Xenomorphs by Sinet.

## Status

Version 0.1.0-alpha.

The primary compatibility scenario has been
successfully validated in gameplay.

## Purpose

Preserves vanilla Biotech Deathless protection
during on-map xenomorph chestburster emergence.

The original birth routine can explicitly kill
a host after applying the burst wound, bypassing
vanilla Deathless protection.

This mod uses a narrowly scoped Harmony patch
to respect the vanilla survival rules.

## Features

- Preserves vanilla Deathless protection.
- Supports vanilla regeneration coma.
- Does not require the Deathrest gene.
- Preserves xenomorph emergence.
- Preserves host DNA adaptations.
- Does not modify burst wound severity.
- Does not globally patch pawn death.
- Does not modify the original Alien assembly.

## Requirements

- RimWorld 1.7
- Biotech
- Harmony
- Alien: Xenomorphs (1.7)
- All DLC required by Alien: Xenomorphs

Harmony:
https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077

Alien: Xenomorphs:
https://steamcommunity.com/sharedfiles/filedetails/?id=3833622650

## Load order

Load this compatibility mod after Harmony,
Biotech and Alien: Xenomorphs.

## Installation

Copy the mod folder into the RimWorld Mods
directory, enable it and restart the game.

## Gameplay validation

The Nostromo scenario was used for testing.

Without the compatibility patch, two genetically
Deathless hosts died following xenomorph emergence.

With the patch enabled, a Deathless host without
the Deathrest gene survived, entered regeneration
coma and subsequently recovered to full health.

Xenomorph emergence and host DNA adaptations
were preserved.

Runtime logs confirmed that the compatibility
patch intercepted the forced death call.

## Limitations

- Experimental alpha release.
- Off-map emergence is intentionally unchanged.
- Does not resurrect previously killed hosts.
- Additional regression testing is pending.
- Future Alien updates may require compatibility
  adjustments.

## Diagnostics

Search Player.log for the following prefix:

    [ZXDC]

Expected initialization messages:

    [ZXDC] On-map chestburst Kill call replaced.
    [ZXDC] Patch initialization completed.

Successful protection:

    [ZXDC] Vanilla Deathless protection preserved: NAME

## Credits

Compatibility patch developed by Zellno.

Alien: Xenomorphs is developed by Sinet.

Harmony is developed by Andreas Pardeike
and its contributors.

RimWorld and Biotech are developed by
Ludeon Studios.

This is an independent, unofficial compatibility
mod. It is not affiliated with or endorsed by
the original developers.

No third-party assemblies, artwork, audio or
decompiled source code are distributed.
