# Art Resource Spec

This project uses a two-layer art strategy:

- Placeholder layer: pixel-style assets used to validate gameplay and scene flow.
- Final layer: production pixel art can replace the placeholder files without changing code paths.

## Directory Layout

```text
Assets/Art/
  World/
    Maps/
    Markers/
  Tilesets/
    Village/
    Cave/
    SecretRealm/
  Characters/
    Player/
    NPC/
    Enemy/
  Props/
    CaveHome/
    Village/
    SecretRealm/
  UI/
    Icons/
    Panels/
    Buttons/
```

## Replacement Rules

- Keep file paths and filenames stable when replacing placeholder art.
- Keep pixel art import settings: point filter, no mipmaps, uncompressed texture.
- Small-map backgrounds are authored at `512 x 288` and imported at `32 pixels per unit`.
- Single props, markers, icons, and characters are authored at `32 x 32`.
- World map images are authored at `1024 x 640` for UI display.

## First Placeholder Pack

- `World/Maps/tian_nan_world_map.png`
- `World/Maps/yue_state_map.png`
- `World/Maps/qingniu_village_small_map.png`
- `World/Maps/cave_home_small_map.png`
- `World/Maps/tainangu_outskirts_small_map.png`
- `Characters/Player/player_down.png`, `player_up.png`, `player_left.png`, `player_right.png`
- `Characters/NPC/npc_villager_placeholder.png`
- `Characters/Enemy/rogue_cultivator_placeholder.png`, `beast_placeholder.png`
- `Props/CaveHome/*`, `Props/Village/*`, `Props/SecretRealm/*`
- `UI/Icons/*`, `UI/Panels/panel_battle_scroll.png`, `UI/Buttons/button_wood_plaque.png`
