using UnityEngine;

public class GameBounds : MonoBehaviour
{
    public static float CalculateCeilingY()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            return 3f;
        }

        Vector3 top = camera.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f));
        return top.y + 0.15f;
    }
}
