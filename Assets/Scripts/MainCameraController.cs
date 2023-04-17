using UnityEngine;

public class MainCameraController : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float smoothness;
    [SerializeField] Vector3 offset;

    public void MoveTo(Vector3 position)
    {
        var dest = position + offset;
        var smoothedPos = Vector3.Lerp(transform.position, dest, smoothness);
        transform.position = smoothedPos;
    }

    public void TeleportTo(Vector3 position)
    {
        transform.position = position + offset;
    }


    void Start()
    {
        TeleportTo(player.position);
    }

    void Update()
    {
        MoveTo(player.position);
    }
}
