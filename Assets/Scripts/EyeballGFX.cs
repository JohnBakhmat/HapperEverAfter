using Enemy.Eyeball;

using Pathfinding;
using UnityEngine;

public class EyeballGfx : MonoBehaviour
{
    public AIPath aiPath;
    public EyeballDetection eyeballDetection;

    private void Update()
    {
        if (aiPath.desiredVelocity.x >= 0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            eyeballDetection.Flip(false);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
            eyeballDetection.Flip(true);
        }
    }
}
