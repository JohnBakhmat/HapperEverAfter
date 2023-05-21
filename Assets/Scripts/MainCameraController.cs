using System;
using UnityEngine;

[Obsolete ("Using virtual camera instead")]
public class MainCameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothness;
    [SerializeField] private Vector3 offset;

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


    private void Start()
    {
        TeleportTo(player.position);
    }

    private void Update()
    {
        MoveTo(player.position);
    }
}