# Cut and Rope

A physics-based mobile puzzle game made with Unity. Cut the rope, let the balls drop through multiplier gates, and fill the cup before time runs out.

![Gameplay](docs/gameplay.gif)

## How it plays

1. **Cut the rope** to release the balls.
2. Balls fall through **gates**:
   - `+N` adds N balls to the current count.
   - `xN` multiplies the current count by N.
3. Balls that reach the **cup** are counted (`Count / Target`).
4. After the first ball lands, a timer starts. When it runs out, the level is a **Win** if the cup holds enough balls, otherwise a **Lose**.

## Technical overview

- **Engine:** Unity `[version]`, Universal Render Pipeline (Low / Medium / High quality tiers)
- **Rope physics:** Obi Rope `[version]`
- **Libraries:** DOTween, TextMeshPro
- **Platform:** Android (native vibration wrapper via JNI)

### Code structure

| Script | Responsibility |
|---|---|
| `GameManager` | Game state (`Play / Pause / Win / Lose`), ball registry, win/lose resolution. Publishes `OnStageChanged`, so UI reacts to events instead of polling every frame. |
| `Gates` | Add / multiply gates. Spawns balls on a spiral around the exit point so they never overlap. One-shot trigger: only the first ball in a physics step opens it. |
| `Counter` | Cup logic. Counts balls, starts the level timer on the first ball. |
| `Ball` | Registers itself with `GameManager`, plays impact sounds. |
| `Curve` | Cubic Bezier mover for moving obstacles, with Gizmo preview in the editor. |
| `PauseManager` | Win / Lose screens, restart and next-level flow. |
| `Vibration` | Android haptics wrapper. |

### Design decisions

- **Event-driven state.** `GameManager.CurrentStage` is set once and locked; Win/Lose can never fire twice.
- **No per-frame searches.** Ball counting uses a registry (`RegisterBall` / `UnregisterBall`), not `FindGameObjectsWithTag` in `Update`.
- **URP-safe shader access.** Gate tint reads `_BaseColor` with a fallback to `_Color`, and uses `sharedMaterial` so no material instance is created per gate.
- **Correct Bezier.** `B(t) = (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t) t^2 P2 + t^3 P3`, advanced by `t += speed * deltaTime`.

## Getting started

1. Clone the repo.
2. Open it with Unity `[version]` through Unity Hub.
3. Import **Obi Rope** from the Asset Store (paid asset, not included in this repository).
4. Open `Assets/Scenes/[SceneName]` and press Play.

## Project structure

```
Assets/
  Scripts/        gameplay scripts
  Scenes/         levels
  Settings/       URP assets
docs/
  gameplay.gif
```

## Roadmap

- [ ] Object pooling for balls (replace `Instantiate` / parking balls out of view)
- [ ] Single `AudioManager` with throttled playback
- [ ] ScriptableObject-based level and gate configuration
- [ ] Profiler comparison (500 balls): FPS, GC alloc per frame, CPU ms
- [ ] Dedicated `RopeCutter` component and Obi solver tuning for mobile
- [ ] Haptics on win / lose

## Author

**Fatih Keleş**: Unity and React Native developer
[LinkedIn](https://linkedin.com/in/fatih-keles) · [GitHub](https://github.com/fatihkeless)
