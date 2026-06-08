using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OneButtonFruitNinja
{
    public class FruitItem : MonoBehaviour
    {
        public FruitKind Kind { get; private set; }
        public bool IsSliced { get; private set; }
        public bool IsBomb => Kind == FruitKind.Bomb;
        public bool IsHealingFruit => Kind == FruitKind.Watermelon;

        private SpriteRenderer _renderer;
        private Rigidbody2D _body;

        public void Initialize(FruitKind kind, SpriteRenderer renderer, Rigidbody2D body)
        {
            Kind = kind;
            _renderer = renderer;
            _body = body;
        }

        public void Slice()
        {
            if (IsSliced)
                return;

            IsSliced = true;

            Collider2D itemCollider = GetComponent<Collider2D>();
            if (itemCollider != null)
                itemCollider.enabled = false;

            if (_body != null)
            {
                _body.linearVelocity = new Vector2(Random.Range(-2f, 2f), Random.Range(2f, 4f));
                _body.angularVelocity = Random.Range(-540f, 540f);
            }

            StartCoroutine(PlaySliceAnimation());
        }

        private IEnumerator PlaySliceAnimation()
        {
            float timer = 0f;
            Vector3 startScale = transform.localScale;
            Color startColor = _renderer != null ? _renderer.color : Color.white;
            Color endColor = IsBomb ? Color.red : Color.white;

            while (timer < 0.25f)
            {
                timer += Time.deltaTime;
                float t = timer / 0.25f;
                transform.localScale = Vector3.Lerp(startScale, startScale * 1.45f, t);

                if (_renderer != null)
                    _renderer.color = Color.Lerp(startColor, endColor, t);

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
