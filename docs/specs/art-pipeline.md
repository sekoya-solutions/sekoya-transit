# AI Art Pipeline Workshop

Status: **ComfyUI feasibility validated by the owner.** This pilot demonstrates that local ComfyUI can generate, curate, and import illustrative assets. The owner is not satisfied with the current visual results and expects substantial future work on workflow quality and in-game placement. Neither the pilot images nor the current workflow are production-ready.

Map art now comes from Kenney's Creative Commons Zero (CC0) packs instead ([ADR 0032](../adr/0032-map-art-from-kenney-cc0-packs.md)); see [Map art](#map-art-issue-69) below.

## Direction and scope

The selected direction is **graphic** rather than painted or pixel art: clean, outlined shapes, a warm limited palette, and minimal cel shading. This is an original genre-appropriate direction, not a reproduction of another game's assets or distinctive art. The initial samples and four pilot images are studies; their geometry and details are imperfect.

The bounded pilot contains:

| Asset | Output | Purpose |
| --- | ---: | --- |
| `ground_grass_01.png` | 128 × 64 px | Isometric ground tile |
| `building_town_shop_01.png` | 128 × 128 px | Town building |
| `building_industry_flour_mill_01.png` | 224 × 240 px | Industry building |
| `vehicle_road_cargo_lorry_01.png` | 128 × 128 px | Road vehicle |

The grass tile and lorry use 128 PPU, retaining the provisional 1 × 0.5 and 1 × 1 world-unit sizes while preserving more detail than the earlier 64 px outputs. Buildings remain at 64 PPU. These are preview settings, not a production atlas convention. The preview is a diagnostic scene, not the runtime map renderer. The accepted chunk-mesh approach and its open atlas/sorting work remain as described in [ADR 0017](../adr/0017-map-rendering-approach-and-performance-budgets.md).

## Local generation environment and provenance

- ComfyUI Desktop 1.1.7, ComfyUI 0.42.1; standard core nodes only, custom nodes disabled.
- Checkpoint: Stable Diffusion XL (SDXL) Base 1.0, [official model card and license](https://huggingface.co/stabilityai/stable-diffusion-xl-base-1.0), CreativeML Open RAIL++-M license.
- Checkpoint file: `sd_xl_base_1.0.safetensors`, kept outside the repository in ComfyUI's shared model folder. Size: 6,938,078,334 bytes. SHA-256: `31E35C80FC4829D14F90153F4C74CD59C90B779F6AFE05A74CD6120B893F7E5B`.
- Generation host: Windows PC with an NVIDIA GeForce RTX 5090; PyTorch 2.12.1+cu130.
- The model license contains use restrictions and is not a guarantee that a particular generated output is free of third-party rights. Review model terms and each result before portfolio or commercial use.

The ComfyUI workflow was `CheckpointLoaderSimple → CLIPTextEncode` (positive and negative) `→ EmptyLatentImage → KSampler → VAEDecode → SaveImage`. Images were 1024 × 1024, 28 steps, CFG 6.5, DPM++ 2M sampler, Karras scheduler, denoise 1.0. The PNGs embed the ComfyUI prompt/workflow metadata; the prompts below record the selected source images used by the curation script.

Shared negative prompt:

> multiple objects, multiple buildings, multiple vehicles, duplicate, collage, contact sheet, reference sheet, asset sheet, turnaround, lineup, street, city, background scene, scenery, trees, people, person, character, props, extra object, shadow, gradient, vignette, photorealistic, photograph, 3D render, CGI, painterly brush texture, pixel art, blur, text, letters, labels, logo, watermark, frame, cropped, out of frame, roof opening, cutaway, broken perspective, deformed geometry

| Source | Seed | Positive prompt |
| --- | ---: | --- |
| `issue16-pilot-assets-v2/town-building.png` | 16002612 | single isolated sprite for an original 2D isometric strategy game, graphic storybook illustration, bold clean dark-brown ink outlines, simplified large shapes, warm limited palette, flat colors with minimal cel shading, crisp hand-drawn line art, orthographic three-quarter isometric view, centered with generous blank margin, uniform pale cream background, exactly one compact two-story red-orange brick town shop, one building only, complete continuous dark slate pitched roof fully closed over the interior, cream-trimmed windows and one centered door, no attached buildings, no street |
| `issue16-pilot-assets-v2/industry-building.png` | 16002613 | single isolated sprite for an original 2D isometric strategy game, graphic storybook illustration, bold clean dark-brown ink outlines, simplified large shapes, warm limited palette, flat colors with minimal cel shading, crisp hand-drawn line art, orthographic three-quarter isometric view, centered with generous blank margin, uniform pale cream background, exactly one compact red-brick flour mill factory building, one building only, complete closed dark roof, one simple brick chimney, coherent simple architecture, no attached buildings, no street, no surrounding industrial complex |
| `issue16-pilot-assets-v2/truck.png` | 16002614 | single isolated sprite for an original 2D isometric strategy game, graphic storybook illustration, bold clean dark-brown ink outlines, simplified large shapes, warm limited palette, flat colors with minimal cel shading, crisp hand-drawn line art, orthographic three-quarter isometric view, centered with generous blank margin, uniform pale cream background, exactly one complete compact early-1900s red cargo lorry, one cab and one short wooden cargo bed, two axles with four wheels, no trailer, no people, no other vehicles, front three-quarter isometric view |
| `issue16-pilot-assets-v3/grass-texture.png` | 16002615 | seamless repeating top-down 2D illustrated grass ground texture, clean graphic game art matching a hand-inked storybook strategy game, crisp dark-green outline details on a few small blades and tufts, flat mid-green fill with subtle lighter and darker green patches, evenly distributed across the entire image edge to edge, perfectly flat overhead view, no visible objects |

The initial direction comparison used seed `16002026` at the same resolution, steps, CFG, sampler, and scheduler. Its pixel-art prompt did not produce true pixel art; those comparison samples are not production assets.

## Curation and Unity import

Generated source images are local ComfyUI outputs, not repository assets. `tools/art/curate_issue16_pilot.py` reproduces the selected crops and outputs:

| Source image | Crop (left, top, right, bottom) |
| --- | --- |
| Town building | `(560, 0, 1024, 400)` |
| Industry building | `(80, 0, 940, 1024)` |
| Cargo lorry | `(210, 660, 690, 1000)` |
| Grass texture | Center-cropped to 2:1, then masked to a diamond |

The selected grass texture and lorry source already had suitable content; the blur came from reducing their curated outputs to 64 px. The source images were retained, and the ground tile and lorry outputs were raised to 128 × 64 px and 128 × 128 px respectively, with matching 128 PPU import settings to preserve their world scale. Direct-generation retries produced sheet-like compositions and were discarded rather than used to replace the suitable sources.

For building and vehicle sprites, the script removes edge-connected flat background, preserves enclosed areas, scales the remaining content to fit within a 2 px transparent margin, and anchors it at the bottom center of a transparent PNG canvas. The ground image is center-cropped to 2:1, resized with Lanczos filtering, and masked into a 128 × 64 px diamond using a 4× mask before downsampling.

Run the curation step with the ComfyUI output directory as the input root:

```text
python tools/art/curate_issue16_pilot.py --input-dir "<ComfyUI output directory>" --output-dir "SekoyaTransit/Assets/_Project/Art/Pilot"
```

The expected input root contains `issue16-pilot-assets-v2/` and `issue16-pilot-assets-v3/`. Do not add generated source sheets, the checkpoint, or temporary review images to Git. Curated PNGs are stored under `Assets/_Project/Art/Pilot/` and are covered by the repository's Git Large File Storage (LFS) PNG rule.

For future iterations, when a generated image misses the required composition or shape, revise the prompt and regenerate rather than repeatedly cropping or heavily modifying an unsuitable result. The current grass tile remains a study derived from a suitable generated texture and masked into a diamond. Direct grass-tile generation attempts produced sheet-like compositions and were discarded; the existing texture source was retained because the reported blur came from downsampling, not unsuitable source content.

`ArtPilotImportSettings` configures the ground tile and lorry as single sprites at 128 PPU and buildings at 64 PPU, with alpha transparency, no mipmaps, bilinear filtering, clamp wrapping, uncompressed texture import, and no non-power-of-two resizing. The ground tile uses a centered pivot; buildings and vehicle use a bottom-center pivot; the mesh type is Full Rect. Unity generates and maintains the `.meta` files.

`ArtPilotSceneBuilder.CreatePreviewScene` creates `ArtPilotPreview.unity`: an 8 × 8 isometric ground grid plus the three object sprites. A fixed-seed selection (`16002618`) chooses each object from spatially separated candidate cells, keeping the preview repeatable while preventing the buildings and vehicle from overlapping. It uses an orthographic camera and sorting order derived from isometric cell coordinates. `ArtPilotSceneBuilder.BuildWebGLPreview` builds only this scene for browser review, without changing the project's configured WebGL compression settings.

Build the preview with Unity 6.3 and serve `SekoyaTransit/Builds/ArtPilotWebGL/` through a loopback-only static server:

```text
Unity.exe -batchmode -nographics -projectPath <SekoyaTransit> -buildTarget WebGL -executeMethod SekoyaTransit.Art.Editor.ArtPilotSceneBuilder.BuildWebGLPreview -logFile <log>
```

Open the server's `index.html` URL in the integrated browser. The Unity scene and WebGL player are the visual references; the exact pilot images have not yet received owner approval.

## Pilot output hashes

| Output | SHA-256 |
| --- | --- |
| `ground_grass_01.png` | `261b26f36eff0b65459aecec935512aad235c4fd42dd777666796da07b558ade` |
| `building_town_shop_01.png` | `35db27f80632e5ae9c709fcda908a6ed333da89c55c1c9a488f5f61a5043b8eb` |
| `building_industry_flour_mill_01.png` | `9fff9a895c951a17917e14c65c3d995fb0cd0570d56073e730b78a6259553e82` |
| `vehicle_road_cargo_lorry_01.png` | `8caf577d4737afcd6c5f6dea8c18c99696d122b972968723080d1ec382149fdf` |

## Validation status

- `python tools/art/test_curate_issue16_pilot.py` using ComfyUI's bundled Python: **3 tests passed**.
- Re-running `curate_issue16_pilot.py` from the recorded source images produced byte-identical outputs; all four hashes matched.
- Unity 6000.3.26f1 generated the updated 8 × 8 preview scene; the subsequent WebGL player build compiled the Editor scripts and succeeded at 73 MB.
- Unity EditMode test runner: **6 passed, 0 failed, 0 skipped** on the current pilot revision.
- Updated Unity WebGL player loaded in the integrated browser and displayed the 8 × 8 ground field with the town building, mill, and lorry separated.
- Owner validation: **ComfyUI asset-generation feasibility accepted; visual quality and production placement are not accepted**.

## Pending decisions

- Improve the generation-to-curation workflow and visual output quality.
- Design and validate production-quality in-game art placement/rendering beyond this diagnostic grid.
- Production atlas/packing conventions and any change to the provisional import settings.

Treat the art and workflow as feasibility-study outputs only. No new package, custom node, or production-scale generation is part of this workshop.

## SVG icon set (Issue #182)

UI icons do not come from the AI pipeline above: they are hand-authored Scalable Vector Graphics (SVG) files, as decided in [ADR 0031](../adr/0031-ui-icons-as-hand-authored-svg.md). Unity imports each one as a UI Toolkit vector image, so it stays sharp at every size.

### Style rules

- `viewBox="0 0 24 24"`, drawn to read at 20–36 px on the dark shell buttons.
- One ink outline: `stroke="#2b1d14"`, `stroke-width="1.5"`, round caps and joins. Thinner (1.25) or thicker (2–4.5) strokes only for inner detail.
- Flat fills from this palette only: cream `#f3e6c8`, red `#c8553d`, orange `#e08a3c`, gold `#e9c046`, green `#8cc65a`, blue `#4f86b0`, sky `#8cc0de`, wood `#9a6334`, light wood `#d19a5b`, steel `#a3adb5`, dark steel `#6b747c`, asphalt `#7d868e`, pink `#e6a39a`, ore `#8a5a48`.
- Basic shapes and paths with presentation attributes only: no `<style>`, CSS classes, `<text>`, filters, or external references, so the Unity SVG importer renders them as authored.

### Files and naming

| Folder under `Assets/_Project/Art/Icons/` | Content | Used by |
| --- | --- | --- |
| `Tools/` | `select`, `road`, `road_station`, `rail`, `rail_station`, `delete` | Build toolbar buttons (USS by element name) |
| `Speed/` | `x1`, `x2`, `x3` | Speed buttons |
| `Panels/` | `vehicles`, `unlocks`, `industries`, `towns`, `finance`, `achievements`, `contracts`, `save_load`, `sound`, `debug` | Top bar panel buttons |
| `Common/` | `dollar`, `cargo_generic`, `close` | Cash readout; icon of a cargo that has no file of its own; close cross of the near full-screen windows |
| `Trophies/` | `trophy_bronze`, `trophy_silver`, `trophy_gold` | Achievement milestones (greyed out by a USS tint until unlocked) |
| `Cargo/` | `<cargo id>.svg`, one per entry of `cargo.json` | Cargo names in the industries, towns, vehicles, contracts, and achievements panels |

### Adding an icon

1. Draw the SVG by the rules above and check it at 24 and 32 px on the button colors.
2. Put it in the right folder; a cargo icon is named exactly after the cargo id.
3. Let Unity import it (`IconSvgImportSettings` sets the vector image type), then run Sekoya Transit / UI / Ensure Game UI Assets so the generated `UI/Generated/CargoIcons.asset` lists a new cargo icon.
4. For a new button, add a USS rule `#<element-name> { background-image: url("/Assets/_Project/Art/Icons/<folder>/<name>.svg"); }`, give the button a localized name (shown in its tooltip), and add the element to `ShellIconAssetsTests`.

## Map art (Issue #69)

The map's art comes from Kenney's Creative Commons Zero (CC0, public domain) packs, not from the AI pipeline above, as decided in [ADR 0032](../adr/0032-map-art-from-kenney-cc0-packs.md), with towns, every chain industry, the vehicles, the stations and the road and rail atlas replaced by original Grok Imagine sprites ([ADR 0035](../adr/0035-original-map-sprites-from-grok-imagine.md)). Credits are listed in [CREDITS.md](../../CREDITS.md).

### What draws what

| Map element | Drawn by | Art |
| --- | --- | --- |
| Terrain | `ChunkedMapView` ground mesh | `Baked/MapGroundAtlas.png` (1152 × 864 px, 8 × 6 cells of 128 px with 8 px padding, tile grid line baked in): `MapTerrainLook` places small sand and earth patches from the world seed (about 10–15% of the tiles), `GroundCell` picks a weighted variant of the kind (cells 0–15) and `FringeMask` adds soft border overlays where a higher kind (grass, then earth, then sand) touches a lower one orthogonally (grass fringe `16 + mask`, earth fringe `32 + mask`; up to two overlay quads per tile). A brown strip (second submesh, grid texture) shows the block sides along the map's front edges. Without a ground atlas the ground falls back to flat Isometric Landscape colors (tiles 067, 059, 083) over the grid texture. |
| Roads, rails, level crossings | `ChunkedMapView` track mesh (one quad per layer per tile) | `Baked/MapTileAtlas.png`: 15 road shapes, 11 rail shapes, and 2 rails-only pieces. `MapTileShapes` picks the cell from the tile's four neighbors; a road or rail station next to the tile counts as a connection. |
| Towns, industries, stations | `MapObjectView` sprites | `building_*.png`: the town sprite (one original sprite, picked by town id), an industry building by industry id (generic building for ids without art), and the road and rail station buildings. |
| Trucks, locomotives, wagons | `MapVehicleView` sprites | `vehicle_<kind>_<heading>.png`, one per heading; a selected vehicle is tinted cyan (the truck or the locomotive; wagons keep their normal color). |

Every layer sorts with `MapSortingOrder`: ground, then tracks, then buildings and vehicles by depth (nearer tiles in front), then highlights and labels on top. The closest camera zoom is limited (orthographic size 4) so a tile is at most about 135 pixels (px) wide on a 1080p screen and the 128 px road and rail cells stay sharp.

### Directions

Kenney's direction letters map onto the grid as N = screen upper-left (+Y), E = upper-right (+X), S = lower-right (−Y), and W = lower-left (−X). In the 3D sources, Unity +Z is N and +X is E. The one remaining 3D source (generic industry) has no heading.

### Files

| Folder under `Assets/_Project/Art/Map/` | Content |
| --- | --- |
| `Source/` | The Kenney files still used: `CityKitIndustrial` (the generic industry FBX model `building-j` and the kit's `colormap.png`, with its license). Editor-only: no scene or player asset references them. |
| `Editor/` | `MapArtBake.shader`, the bake tool's own lit shader. |
| `Baked/` | The PNGs the game uses (committed, Git LFS): baked ones, plus the original Grok Imagine sprites that the bake never rewrites. |
| `MapArtSet.asset`, `MapTileAtlas.mat` | The art set read by the map views, and the atlas material (URP 2D sprite unlit shader). Both are written by the bake tool. |

### Baking

Run Sekoya Transit / Art / Bake Map Art (batchmode: `-executeMethod SekoyaTransit.Presentation.Editor.MapArtBaker.BakeFromBatch`), then rebuild or update the MapPlay scene if `MapArtSet.asset` was created anew. The tool:

- renders the 3D model of the generic industry with an orthographic camera at pitch 30° and yaw 45° (a square tile becomes the 2:1 diamond) and one fixed light, through a command buffer and its own shader, so the result does not depend on the URP 2D renderer;
- bakes the generic industry as a 2x2 block sprite (320 × 400 px canvas, the 2:1 diamond of two tiles, pivot at the block center; towns are 3x3 blocks since Issue #250 and use an original sprite); the town, every industry sprite (all chain industries) and the vehicle sprites (truck, locomotive, wagon; 160 × 128 px, pivot from `MapArtImportSettings`), the two station sprites (160 × 200 px) and the road and rail atlas (`MapTileAtlas.png`, 1088 × 288 px, same cell layout) are original (`MapArtBaker.OriginalSprite` for industries), left as committed and fitted to the block at import (`MapArtImportSettings`: own scale (0.95) and a pivot on the sprite's ground point, so its base lies inside the diamond of its block; a test checks every column);
- writes sprites at 128 pixels per unit (one tile width) with the tile center as pivot (`MapArtImportSettings`), uncompressed with mipmaps.

Re-baking on another graphics card can change pixels slightly; the committed PNGs are the reference. `MapArtAssetsTests` checks every expected sprite, the atlas size, the art set lookups, and that the MapPlay scene uses the art set without referencing the sources.

### Adding art

- **An industry building without an original sprite:** add its FBX (and the kit's color map if it is a new kit) under `Source/`, add an entry to `MapArtBaker.IndustryModels`, re-bake, and credit the pack. Until then the industry shows the generic building.
- **An original sprite:** commit the PNG (320 × 400 px canvas, the block's ground diamond centered on the base) under the existing name in `Baked/`, mark the industry `MapArtBaker.OriginalSprite`, add its pivot to `MapArtImportSettings` (the largest pivot height that keeps the base inside the diamond, as `MapArtAssetsTests` checks) (or raise `MapArtBaker.HouseCount` for another town sprite), and add it to the original sprites in [CREDITS.md](../../CREDITS.md).
