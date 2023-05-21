using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerController controller;
    public float runSpeed = 40f;

    private float horizontalInput;
    private bool jump;
    private bool crouch;
    private bool dash;

    private void Update()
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

    private void FixedUpdate()
    {
        controller.Move(horizontalInput * Time.fixedDeltaTime, crouch, jump);
        controller.Dash(dash);

        dash = false;
        jump = false;
        crouch = false;
    }
}
