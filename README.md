# AR Experiential Marketing Prototype

**Unity · C# · Mobile AR · Gamification · Proof of Concept**

A collection of independently developed mobile augmented reality prototypes, created in collaboration with a marketing agency to explore interactive advertising, gamification, and product visualization.

**Author:** Alan Eduardo Alvarado | Demonstrations from October 2023 and January 2024; archived source committed in February 2025.

## Demonstrations

[▶ Watch the original AR gameplay demonstration (28 seconds)](https://drive.google.com/file/d/1SfoinNRx2miI6huNn7yvVO-8K79OGkg_/view?usp=sharing)

The recording shows the ring-based concept in a real outdoor environment, with a countdown and a live score. The archived code contains a related, food-themed projectile-and-target variant; it should not be treated as an exact copy of the recorded build.

### AR product visualization — food

<img src="assets/ar-food-visualization.webp" alt="Original mobile AR screenshot showing a virtual burger on a physical desk" width="260">

[Additional screenshot — burger placement and confirmation controls](https://drive.google.com/file/d/1C565xZUESjTwe6dvYcxdpFcQA8BySN5V/view?usp=sharing)

This prototype explores an interactive restaurant menu or product showcase, using a 3D food model in the camera view. The archived product-panel code supports item selection, placement on detected planes, dragging, rotation and deletion.

### AR product visualization — smartwatch

[▶ Watch the smartwatch visualization (10 seconds)](https://drive.google.com/file/d/1CGxlaKIEPsKiOeSi0P7G6Yh94-RSfyw_/view?usp=sharing)

A separate demonstration shows a virtual smartwatch with product elements overlaid on a real scene. The archived project also contains image-tracking logic. The recording is evidence of the concept, not proof of an exact match to the preserved source revision.

## Project highlights

- Mobile AR gameplay using Unity's AR Foundation and XR stack.
- Touch-driven projectile interaction with Unity Rigidbody physics.
- Camera-relative target placement, view-frustum checks, and target separation.
- Event-driven gameplay, timer, scoring, and UI state transitions.
- Configurable game duration, target range, and target count.
- Product selection and AR plane-based placement, touch manipulation, and confirmation/deletion controls.
- Image-tracking logic and scene navigation for multiple AR experiences.

## Explore the work

| Resource | Purpose |
| --- | --- |
| [Case study](case-study.md) | Business context, technical decisions, scope and personal contribution |
| [Technical notes](docs/technical-notes.md) | Architecture, source version, dependencies, and reconstruction requirements |
| [Game controller](source-snapshot/Assets/Resources/Scripts/GameController.cs) | Target spawning, scoring, and game lifecycle |
| [Ball manager](source-snapshot/Assets/Resources/Scripts/BallManager.cs) | Mobile touch input and projectile physics |
| [Event bus](source-snapshot/Assets/Resources/Scripts/EventtBus/EventBus.cs) | Event distribution among gameplay and UI components |
| [Interactive scene](source-snapshot/Assets/Scenes/InteractiveScene.unity) | Original Unity scene serialization |
| [Product placement controller](source-snapshot/Assets/Resources/Scripts/Panel/ARInterectationManager.cs) | AR raycasts, touch manipulation, placement and deletion |
| [Product panel scene](source-snapshot/Assets/Scenes/PanelScene.unity) | Original product visualization scene |
| [Image tracking](source-snapshot/Assets/Resources/Scripts/Image%26Hand/MultipleImageTracking.cs) | Reference-image-based object activation and updates |
| [Original package manifest](source-snapshot/Packages/manifest.json) | Unity dependencies and versions |

## Status and scope

This is a **curated historical source snapshot**, not a self-contained, runnable Unity distribution. Original gameplay, product-panel and image-tracking scripts, selected scenes and prefab definitions, metadata and dependency configuration are included without rewriting their logic. Unrelated campaign assets, third-party binaries, generated project files and the old Git history are not redistributed. Some serialized references depend on omitted original assets; see the technical notes before attempting a build.

The original prototypes were functional and demonstrated on a mobile device, but did not become a commercial product. No campaign performance, sales, or user-engagement outcomes are claimed. The complete original project remains private.

Documentation was prepared with AI assistance based on the author's account, original code, and recorded demonstration. Third-party software and assets retain their respective terms; no license to redistribute them is asserted.
