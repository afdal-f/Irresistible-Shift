
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //The other variables
    private CharacterController controller;
    public float gravity = -9.81f;
    public float verticalVelocity = 0;
    public float OriginalSpeed;
    public float SprintSpeed;
    private float speed;
    public float jumpHeight = 1.5f;

    //Input variables
    private Vector2 input;
    private PlayerControls control;

    private void Awake()
    {
        speed = OriginalSpeed;
        control = new PlayerControls();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        //Reads input to a vector 2 thingamajick
        input = control.Player.Move.ReadValue<Vector2>();

        //Read the method name
        Gravity();

        //Jumping obv
        Jumping();

        //Movement (forward, backward, right, left, basically WASD movement)
        Movement();

        //Sprinting, changes speed to sprintSpeed if lftshift is clicked
        Sprinting();
    }

    void Gravity()
    {
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    void Movement()
    {
        //Forward and backward:
        if (input.y != 0)
        {
            controller.Move(transform.forward * Time.deltaTime * speed * input.y);
        }

        //Side to side
        if (input.x != 0)
        {
            controller.Move(transform.right * Time.deltaTime * speed * input.x);
        }
    }

    void Jumping()
    {
        if (control.Player.Jump.WasPressedThisFrame() && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(-2 * gravity * jumpHeight);
        }
        Debug.Log(control.Player.Jump.IsPressed());
    }

    void Sprinting()
    {
        if (control.Player.Sprint.IsPressed())
        {
            speed = SprintSpeed;
        }
        else
        {
            speed = OriginalSpeed;
        }
    }

    //Just some random input stuff
    private void OnEnable()
    {
        control.Enable();
    }

    private void OnDisable()
    {
        control.Disable();
    }
}

