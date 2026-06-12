using UnityEngine;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CleanupScene()
    {
        foreach (MonoBehaviour component in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (component != null && component.GetType().Name == "BirdSpriteAnim")
            {
                Object.Destroy(component);
            }
        }
    }
}
