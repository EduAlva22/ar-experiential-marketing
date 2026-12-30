# Technical Notes

## Source provenance

The original recorded demonstration is dated October 28, 2023 (recording filename). The archived Unity repository's selected revision is `037a1f96cc0fe6fab0ef48039b43e4d228014f70` (February 24, 2025). All 65 selected source, metadata and configuration files retain their original Git blob hashes. No original application logic was rewritten. Additional visual evidence from January 2024 documents the product visualization prototypes.

The original source spans more than one agency prototype. This portfolio focuses on the interactive mini-game, product display panel and reference-image tracking. Other unrelated scenes, third-party models, textures, imported samples, plugin binaries, caches and IDE files are not included.

## Architecture

```mermaid
flowchart TD
    A[Mobile touch input] --> B[BallManager]
    B --> C[Rigidbody projectile]
    C --> D[PotReact trigger]
    D --> E[EventBus: ScoreAdd]
    E --> F[GameController: score]
    F --> G[Score UI]
    H[Cronometro] --> I[EventBus: OnGame / GameOver]
    I --> F
    I --> J[CanvasManager]
    F --> K[Camera-relative target spawning]
```

| Component | Responsibility |
| --- | --- |
| `GameController` | Initialization, lifecycle, target placement, scoring, target cleanup |
| `BallManager` | Touch input, projectile instantiation and force |
| `PotReact` | Tagged-object collision and score event |
| `Cronometro` | Countdown and lifecycle event publication |
| `EventBus` / `OnEvent` | Typed event routing and event payloads |
| `CanvasManager` / `CanvasGroupUtils` | Scan, game and final UI transitions |
| `DestroyBall`, `PauseMenu`, `MenuPrincipal` | Supporting cleanup, menu animation and scene navigation |

## Product visualization and image tracking

| Component | Responsibility |
| --- | --- |
| `Item`, `DataManager`, `ItemButtonManager` | ScriptableObject product information, dynamic menu buttons, model instantiation |
| `GameManagerPanel`, `UIManager` | Menu, product selection and AR placement screen transitions |
| `ARInterectationManager` | Plane raycast, UI and 3D hit testing, dragging, two-finger rotation, placement and deletion |
| `PlaneManager` | Detected-plane handling and model placement |
| `MultipleImageTracking` | Reference-image name to prefab mapping, tracking-state visibility and position updates |
| `MenuPrincipal` | Scene navigation via Unity SceneManager |

Preserved scenes include `PanelScene.unity` and `ManoScene.unity`. The evidence supports multiple AR concepts; neither the exact integrated menu build nor the specific mapping of the smartwatch recording to a source revision was verified. Product models and reference images are not redistributed.

## Original toolchain

| Component | Version |
| --- | --- |
| Unity Editor | 2022.3.16f1 |
| AR Foundation | 5.1.1 |
| ARCore XR Plugin | 5.1.1 |
| ARKit XR Plugin | 5.1.1 |
| XR Interaction Toolkit | 2.5.2 |
| XR Plugin Management | 4.4.0 |
| Universal Render Pipeline | 14.0.9 |
| Input System | 1.7.0 |
| TextMesh Pro | 3.0.6 |

See the preserved [package manifest](../source-snapshot/Packages/manifest.json) and [lockfile](../source-snapshot/Packages/packages-lock.json). Some source files also reference DOTween; the original project included it as an imported plugin, but it is not redistributed here.

## Building a complete version

This repository is for source review and demonstration, not a ready-to-build release. To reproduce the archived project, obtain the complete original Unity project from the author, with its licensed dependencies and asset references intact. Restore the omitted materials, models, images, prefabs, imported template assets, XR and project settings, and DOTween as required. Open the full project using Unity 2022.3.16f1, load the relevant original scene (`InteractiveScene.unity`, `PanelScene.unity` or `ManoScene.unity`), configure the appropriate mobile XR provider, and deploy to a compatible AR device.

The preserved `InteractiveScene` uses a later food-themed fork of the original mechanics: the scripted collider uses a `RawWings` tag and target-related logic uses a `Pot` tag; the original ring and ball prefab definitions are included as additional historical source evidence. The prefab definitions reference visual assets not present in this snapshot. The main menu scene may also refer to other omitted scenes.

A new build was not performed for this portfolio. The linked 2023 gameplay recording and January 2024 screenshots/video are the historical execution evidence, while the 2025 snapshot demonstrates the archived implementation.

## Known limitations in the historical implementation

- The event bus subscribes and unsubscribes using separate lambda instances; subscriptions may not be removed as intended.
- The target placement loop has no maximum attempt count.
- The menu pause script toggles an animation and state variable but does not itself stop the game timer.

These are static code observations, not new device-test results. They are retained as-is rather than silently refactoring a historical prototype.
