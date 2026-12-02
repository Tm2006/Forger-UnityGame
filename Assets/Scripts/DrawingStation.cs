using UnityEngine;
using UnityEngine.InputSystem;

public class DrawingStation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private InteractZone zone;
    [SerializeField] private Draw draw;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private Renderer playerRenderer;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform viewPoint;

    private InputSystem_Actions input;
    private bool isDrawing = false;
    private Vector3 savedCameraPosition;
    private Quaternion savedCameraRotation;

    void Awake()
    {
        input = new InputSystem_Actions();
    }

    void OnEnable()
    {
        input.Player.Enable();
    }

    void OnDisable()
    {
        input.Player.Disable();
    }

    void OnDestroy()
    {
        input.Dispose();
    }

    void Start()
    {
        draw.enabled = false;
    }

    void Update()
    {
        if (isDrawing && Keyboard.current.rKey.wasPressedThisFrame)
            draw.Clear();

        if (!input.Player.Interact.WasPressedThisFrame())
            return;

        if (isDrawing)
            ExitDrawing();
        else if (zone.PlayerInRange)
            EnterDrawing();
    }

    private void EnterDrawing()
    {
        isDrawing = true;

        playerMovement.enabled = false;
        mouseLook.enabled = false;
        playerRenderer.enabled = false;
        zone.SetPromptVisible(false);

        savedCameraPosition = playerCamera.localPosition;
        savedCameraRotation = playerCamera.localRotation;
        playerCamera.position = viewPoint.position;
        playerCamera.rotation = viewPoint.rotation;

        draw.enabled = true;
    }

    private void ExitDrawing()
    {
        isDrawing = false;

        draw.enabled = false;

        playerCamera.localPosition = savedCameraPosition;
        playerCamera.localRotation = savedCameraRotation;

        zone.SetPromptVisible(true);
        playerRenderer.enabled = true;
        playerMovement.enabled = true;
        mouseLook.enabled = true;
    }
}
