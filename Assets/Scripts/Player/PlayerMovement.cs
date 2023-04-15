using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerController controller;
    public float runSpeed = 40f;

    float horizontalInput = 0f;

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal") * runSpeed;
    }



    void FixedUpdate()
    {
        controller.Move(horizontalInput * Time.fixedDeltaTime, false, false);
    }
}
