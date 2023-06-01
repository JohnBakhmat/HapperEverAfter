using System.Collections;
using System.Collections.Generic;

using Cinemachine;

using Player;

using UnityEngine;

public class CameraFixer : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera virtualCamera;

    private void Start() {
        if(!virtualCamera)
            virtualCamera = GetComponent<CinemachineVirtualCamera>();
    }
    
    private void Update() {
        if (!virtualCamera.Follow)
            virtualCamera.Follow = FindObjectOfType<PlayerController>().transform;
    }
}
