using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SpatialTracking;
using WebXR;

[RequireComponent(typeof(CharacterController))]
public sealed class ArchipelagoLocomotion : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private WebXRController leftController;
    [SerializeField] private WebXRController rightController;
    [SerializeField] private GameObject leftVisual;
    [SerializeField] private GameObject rightVisual;
    [SerializeField] private float moveSpeed = 3f;

    private CharacterController body;
    private TrackedPoseDriver headTracking;
    private Vector3 spawnPosition;
    private float verticalSpeed;
    private float pitch;
    private bool turnReady = true;
    private bool immersive;

    public Camera PlayerCamera => playerCamera;
    public WebXRController LeftController => leftController;
    public WebXRController RightController => rightController;

    private void Awake()
    {
        body = GetComponent<CharacterController>();
        if (playerCamera == null || leftController == null || rightController == null ||
            leftVisual == null || rightVisual == null || WebXRManager.Instance == null)
        {
            Debug.LogError("Archipelago requires a camera, both WebXR controllers/visuals, and WebXRManager.", this);
            enabled = false;
            return;
        }
        headTracking = playerCamera.GetComponent<TrackedPoseDriver>();
        if (headTracking == null)
        {
            Debug.LogError("Archipelago camera requires the WebXR prefab's tracked pose driver.", this);
            enabled = false;
            return;
        }
        spawnPosition = transform.position;
    }

    private void OnEnable()
    {
        WebXRManager.OnXRChange += OnXRChange;
    }

    private void OnDisable()
    {
        WebXRManager.OnXRChange -= OnXRChange;
    }

    private void OnXRChange(WebXRState state, int views, Rect left, Rect right)
    {
        SetImmersive(state != WebXRState.NORMAL);
    }

    private void SetImmersive(bool value)
    {
        immersive = value;
        headTracking.enabled = value;
        pitch = 0f;
        turnReady = true;
        if (!value)
        {
            playerCamera.transform.localPosition = Vector3.up * 1.65f;
            playerCamera.transform.localRotation = Quaternion.identity;
        }
    }

    private void Start()
    {
        SetImmersive(WebXRManager.Instance.XRState != WebXRState.NORMAL);
    }

    private void Update()
    {
        leftVisual.SetActive(immersive && leftController.isControllerActive);
        rightVisual.SetActive(immersive && rightController.isControllerActive);
        if (immersive && WebXRManager.Instance.visibilityState != WebXRVisibilityState.VISIBLE)
            return;

        Vector2 input = Vector2.zero;
        if (immersive)
        {
            if (leftController.isControllerActive)
                input = leftController.GetAxis2D(WebXRController.Axis2DTypes.Thumbstick);
            float turn = rightController.isControllerActive
                ? rightController.GetAxis2D(WebXRController.Axis2DTypes.Thumbstick).x : 0f;
            SnapTurn(turn);
        }
        else
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                input.x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                input.y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            }
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue() * 0.15f;
                transform.Rotate(Vector3.up, delta.x, Space.World);
                pitch = Mathf.Clamp(pitch - delta.y, -75f, 75f);
            }
            playerCamera.transform.localPosition = Vector3.up * 1.65f;
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        Vector3 head = transform.InverseTransformPoint(playerCamera.transform.position);
        float height = Mathf.Clamp(head.y, 1f, 2.2f);
        body.height = height;
        body.center = new Vector3(head.x, height * 0.5f + body.skinWidth, head.z);
        Move(input);
        if (transform.position.y < -18f)
        {
            body.enabled = false;
            transform.position = spawnPosition;
            body.enabled = true;
            verticalSpeed = 0f;
        }
    }

    private void Move(Vector2 input)
    {
        input = Vector2.ClampMagnitude(input, 1f);
        if (input.magnitude < 0.15f)
            input = Vector2.zero;
        Vector3 forward = Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.001f)
            forward = transform.forward;
        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        verticalSpeed = body.isGrounded ? -2f : Mathf.Max(verticalSpeed - 9.81f * Time.deltaTime, -20f);
        body.Move(((forward * input.y + right * input.x) * moveSpeed +
            Vector3.up * verticalSpeed) * Time.deltaTime);
    }

    private void SnapTurn(float axis)
    {
        if (Mathf.Abs(axis) < 0.25f)
            turnReady = true;
        if (!turnReady || Mathf.Abs(axis) < 0.7f)
            return;
        transform.RotateAround(playerCamera.transform.position, Vector3.up, Mathf.Sign(axis) * 45f);
        turnReady = false;
    }
}
