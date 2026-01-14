# Gamenator FPS Monitor

Unity-ready FPS monitoring with a clean core layer (no Unity dependencies) and a thin MonoBehaviour wrapper.

## Features
- Core FPS calculator and threshold monitor
- Optional threshold alerts when FPS stays below a limit
- Unity MonoBehaviour wrapper with Inspector-friendly settings
- Edit-mode tests for core logic

## Install
- Copy this repository into your project.

## Usage
1. Add `FpsController` to a GameObject (for example, in your bootstrap scene).
2. Configure update interval and thresholds in the Inspector.
3. Subscribe to `ThresholdReached` or `SnapshotUpdated`.

```csharp
using Gamenator.Performance.Fps;
using Gamenator.Performance.Fps.Unity;
using UnityEngine;

public sealed class FpsHud : MonoBehaviour
{
    [SerializeField] private FpsController _controller;

    private void Awake()
    {
        _controller.ThresholdReached += OnFpsThresholdReached;
        _controller.SnapshotUpdated += OnSnapshotUpdated;
    }

    private void OnSnapshotUpdated(FpsSnapshot snapshot)
    {
        Debug.Log(snapshot.CurrentFps);
    }
}
```

## Structure
- `Runtime/Core`: Pure C# core (no Unity dependencies)
- `Runtime/Unity`: MonoBehaviour wrapper and Unity-specific helpers
- `Tests/Editor`: Edit-mode unit tests

## Namespaces
- Core: `Gamenator.Performance.Fps`
- Unity wrapper: `Gamenator.Performance.Fps.Unity`

## Notes
- `FpsController` can optionally use `DontDestroyOnLoad`.
- Threshold monitoring respects application focus.
- Use `StartMonitoring()` / `StopMonitoring()` to toggle updates at runtime.
- Avoid `FindObjectOfType` for runtime access; cache or inject the controller reference at creation time.
- Memory metrics are intentionally kept out of the FPS package; consider a separate memory monitor if needed.
