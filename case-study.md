# Case Study: AR for Experiential Marketing

**Alan Eduardo Alvarado — Independent prototype development**

## Business context

A marketing agency was exploring ways to offer clients interactive augmented reality and XR advertising experiences. Rather than begin with a full campaign platform, the collaboration focused on tangible prototypes that could demonstrate how a customer might interact with virtual elements in a physical environment.

## Objective

Build small, functional mobile experiences that could make the concepts understandable to non-technical stakeholders. The game loop explored gamification; the food and smartwatch prototypes explored AR product visualization without committing to a full commercial product.

## Approach and contribution

I independently designed and implemented the software prototypes in Unity and C#. The original ring-based demonstration combines a real camera view with virtual targets, user interaction, a timer and scoring. The archived source also shows a related food-themed variant based on the same gameplay idea, with projectiles, targets, physics and event-driven coordination.

The archived implementation divides responsibilities among gameplay orchestration, projectile creation, target collision handling, timing, event distribution and UI state. This approach allowed the mechanics to be considered separately from the specific visual theme.

### Product visualization and navigation

In addition to the game, the agency collaboration explored AR product previews, including displaying a food item in a real environment and presenting a smartwatch. The author recalls a menu through which users could access multiple AR experiences; the archived source contains a menu scene, scene navigation code and several distinct AR scenes. A single integrated build has not been re-tested.

The original food screenshots show a burger overlay on a physical surface, including placement confirmation and deletion controls. The smartwatch recording shows a virtual product presentation. The product-panel source implements item selection, surface raycasts, placement, touch dragging and two-finger rotation. A separate image-tracking component activates and updates prefabs based on reference-image tracking state.

## Technical evidence

- The game controller exposes configuration for target distance, maximum target count, scan duration, and game duration.
- Projectile creation is triggered by touch input and uses Rigidbody force.
- The controller checks camera frustum visibility and target separation when selecting spawn positions.
- Trigger collisions publish score events, with the source controller adding 15 points per score event.
- UI transitions subscribe to initialization, game-start and game-over events, while the timer publishes lifecycle events.

These behaviors are supported by the archived code; the recorded ring demonstration is earlier evidence of the prototype concept, not verification of the later source revision.

## Outcome and lessons

The collaboration produced working demonstrations but did not progress to a commercial deployment. The primary deliverable was a proof of concept, not a validated advertising campaign.

My contribution was the software prototype itself. This case illustrates translating a business idea into an interactive technical demonstration, using a manageable scope before committing to a larger development effort.

## Evidence

- [Original ring-game video](https://drive.google.com/file/d/1SfoinNRx2miI6huNn7yvVO-8K79OGkg_/view?usp=sharing)
- [Food visualization screenshot](assets/ar-food-visualization.webp)
- [Food placement screenshot](https://drive.google.com/file/d/1C565xZUESjTwe6dvYcxdpFcQA8BySN5V/view?usp=sharing)
- [Smartwatch visualization video](https://drive.google.com/file/d/1CGxlaKIEPsKiOeSi0P7G6Yh94-RSfyw_/view?usp=sharing)
- [Selected source and architecture](docs/technical-notes.md)
