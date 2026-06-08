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
            string path = GetSpritePath(kind);

            Sprite sprite = string.IsNullOrEmpty(path) ? null : LoadSprite(path);
            return sprite != null ? sprite : _fallbackCircle;
        }

        public bool HasCustomSprite(FruitKind kind)
        {
            string path = GetSpritePath(kind);
            return !string.IsNullOrEmpty(path) && LoadSprite(path) != null;
        }

        public Sprite GetBackground()
        {
            return LoadSprite("Sprites/background");
        }

        private Sprite LoadSprite(string path)
        {
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite != null)
                return sprite;

            Sprite[] sprites = Resources.LoadAll<Sprite>(path);
            return sprites != null && sprites.Length > 0 ? sprites[0] : null;
        }

        private string GetSpritePath(FruitKind kind)
        {
            return kind switch
            {
                FruitKind.Apple => "Sprites/apple",
                FruitKind.Orange => "Sprites/orange",
                FruitKind.Lemon => "Sprites/lemon",
                FruitKind.Watermelon => "Sprites/watermelon",
                FruitKind.Bomb => "Sprites/bomb",
                _ => null
            };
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
