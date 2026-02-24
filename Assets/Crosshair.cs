using UnityEngine;

public class Crosshair : MonoBehaviour
{
    public float size = 10f;
    public Color color = Color.green;

    private void OnGUI()
    {
        GUI.color = color;

        float xMin = (Screen.width /2) - (size / 2);
        float yMin = (Screen.height / 2) - (size / 2);

        GUI.DrawTexture(new Rect(xMin, yMin, size, 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(xMin + size/2, yMin - size/2, 2, size), Texture2D.whiteTexture);
    }
}
