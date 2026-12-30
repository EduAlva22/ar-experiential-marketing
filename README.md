# AR Experiential Marketing Prototype

**Unity · C# · Mobile AR · Gamification · Proof of Concept**

An independently developed augmented reality prototype, created in collaboration with a marketing agency to explore how interactive, game-like experiences could support advertising and brand engagement.

**Author:** Alan Eduardo Alvarado | Original demonstration recorded in October 2023; archived source committed in February 2025.

## Demonstration

[▶ Watch the original AR gameplay demonstration (28 seconds)](https://drive.google.com/file/d/1SfoinNRx2miI6huNn7yvVO-8K79OGkg_/view?usp=sharing)

The recording shows the ring-based concept in a real outdoor environment, with a countdown and a live score. The archived code contains a related, food-themed projectile-and-target variant; it should not be treated as an exact copy of the recorded build.

## Project highlights

- Mobile AR gameplay using Unity's AR Foundation and XR stack.
- Touch-driven projectile interaction with Unity Rigidbody physics.
- Camera-relative target placement, view-frustum checks, and target separation.
- Event-driven gameplay, timer, scoring, and UI state transitions.
- Configurable game duration, target range, and target count.

## Explore the work

| Resource | Purpose |
| --- | --- |
| [Case study](case-study.md) | Business context, technical decisions, scope and personal contribution |
| [Technical notes](docs/technical-notes.md) | Architecture, source version, dependencies, and reconstruction requirements |
| [Game controller](source-snapshot/Assets/Resources/Scripts/GameController.cs) | Target spawning, scoring, and game lifecycle |
| [Ball manager](source-snapshot/Assets/Resources/Scripts/BallManager.cs) | Mobile touch input and projectile physics |
| [Event bus](source-snapshot/Assets/Resources/Scripts/EventtBus/EventBus.cs) | Event distribution among gameplay and UI components |
| [Interactive scene](source-snapshot/Assets/Scenes/InteractiveScene.unity) | Original Unity scene serialization |
| [Original package manifest](source-snapshot/Packages/manifest.json) | Unity dependencies and versions |

## Status and scope

This is a **curated historical source snapshot**, not a self-contained, runnable Unity distribution. Original gameplay scripts, selected scenes and prefab definitions, metadata and dependency configuration are included without rewriting their logic. Unrelated campaign assets, third-party binaries, generated project files and the old Git history are not redistributed. Some serialized references depend on omitted original assets; see the technical notes before attempting a build.

The original prototype was functional and demonstrated on a mobile device, but did not become a commercial product. No campaign performance, sales, or user-engagement outcomes are claimed. The complete original project remains private.

Documentation was prepared with AI assistance based on the author's account, original code, and recorded demonstration. Third-party software and assets retain their respective terms; no license to redistribute them is asserted.
