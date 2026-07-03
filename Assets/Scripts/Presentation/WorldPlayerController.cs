using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class WorldPlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private Rect bounds = new Rect(-7.5f, -4.2f, 15f, 8.4f);
        [SerializeField] private SpriteRenderer spriteRenderer;

        private bool movementEnabled = true;
        private Vector2 facing = Vector2.down;

        public Vector2 Facing => facing;
        public bool MovementEnabled => movementEnabled;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void Update()
        {
            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            ApplyMoveInput(input, Time.deltaTime);
        }

        public void ApplyMoveInput(Vector2 input, float deltaTime)
        {
            if (!movementEnabled)
            {
                return;
            }

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            if (input.sqrMagnitude > 0.01f)
            {
                facing = input;
                transform.position += new Vector3(input.x, input.y, 0f) * moveSpeed * deltaTime;
                ClampToBounds();
                UpdateFacingVisual(input);
            }
        }

        public void SetBounds(Rect nextBounds)
        {
            bounds = nextBounds;
            ClampToBounds();
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
        }

        public void WarpTo(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            ClampToBounds();
        }

        private void ClampToBounds()
        {
            var position = transform.position;
            position.x = Mathf.Clamp(position.x, bounds.xMin, bounds.xMax);
            position.y = Mathf.Clamp(position.y, bounds.yMin, bounds.yMax);
            transform.position = position;
        }

        private void UpdateFacingVisual(Vector2 input)
        {
            if (spriteRenderer == null)
            {
                return;
            }

            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                spriteRenderer.flipX = input.x < 0f;
            }
        }
    }
}
