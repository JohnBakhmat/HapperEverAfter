using UnityEngine;

namespace Player {
    public class PlayerShadow : MonoBehaviour
    {
        [SerializeField]
        private Shadow shadow;

        [SerializeField]
        private LayerMask groundLayerMask;

        [SerializeField]
        private float maxWidth = 1.5f;

        [SerializeField]
        private PlayerStealth player;

        private void Update()
        {
            if (!player.IsHidden)
            {
                CastShadow();
            }
        }

        private void CastShadow()
        {
            var ray = Physics2D.Raycast(transform.position, Vector2.down, 100, groundLayerMask);
            var vectorLeft30Deg = Quaternion.Euler(0, 0, 30) * Vector2.down;
            var vectorRight30Deg = Quaternion.Euler(0, 0, -30) * Vector2.down;
            var leftRay = Physics2D.Raycast(transform.position, vectorLeft30Deg, 100, groundLayerMask);
            var rightRay = Physics2D.Raycast(
                transform.position,
                vectorRight30Deg,
                100,
                groundLayerMask
            );

            if (ray.collider)
            {
                var centerHit = ray.point;
                var leftHit = leftRay.point;
                var rightHit = rightRay.point;

                var distance = Vector2.Distance(transform.position, centerHit);
                var width = maxWidth / distance;

                shadow.SetActive(width > 0.5f);

                shadow.transform.localScale = new Vector3(width, 1, 1);
                shadow.transform.position = ray.point;
                shadow.transform.rotation = GetRotation(leftHit, centerHit, rightHit);
            }
        }

        public void SetActive(bool value)
        {
            shadow.SetActive(value);
        }

        Quaternion GetRotation(Vector2 left, Vector2 center, Vector2 right)
        {
            if (left.y == right.y)
            {
                return Quaternion.Euler(0, 0, 0);
            }

            Vector2 leftHit,
                rightHit;

            if (right.y < center.y)
            {
                leftHit = left;
                rightHit = center;
            }
            else
            {
                leftHit = center;
                rightHit = right;
            }

            var oposite = leftHit.y - rightHit.y;
            var adjacent = leftHit.x - rightHit.x;

            var angle = Mathf.Atan(oposite / adjacent) * Mathf.Rad2Deg;

            return Quaternion.Euler(0, 0, angle);
        }
    }
}
