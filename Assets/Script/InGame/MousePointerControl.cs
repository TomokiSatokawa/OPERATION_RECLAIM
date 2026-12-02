using UnityEngine;

namespace InGame
{

    public static class MousePointerControl
    {
        public static void Locked()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public static void Free()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public static void SetTexture(Texture2D texture)
        {
            SetTexture(texture, Vector2.zero);
        }

        public static void SetTexture(Texture2D texture, Vector2 hotspot)
        {
            Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
        }
        public static void SetTexture(Texture2D texture, Color color)
        {
            SetTexture(texture, color, Vector2.zero);
        }

        public static void SetTexture(Texture2D texture, Color color, Vector2 hotspot)
        {
            Texture2D coloredTexture = new Texture2D(
                texture.width,
                texture.height,
                TextureFormat.RGBA32,
                false
            );

            Color[] pixels = texture.GetPixels();

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] *= color;
            }

            coloredTexture.SetPixels(pixels);
            coloredTexture.Apply();

            Cursor.SetCursor(coloredTexture, hotspot, CursorMode.Auto);
        }
    }
}