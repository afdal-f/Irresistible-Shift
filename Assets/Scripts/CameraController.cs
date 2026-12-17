using UnityEngine;

public class CameraController : MonoBehaviour
{
    public bool isThisOnTheCam = false;
    public float mouseSensitivty = 1f;
    private PlayerControls control;

    public float upRotationBounds = 85f;
    public float downRotationBounds = -85f;
    public float xRot = 0f;

    private float rotation;

    private Vector2 mouseInput;

    private void Awake()
    {
        control = new PlayerControls();
    }

    private void OnEnable()
    {
        control.Enable();
    }

    private void OnDisable()
    {
        control.Disable();
    }

    void Start()
    {
        
    }

    void Update()
    {
        mouseInput = control.Player.Look.ReadValue<Vector2>();

        if (!isThisOnTheCam)
        {
            transform.Rotate(Vector3.up * mouseSensitivty * mouseInput.x);
        }

        if (isThisOnTheCam)
        {
            YRot();
        }
    }

    void YRot()
    {
        xRot -= mouseInput.y * mouseSensitivty;
        xRot = Mathf.Clamp(xRot, downRotationBounds, upRotationBounds);

        transform.localEulerAngles = new Vector3(xRot, 0f, 0f);
    }
}
