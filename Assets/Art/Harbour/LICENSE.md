# Environment art credits

Powered by [Poly Haven](https://polyhaven.com).

These downloaded models and textures are **CC0 1.0** assets, available for commercial and personal use. They remain freely available from their original sources. See [Poly Haven's asset license](https://polyhaven.com/license) and the [CC0 legal text](https://creativecommons.org/publicdomain/zero/1.0/legalcode).

| Source asset | Use |
| --- | --- |
| [Barrel 01](https://polyhaven.com/a/Barrel_01) | Steel drum FBX; oxide grey albedo, normal, roughness and metallic maps |
| [Wooden Crate 02](https://polyhaven.com/a/wooden_crate_02) | Two-part wooden cargo chest FBX; albedo, normal, roughness and occlusion |
| [Concrete Road Barrier](https://polyhaven.com/a/concrete_road_barrier) | Concrete barrier FBX, medium detail LOD2; albedo, normal, roughness and occlusion |
| [Asphalt 02](https://polyhaven.com/a/asphalt_02) | Road PBR textures |
| [Concrete Wall 004](https://polyhaven.com/a/concrete_wall_004) | Walls and building PBR textures |
| [Rusty Corrugated Iron](https://polyhaven.com/a/rusty_corrugated_iron) | Warehouse and door PBR textures |

All textures use the 1K source resolution. `sources.json` records exact source URLs, byte sizes and verified MD5 hashes. `Tools/Art/download_assets.py` can restore source files from the pinned download metadata in that directory; normal play and builds do not use the network.

`Assets/Editor/HarbourArtBuild.cs` creates the Unity Standard materials, packs roughness into smoothness, normalizes mesh bounds, and writes reusable prefabs to `Assets/Resources/HarbourArt`. The world-space surface shader, building details, cranes and layout are original project work.
