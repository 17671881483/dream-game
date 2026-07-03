using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rect bounds = new Rect(-8f, -4.5f, 16f, 9f);
        [SerializeField] private float smoothTime = 0.08f;

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            var next = new Vector3(target.position.x, target.position.y, transform.position.z);
            next.x = Mathf.Clamp(next.x, bounds.xMin, bounds.xMax);
            next.y = Mathf.Clamp(next.y, bounds.yMin, bounds.yMax);
            transform.position = Vector3.SmoothDamp(transform.position, next, ref velocity, smoothTime);
        }

        public void SetTarget(Transform nextTarget)
        {
            target = nextTarget;
        }

        public void SetBounds(Rect nextBounds)
        {
            bounds = nextBounds;
        }

        public void Snap()
        {
            if (target == null)
            {
                return;
            }

            transform.position = new Vector3(
                Mathf.Clamp(target.position.x, bounds.xMin, bounds.xMax),
                Mathf.Clamp(target.position.y, bounds.yMin, bounds.yMax),
                transform.position.z);
            velocity = Vector3.zero;
        }
    }
}
