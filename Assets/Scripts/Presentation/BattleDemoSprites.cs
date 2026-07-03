using UnityEngine;

namespace CultivationGame.Presentation
{
    public static class BattleDemoSprites
    {
        private static Sprite solidSprite;

        public static Sprite SolidSprite
        {
            get
            {
                if (solidSprite == null)
                {
                    var texture = new Texture2D(8, 8, TextureFormat.RGBA32, false)
                    {
                        filterMode = FilterMode.Point,
                        wrapMode = TextureWrapMode.Clamp
                    };

                    var pixels = new Color32[64];
                    for (var i = 0; i < pixels.Length; i++)
                    {
                        pixels[i] = Color.white;
                    }

                    texture.SetPixels32(pixels);
                    texture.Apply();
                    solidSprite = Sprite.Create(texture, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8);
                    solidSprite.name = "RuntimeSolidPixelSprite";
                }

                return solidSprite;
            }
        }
    }
}
