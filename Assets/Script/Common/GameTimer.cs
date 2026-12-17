using UnityEngine;

public static class GameTimer
{
   public static float TimeScale = 1f;
   public static float DeltaTime => Time.deltaTime * TimeScale;
   public static float FixedDeltaTime => Time.fixedDeltaTime * TimeScale;
}
