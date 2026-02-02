# Mobile FPS Optimizations Applied

## Script changes (already in code)

1. **MoleController & BombController** – Use `MaterialPropertyBlock` for mask height instead of `renderer.material`. Keeps shared materials and reduces draw calls / memory on mobile.

2. **DifficultyManager** – Difficulty is rechecked every **0.5 s** instead of every frame during play.

3. **ScoreSystem** – Multiplier countdown uses a **coroutine** with `WaitForSeconds` instead of an `Update()` timer, so no per-frame work.

4. **LifelineSystem** – Lifeline drain and UI events run every **0.1 s** instead of every frame, reducing UI updates and CPU.

5. **MoleManager** – `ForceHideActiveMoles()` uses spawners’ cached mole/bomb references and `ForceHideIfActive()` instead of `GetComponentInChildren` in a loop.

6. **MoleController** – `LateUpdate` only runs when the mole is visible (`IsRunning`), and camera-facing is throttled to about **10 Hz** (0.1 s interval).

7. **BoardPlacementController** – Caches `EventSystem.current` when checking pointer-over-UI; early exit when board is already placed.

8. **FXPool** – Return-to-pool checks use **WaitForSeconds(0.08)** instead of `yield return null` every frame, reducing coroutine wakeups.

## Recommended Unity / project settings for phones

- **Edit → Project Settings → Quality**  
  - On mobile quality level: lower shadow distance, disable or reduce soft shadows, reduce resolution if needed.

- **Edit → Project Settings → Player**  
  - **Other Settings → V Sync Count**: “Don’t Sync” or “Every Second V Blank” if you want higher FPS and can tolerate tearing.  
  - **Resolution and Presentation**: consider a lower default resolution for low-end devices.

- **AR**  
  - Reduce max number of AR planes if your AR package allows (fewer planes = less CPU/GPU).

- **URP**  
  - You already have `URP-Performant`; keep it. For mobile, avoid extra full-screen passes and heavy post-processing.

- **Build**  
  - **IL2CPP** and **Strip Engine Code** for smaller, often faster builds.  
  - **Development Build** off for release to avoid debug overhead.

- **DOTween**  
  - In DOTween settings, consider reducing max simultaneous tweens or using a simpler ease where possible to cut CPU.

These script changes plus the settings above should help reduce lag and improve FPS on phones.
