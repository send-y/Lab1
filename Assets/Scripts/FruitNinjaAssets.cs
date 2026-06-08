using UnityEngine;

namespace OneButtonFruitNinja
{
    public class FruitNinjaAssets
    {
        private readonly Sprite _fallbackCircle;

        public FruitNinjaAssets()
        {
            _fallbackCircle = CreateCircleSprite();
        }

        public Sprite GetSprite(FruitKind kind)
        {
            string path = kind switch
            {
                FruitKind.Apple => "Sprites/FruitApple",
                FruitKind.Orange => "Sprites/FruitOrange",
                FruitKind.Lemon => "Sprites/FruitLemon",
                FruitKind.Watermelon => "Sprites/FruitWatermelon",
                FruitKind.Bomb => "Sprites/Bomb",
                _ => null
            };

            Sprite sprite = string.IsNullOrEmpty(path) ? null : Resources.Load<Sprite>(path);
            return sprite != null ? sprite : _fallbackCircle;
        }

        public Sprite GetBackground()
        {
            return Resources.Load<Sprite>("Sprites/Background");
        }

        public Color GetFallbackColor(FruitKind kind)
        {
            return kind switch
            {
                FruitKind.Apple => new Color(0.95f, 0.16f, 0.12f),
                FruitKind.Orange => new Color(1f, 0.55f, 0.08f),
                FruitKind.Lemon => new Color(1f, 0.85f, 0.12f),
                FruitKind.Watermelon => new Color(0.1f, 0.85f, 0.32f),
                FruitKind.Bomb => new Color(0.04f, 0.04f, 0.04f),
                _ => Color.white
            };
        }

        private Sprite CreateCircleSprite()
        {
            const int size = 96;
            Texture2D texture = new(size, size);
            Color clear = new(1f, 1f, 1f, 0f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    texture.SetPixel(x, y, distance < size * 0.45f ? Color.white : clear);
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
