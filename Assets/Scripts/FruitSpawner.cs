using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OneButtonFruitNinja
{
    public class FruitSpawner
    {
        private const float BottomLimit = -6.2f;
        private const float SpawnHalfWidth = 2.35f;

        private readonly List<FruitItem> _items = new();
        private readonly OneButtonFruitNinjaGame _game;
        private readonly FruitNinjaAssets _assets;
        private float _spawnTimer;

        public FruitSpawner(OneButtonFruitNinjaGame game, FruitNinjaAssets assets)
        {
            _game = game;
            _assets = assets;
        }

        public void Reset()
        {
            ClearItems();
            _spawnTimer = 0.4f;
        }

        public void Tick(int score)
        {
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                SpawnItem(PickKind());
                float difficulty = Mathf.Clamp01(score / 25f);
                _spawnTimer = Random.Range(0.55f, 0.95f) - difficulty * 0.25f;
            }

            CleanupMissedItems();
        }

        public void ClearItems()
        {
            foreach (FruitItem item in _items)
            {
                if (item != null)
                    Object.Destroy(item.gameObject);
            }

            _items.Clear();
        }

        private FruitKind PickKind()
        {
            float roll = Random.value;
            if (roll < 0.16f) return FruitKind.Bomb;
            if (roll < 0.28f) return FruitKind.Watermelon;
            if (roll < 0.52f) return FruitKind.Apple;
            if (roll < 0.76f) return FruitKind.Orange;
            return FruitKind.Lemon;
        }

        private void SpawnItem(FruitKind kind)
        {
            GameObject itemObject = new(kind.ToString());
            itemObject.transform.position = new Vector3(Random.Range(-SpawnHalfWidth, SpawnHalfWidth), BottomLimit, 0f);

            SpriteRenderer renderer = itemObject.AddComponent<SpriteRenderer>();
            renderer.sprite = _assets.GetSprite(kind);
            renderer.color = _assets.HasCustomSprite(kind) ? Color.white : _assets.GetFallbackColor(kind);
            renderer.sortingOrder = kind == FruitKind.Bomb ? 4 : 3;
            itemObject.transform.localScale = Vector3.one * GetScaleForSprite(renderer.sprite, kind);

            CircleCollider2D collider = itemObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;

            Rigidbody2D body = itemObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 1f;
            body.linearVelocity = new Vector2(Random.Range(-2.6f, 2.6f), Random.Range(9f, 12f));
            body.angularVelocity = Random.Range(-220f, 220f);

            FruitItem item = itemObject.AddComponent<FruitItem>();
            item.Initialize(kind, renderer, body);
            _items.Add(item);
        }

        private float GetScaleForSprite(Sprite sprite, FruitKind kind)
        {
            float targetSize = kind switch
            {
                FruitKind.Bomb => 0.9f,
                FruitKind.Watermelon => 1.05f,
                _ => Random.Range(0.75f, 0.95f)
            };

            if (sprite == null)
                return targetSize;

            float spriteSize = Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
            return spriteSize > 0f ? targetSize / spriteSize : targetSize;
        }

        private void CleanupMissedItems()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                FruitItem item = _items[i];
                if (item == null)
                {
                    _items.RemoveAt(i);
                    continue;
                }

                if (!item.IsSliced && !item.IsBomb && item.transform.position.y < BottomLimit)
                {
                    _game.MissFruit();
                    Object.Destroy(item.gameObject);
                    _items.RemoveAt(i);
                }
                else if (item.transform.position.y < BottomLimit - 1.5f)
                {
                    Object.Destroy(item.gameObject);
                    _items.RemoveAt(i);
                }
            }
        }
    }
}
