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
            Cursor.SetCursor(texture,Vector2.zero, CursorMode.Auto);
        }

        public static void SetTexture(Texture2D texture, Color color)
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

            Cursor.SetCursor(
                coloredTexture,
                Vector2.zero,
                CursorMode.Auto
            );
        }
    }
}