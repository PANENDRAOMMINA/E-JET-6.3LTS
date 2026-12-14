using UnityEngine;



public static class GameBootStrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    
    static void Init()
    {
        Application.targetFrameRate = 60;
    }
}
