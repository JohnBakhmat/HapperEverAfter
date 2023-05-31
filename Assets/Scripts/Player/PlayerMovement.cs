using UnityEngine;

namespace Player {
    public class PlayerMovement : MonoBehaviour
    {
        public PlayerController controller;
        public PlayerStealth stealth;
        public float sprintSpeedModifier = 1.25f;
        public float moveSpeed = 40f;
        public float loundness = 10f;
    
        private float horizontalInput;
        private bool jump;
        private bool crouch;
        private bool dash;
        private bool sprint;

        private void Update()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal") * moveSpeed;

            if (Input.GetButtonDown("Jump")) {
                jump = true;
            }

            if (Input.GetButtonDown("Dash")) {
                dash = true;
            }

            if (Input.GetButtonDown("Crouch")) {
                crouch = true;
            }
            else if (Input.GetButtonUp("Crouch")) {
                crouch = false;
            }
        
            if (Input.GetButtonDown("Sprint"))
            {
                sprint = true;
            }
            else if (Input.GetButtonUp("Sprint"))
            {
                sprint = false;
            }
        }

        private void FixedUpdate() {
            var speed = horizontalInput * Time.fixedDeltaTime;
            if(sprint) speed *= sprintSpeedModifier;
        
            controller.Move(speed, crouch, jump);
            controller.Dash(dash);

            stealth.IsLoud = jump || dash || sprint;

            dash = false;
            jump = false;
        }
    }
}
