# HARBOUR OF GHOSTS

## The promise

Explore a rain-soaked harbour district on the Odisha coast, reconstruct a covert operation, and decide who deserves the truth. Every useful discovery can change a conversation, open a route, or alter someone's fate.

A single-player, third-person investigative action RPG for Windows PC. The visual target is grounded realism: believable proportions, worn concrete, sodium streetlights, humid sea air, and restrained violence. The prototype now has a graphics benchmark with rigged human models, a detailed sedan, PBR environment art, weather and water. Bespoke character design, final architecture and polished performance animation remain production work.

The mood takes inspiration from the concealed identities, criminal networks, and mounting tension of *Vikram* (the 2022 Tamil film). The setting, characters, plot, dialogue, and music are original.

## Your role

You play **Arjun**, a suspended investigator returning to **Daya Harbour**, a fictional port on the Odisha coast, after a message from your missing brother. A shipment burned. Six people vanished. Your handler calls it a smuggling dispute. A local source says the missing people were witnesses, not smugglers.

Tonight, a warehouse server will be wiped. You must find its archive and choose what survives.

The current setting is Odisha. The film reference is a reference for thriller pacing and concealed identities. Daya Harbour and its criminal network are fictional. The prototype retains its industrial dock layout; an Odisha art pass should develop the surrounding fishing settlement, local everyday details, and reviewed Odia signage. Current dialogue and readable signs remain English; regional art and localization are future work.

## Priorities

| Activity | Target share | How it stays meaningful |
| --- | --- | --- |
| Exploration and secrets | 50% | Environmental clues, optional routes, hidden evidence, and contradictory accounts |
| Story and relationships | 35% | Evidence-backed dialogue, promises, loyalties, and visible consequences |
| Combat | 15% | Short, consequential encounters; knowledge can replace force |

The full game should use three compact, revisitable districts rather than a large empty open world. Proposed initial campaign: 3–5 hours. The first prototype covers one harbour block and one mission, approximately 10–15 minutes.

## Core loop

Receive a lead → explore a place → inspect evidence → compare accounts → choose whom to trust → unlock a route → resolve a confrontation → live with the consequence.

No grind and no mandatory random encounters. Progress comes from knowledge, access, contacts, and tools. Optional secrets should reveal motives as often as they provide equipment.

## The people

**Meera, dockside source.** Her brother ferried the missing witnesses. She wants their names protected. Sharing evidence and keeping your promise builds trust; threatening her gets access at the cost of the relationship.

**Dev, your former handler.** He helped you once. He now insists the archive belongs in official custody. You can accept his authority, challenge him with evidence, or quietly make your own plan.

**Raghav, warehouse enforcer.** He believes you are here to erase the witnesses. Discovering the transfer record lets you expose his employer's lie and avoid fighting him.

**The vanished witnesses.** Their absence is felt through objects: a family photograph, a recorded transfer, and a note left where someone expected to return.

## Prototype mission: The Last Manifest

Start at the southern checkpoint. Dev waits by his car. Meera is in the west courtyard. Warehouse 03 lies north, behind a locked gate. Clues are physical objects that must be approached and inspected; the journal records their meaning.

1. Explore the street and speak with Dev and Meera in either order.
2. Find the shipping ledger in the east loading yard: the cargo was people.
3. Find the transfer tape in the west service alley: Dev authorized the movement.
4. Optional: find the photograph behind the western courtyard. Promise Meera to protect the names; return with evidence to earn her trust and obtain the gate keycard. Alternatively, pressure her for the card or inspect the service-panel clue to open the gate.
5. Reach Raghav. The transfer tape permits a peaceful resolution. Fighting is a fallback; incapacitation is nonlethal in this prototype.
6. Inspect the archive terminal. Your evidence and relationships determine which final actions are available. The game explains unmet conditions.

The district is freely explorable before the archive decision. There is no real countdown in this prototype; the threatened wipe provides narrative urgency without punishing curiosity.

## Decisions and three endings

| Ending | Requirements and final choice | Consequence |
| --- | --- | --- |
| **Daybreak** | Ledger + transfer tape, Meera's trust, promise kept; publish a redacted archive | The operation is exposed while witness identities are withheld. Meera remains an ally; Dev loses his protection. |
| **Ghost Protocol** | Protect the witness list and disappear with Meera's help; requires her trust and the photograph | The witnesses escape. The organization survives, and you lose your official identity. |
| **The Official Story** | Hand the archive to Dev; always available | Your suspension is lifted. The evidence disappears, Meera cuts contact, and the missing people remain officially unaccounted for. |

There is no hidden morality score. The journal shows evidence, promises, and relationships. The ending is an explicit final action gated by what you did, not a random result or a cosmetic dialogue selection. In the full game, earlier district outcomes would also modify the epilogue.

## Movement, investigation, combat

Over-the-shoulder third-person movement; mouse orbit, collision-aware camera, walk and sprint, flashlight. Inspect nearby points with E. Conversations pause encounters and present numbered choices. The journal supports reviewing clues without memorization.

Combat prototype: close-range strike, short windup before enemy hits, visible health, and a retreat boundary. One enforcer acts as the mission's mini-boss. No guns, cover system, stealth takedowns, or inventory grid in this first slice. Those require a separate feel and animation pass. A knowledgeable player can finish without attacking.

Full-game progression would add investigation tools (directional microphone, evidence camera, lock bypass kit), relationship-based access, and specialist dialogue knowledge. These are future scope, not implemented prototype features.

## Art and sound direction

Real human proportions and practical clothing. Environmental storytelling through warehouse labels, missing-person traces, vehicles, cables, stacked crates, shutters, and wet surfaces. Blue-green moonlight against amber lamps; evidence markers remain readable without coating every object in outlines.

The environment-first art pass uses locally included CC0 Poly Haven models for stacked cargo chests, steel drums and concrete barriers, with 1K albedo/normal/roughness/occlusion textures. Asphalt, concrete and corrugated steel use world-space PBR mapping and varied wetness. A single 128-pixel local reflection capture, soft directional shadows, warehouse structure/doors and distant crane silhouettes establish an initial night-harbour benchmark. Models retain simple collision proxies to protect navigation and clue access. Imported source files, generated Unity prefabs/materials and source credits are included in the project.

The second graphics pass replaces primitive people with four textured Microsoft Rocketbox humanoids under MIT. Arjun, Meera, Dev and Raghav have distinct stock models at human scale. Unity retargets idle/walk/run clips through their humanoid avatars; a blend tree follows actual movement speed, NPCs face nearby visitors, animation pauses with gameplay, and a rig-aware procedural arm pose supports the existing strike. Root motion is disabled so animation cannot change navigation, combat reach or saved positions. These are stock casting models; they do not establish final regional character likenesses or clothing.

The unmarked car is now an original multipart sedan mesh with sloping body/cabin surfaces, glazing, wheels, mirrors, lights, grille, handles and wipers. Buildings have additional reveals/sills/mullions, downpipes, parapets, rooftop tanks and a repair-shop AC/awning. The archive has a legged desk, keyboard, monitor support and computer tower; clues have book/paper/recorder detail. Original collision proxies and interaction IDs remain. Decorative details do not add collision snags.

Animated coastal water uses a subdivided wave grid, night-sky Fresnel colour, directional highlights and a restrained shore foam band. Rain is a small local streak mesh and hides indoors; puddles use soft transparent edges rather than solid teal disks. A quarter-resolution bloom pass and gentle grading add restrained highlight rolloff and desaturation. These are lightweight benchmark effects, not physical ocean/rain simulation or final weather art.

Original procedural ambient sound remains. There is no licensed film content, voice acting or facial performance. Odia localization and Odisha-specific cultural detail should receive a dedicated review before a public release; current dialogue is English. This pass establishes a working character/art pipeline and does not claim to reach the final realistic art target.

## Engine decision

Use the locally installed **Unity 6 (6000.4.4f1)** for this prototype. It supports the Windows target, a C# workflow, and an eventual realistic art pipeline. The first build uses Unity's built-in renderer to avoid extra package downloads. Evaluate URP/HDRP after profiling the actual target PC and choosing final assets; changing pipeline will require a material/lighting pass.

Unreal is a strong alternative for a photorealistic production, but introducing a different editor and large content/tool downloads would delay this first playable slice. Godot is a reasonable lightweight alternative, but Unity is already available here. No claim is made that the prototype reaches the final visual target.

## Prototype acceptance

- A Windows executable and editable Unity source.
- A walkable third-person harbour district with camera collision.
- Four discoverable evidence items and a searchable interaction radius.
- Two relationship conversations, a gate with alternate access, and a fight-or-talk encounter.
- Three reachable endings whose requirements are visible.
- Journal, controls/pause screen, save/load, restart, and clear defeat recovery.
- Automated checks for ending requirements, save-state round trips, and scene construction; compile and build validation.

## Next production decisions

After playing: judge movement/camera comfort, clue visibility, dialogue length, and whether the peaceful route feels earned. Profile the graphics benchmark on the target PC before expanding districts or selecting a final render pipeline. Remaining visual production work includes bespoke regional characters/clothing, facial/dialogue performance, authored combat/foot placement, richer architecture and signage, cinematics, reviewed localization, accessibility and scalable quality settings.

## Reference links

- Film reference: https://www.zee5.com/global/movies/details/vikram/0-0-1z5469209
- Unity character controller: https://docs.unity.com/en-us/engine/6000.0/manual/physics-section/physics-overview/character-control-section/character-controller
- Unity build scripting: https://docs.unity.com/en-us/engine/6000.0/manual/building-and-publishing/build-customize-build-pipeline/build-script-build
- Realistic rendering direction: https://academy.unity.com/courses/unity-6-high-definition-render-pipeline
