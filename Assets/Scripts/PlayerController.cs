using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private PlayerControls control;
    public Vector2 moveInput;
    public Vector2 lookInput;

    private Rigidbody rb;

    public float originalSpeed;
    public float speed;
    public float rotateSpeed;

    public GameObject jumpChecker;
    public float jumpForce;

    public LayerMask groundLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        control = new PlayerControls();
    }

    private void Start()
    {
        speed = originalSpeed;
    }

    private void OnEnable()
    {
        control.Enable();
    }

    private void OnDisable()
    {
        control.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = control.Player.Move.ReadValue<Vector2>();
        lookInput = control.Player.Look.ReadValue<Vector2>();

        ForwardBackwardMovement();
        LeftRightMovement();

        StabilizeRotation();

        Sprinting();
        Jumping();
    }

    private void LateUpdate()
    {
        transform.Rotate(0f, lookInput.x, 0f);
    }

    void ForwardBackwardMovement()
    {
        if (moveInput.y > 0)
        {
            //rb.AddForce(transform.forward * speed);
            //rb.MovePosition(transform.forward * speed * Time.deltaTime);
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        else if (moveInput.y < 0)
        {
            //rb.AddForce(transform.forward * speed);
            //rb.MovePosition(-transform.forward * speed * Time.deltaTime);
            transform.Translate(Vector3.back * speed * Time.deltaTime);
        }
    }

    void LeftRightMovement()
    {
        if (moveInput.x > 0)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        else if (moveInput.x < 0)
        {
            transform.Translate(-Vector3.right * speed * Time.deltaTime);
        }
    }

    void StabilizeRotation()
    {
        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
    }

    void Sprinting()
    {
        if (control.Player.Sprint.IsPressed())
        {
            speed = originalSpeed + 10;
        }
        else
        {
            speed = originalSpeed;
        }
    }

    void Jumping()
    {
        if (control.Player.Jump.WasPressedThisFrame() && Physics.CheckSphere(jumpChecker.transform.position, 0.3f, groundLayer))
        {
            rb.AddForce(Vector3.up * jumpForce * Time.deltaTime, ForceMode.Impulse);
        }
    }
}
