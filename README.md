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

Validated on RimWorld 1.7 using the Nostromo
scenario on December 5, 2026.

| Scenario | Result |
| --- | --- |
| Deathless host without patch | Two hosts died |
| Deathless host Anna with patch | Survived |
| Deathless host Jay with patch | Survived |
| Ordinary human host Sunshine | Died as expected |
| Regeneration coma | Confirmed |
| Full recovery after coma | Confirmed with Anna |
| Save and reload | Passed |
| Xenomorph emergence | Preserved |
| Host DNA adaptations | Preserved |

Runtime logs confirmed successful interception
for Anna and Jay in separate game sessions.

No matching ZXDC or Harmony errors were found
during the final targeted log audit.

## Limitations

- Experimental alpha release.
- Off-map emergence is intentionally unchanged.
- Does not resurrect previously killed hosts.
- Deathless combined with Deathrest is untested.
- Chestburst involving a destroyed brain is untested.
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

## Ludeon Studios Disclaimer

Portions of the materials used to create this content / mod are trademarks and / or copyrighted works of Ludeon Studios Inc. All rights reserved by Ludeon. This content / mod is not official and is not endorsed by Ludeon.

The original compatibility code is licensed under MIT.
This RimWorld mod is distributed free of charge.
Distribution and use remain subject to the applicable
RimWorld EULA and third-party rights.
Commercial exploitation of the RimWorld mod requires
prior written consent from Ludeon.

RimWorld EULA:
https://rimworldgame.com/eula/
