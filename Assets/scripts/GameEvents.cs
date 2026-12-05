using System;

public static class GameEvents
{
    public static event Action PlayerCrashed;

    public static void RaisePlayerCrashed() => PlayerCrashed?.Invoke();
}
