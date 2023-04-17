using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerController controller;
    public float runSpeed = 40f;

    float horizontalInput = 0f;
    bool jump = false;
    bool crouch = false;
    bool dash = false;

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal") * runSpeed;

        if (Input.GetButtonDown("Jump"))
        {
            jump = true;
        }

        if (Input.GetButtonDown("Crouch"))
        {
            crouch = true;
        }

        if (Input.GetButtonDown("Dash"))
        {
            dash = true;
        }

    }



    void FixedUpdate()
    {
        controller.Move(horizontalInput * Time.fixedDeltaTime, crouch, jump);
        controller.Dash(dash);

        dash = false;
        jump = false;
        crouch = false;

    }
}
