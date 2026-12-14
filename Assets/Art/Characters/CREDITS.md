# Human characters and motion

The four rigged characters and four motion clips are from the [Microsoft Rocketbox Avatar Library](https://github.com/microsoft/Microsoft-Rocketbox), licensed under the MIT License, Copyright (c) 2020 Microsoft. The complete copyright and permission notice is included in `LICENSE.md` and must accompany redistribution of these assets. The Windows build also receives this notice in `ThirdPartyNotices.txt`.

| Game role | Source character | Adaptation |
| --- | --- | --- |
| Arjun | `Adults/Male_Adult_17` | Scaled to 1.80 m; bright jacket recoloured charcoal while preserving source texture detail |
| Meera | `Adults/Female_Adult_07` | Scaled to 1.68 m; source clothing and hair |
| Dev | `Professions/Business_Male_06` | Scaled to 1.79 m; source shirt and trousers |
| Raghav | `Adults/Male_Adult_11` | Scaled to 1.85 m; source work shirt and jeans |

Motion files: `m_idle_neutral_01`, `f_idle_breathe_01`, `m_walk_neutral_01`, `m_run_neutral_01`. Walk/run are imported from `all_animations_max_motextr_xy`, with root translation baked out and Unity root motion disabled; idle clips come from `all_animations_max_motextr_static`. Each character uses its own humanoid avatar, with motions retargeted by Unity. The short combat arm pose is original procedural animation layered over locomotion; it is not a motion-captured punch.

These are stock casting models for the graphics benchmark. They are not bespoke likenesses or final Odisha character/clothing designs. Facial animation, lip sync, polished combat, and character-specific art remain future production work.

Textures were converted from source TGA to 1K PNG. `sources.json` records original URLs, verified Git blob hashes and derived-file SHA-256 hashes. `Tools/Art/SecondPass/download_characters.py` restores these files using pinned entries in `rocketbox-tree.json`. Normal play/builds are offline. `HarbourCharacterBuild.cs` builds materials, avatars, controllers and prefabs.

The sedan mesh, architecture dressing, evidence-object details, weather, water, puddle and lens shaders are original project work and do not use the Rocketbox assets.
