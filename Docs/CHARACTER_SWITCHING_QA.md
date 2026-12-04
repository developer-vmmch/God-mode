# CHARACTER SWITCHING QA REPORT
**Components:** `CharacterSwitchManager.cs`, `CharacterSelectionWheel.cs`, `CinematicManager.cs`  

- **TimeScale & Physics Timestep Safety:** `CharacterSelectionWheel` now scales `Time.fixedDeltaTime = _defaultFixedDeltaTime * 0.2f` on open and restores both `Time.timeScale = 1.0f` and `Time.fixedDeltaTime` on confirm, `CancelWheel()` (`Escape`), `OnDisable()`, and `OnApplicationPause(true)`.
- **State Isolation & Motion Reset:** Outgoing characters save health/energy/position/mode and call `CentralizedPlayerController.ResetMotion()`.
- **Cutscene Skip Guard:** `CinematicManager.FadeOutRoutine()` waits 1 frame (`yield return null`) before restoring `InputContext.Gameplay` so skip keys (`Space`/`Enter`) cannot trigger jump on the same frame.
- **Pending Runtime Playtest:** Live PlayMode execution pending Unity Hub license activation.
