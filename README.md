# E-JET (Unity 6 rebuild)

A one-touch arcade survival game: hold to fly your jetpack, release to fall, and dodge waves of rockets for as long as your fuel lasts.

I first made E-JET solo in 2019. In 2026 I moved it to **Unity 6.3** and rebuilt the code with modern patterns: state machines, events, object pooling, ScriptableObjects and the new Input System.

- ▶️ **Gameplay video:** https://www.youtube.com/watch?v=mfz2f2s99vA
- 🎮 **Play the original:** https://single-mark-desk.itch.io/e-jet
- 🗂️ **Original 2019 code:** https://github.com/PANENDRAOMMINA/E-JET
- 🌐 **Portfolio:** https://panendraommina.github.io

## Credits

**Panendra Ommina** (solo): all code in C#, 2D art in Inkscape, music in Bosca Ceoil.

## How I built this

- **2019 original:** I wrote the whole game myself: code, art and music. That version is in my [original E-JET repository](https://github.com/PANENDRAOMMINA/E-JET), with commits from 2020.
- **2026 rebuild:** I used Claude (Anthropic's AI assistant) as a **tutor** to learn modern Unity patterns: state machines, events, object pooling, ScriptableObjects, the new Input System and `Awaitable`. After each topic, I applied it to E-JET myself.
- About **70%** of the code is still my original code, and about **30%** is code I reworked after those lessons.
- Each lesson is its own commit (for example *"Lesson 5: Object Pooling for spawner System"*), so you can follow every change step by step.
- This README was written with help from Claude, which is why its commit lists Claude as a co-author.

## Controls

| Input | Action |
|---|---|
| Hold mouse button or touch | Fly up (uses fuel) |
| Release | Fall (fuel refills while grounded) |

## What changed in the 2026 rebuild

| Before (2019) | After (2026) | Code |
|---|---|---|
| Jetpack logic spread across flags | A three-state machine: Grounded, Thrusting, Falling | [`jetpacker.cs`](Assets/scripts/gamescenescripts/jetpacker.cs) |
| Game-over code copied into six enemy scripts | One `PlayerCrashed` event; a single handler reacts to it | [`GameEvents.cs`](Assets/scripts/GameEvents.cs), [`GameOverHandler.cs`](Assets/scripts/GameOverHandler.cs) |
| A new rocket created and destroyed every spawn | Object pool that reuses switched-off rockets | [`spawner.cs`](Assets/scripts/gamescenescripts/spawner.cs) |
| Straight-rocket speed hard-coded in the scripts | Speed stored in a `RocketSettings` ScriptableObject, shared by the game and tutorial rockets | [`RocketSettings.cs`](Assets/scripts/RocketSettings.cs) |
| Old Input Manager | New Input System (mouse and touch use the same code) | [`jetpacker.cs`](Assets/scripts/gamescenescripts/jetpacker.cs) |
| Coroutine timers in the loading scene | `Awaitable` with a cancellation token | [`loadingscene1.cs`](Assets/scripts/loading%20scene/loadingscene1.cs) |
| Unity 2019 project with AdMob | Unity 6.3, AdMob and old Play Services removed, all warnings fixed | |

The problems I hit during the migration, and how I fixed them, are logged in [`Things i googled.txt`](Things%20i%20googled.txt).

## Systems

| System | What it does | Code |
|---|---|---|
| Jetpack | State machine, fuel drain and refill, physics in `FixedUpdate` | [`jetpacker.cs`](Assets/scripts/gamescenescripts/jetpacker.cs), [`loadingbar.cs`](Assets/scripts/gamescenescripts/loadingbar.cs) |
| Rocket waves | Four hand-timed phases, each faster and denser than the last | [`spawner.cs`](Assets/scripts/gamescenescripts/spawner.cs) |
| Enemies | Straight rockets, dashing rockets, circling firework rockets, pushers, poles, moving platforms | [`enemies/`](Assets/scripts/gamescenescripts/enemies) |
| Game over | Listens for `PlayerCrashed`, plays the game-over animation and sound | [`GameOverHandler.cs`](Assets/scripts/GameOverHandler.cs) |
| Tutorial | Its own jetpack and spawner, using the same state machine | [`tutorial script/`](Assets/scripts/tutorial%20script) |
| UI and audio | Menus, pause, settings, score, danger warnings, audio manager | [`menuscript/`](Assets/scripts/menuscript), [`Audio Manager/`](Assets/scripts/Audio%20Manager) |

## Core problem: the jetpack state machine

The whole game is one button, so the jetpack has to feel exactly right. `Update` reads input and ground contact every frame and decides whether to change state; every change goes through one `ChangeState` function, which also turns the thrust effect on or off. The physics runs separately in `FixedUpdate`, so flight feels the same at any frame rate.

## Hardest problem: the circling firework rocket

I wanted a rocket that flies in, loops around a point and flies back out. When it reaches a trigger marker it switches to circle mode: each frame it increases an angle, uses `Sin` and `Cos` to place itself on a circle around a fixed point, and rotates its sprite to match. When the loop is done, it flies back the other way.

See `changerotation()` in [`fireworks.cs`](Assets/scripts/gamescenescripts/enemies/fireworks.cs).

## Open the project

1. Install **Unity 6000.3.29f1** (Unity 6.3).
2. In Unity Hub, choose **Add project from disk** and select this folder.
3. Open `Assets/Scenes/MENU.unity` and press Play.

## Third-party code and assets

- [`viewportHandler.cs`](Assets/scripts/Camera/viewportHandler.cs) by Marcel Căşvan (MIT licence): keeps the camera fitted to different screen sizes.
- Fonts: Montserrat Alternates and Digital-7.
- TextMesh Pro (Unity).
