using UnityEngine;

public class EyeballDetection : MonoBehaviour
{
    private PlayerDetection playerDetection = new PlayerDetection();

    [SerializeField]
    private float rayAngle = 30f;

    [SerializeField]
    private int rayCount = 10;

    [SerializeField]
    private Vector2 mainRay;

    [SerializeField]
    private float rayDistance = 10f;

    [SerializeField]
    private float detectionAmount = 0.1f;

    [SerializeField]
    private float detectionAmountGain = 0.2f;

    private void CastDetectionRays()
    {
        var halfAngle = rayAngle / 2f;

        var startAngle = -halfAngle;

        var angleStep = rayAngle / rayCount;

        var angle = startAngle;
        var list = new System.Collections.Generic.List<float>();
        for (var i = 0; i <= rayCount; i++)
        {
            var direction = Quaternion.Euler(0f, 0f, angle) * mainRay;

            //Dependting on i detectionPower should increase till the middle and then decrease
            var detectionPower =
                ((rayCount / 2) - Mathf.Abs(i - (rayCount / 2))) * detectionAmountGain;
            list.Add(detectionPower);

            var rayDetectionAmount = detectionPower / (detectionAmountGain * rayCount / 2);
            var color = Color.Lerp(Color.green, Color.red, rayDetectionAmount);

            Debug.DrawRay(transform.position, direction.normalized * rayDistance, color);
            var hit = Physics2D.Raycast(transform.position, direction, rayDistance);

            if (hit.collider != null)
            {
                var playerStealth = hit.collider.GetComponent<PlayerStealth>();
                if (playerStealth != null)
                {
                    playerDetection.AddDetectionProgress(rayDetectionAmount);
                }
            }

            angle += angleStep;
        }

        Debug.Log(string.Join(", ", list));
    }

    void Update()
    {
        CastDetectionRays();
    }

    public void Flip(bool flip)
    {
        if (flip)
            mainRay.x = -Mathf.Abs(mainRay.x);
        else
            mainRay.x = Mathf.Abs(mainRay.x);
    }
}
