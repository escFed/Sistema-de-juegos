using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Vector2 moveInput;
    private Vector2 aimDirection;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private Transform playerVisual;

    private Rigidbody2D rb;
    private InputSystem_Actions input;
    private Camera mainCamera;

    public bool IsMoving => moveInput != Vector2.zero;
    public static PlayerController Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        input = new InputSystem_Actions();
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += OnMove;
        input.Player.Move.canceled += OnMoveCancel;
        input.Player.SwitchWeapon.performed += OnSwitchWeapon;
    }

    private void OnDisable()
    {
        input.Player.Move.performed -= OnMove;
        input.Player.Move.canceled -= OnMoveCancel;
        input.Player.SwitchWeapon.performed -= OnSwitchWeapon;

        input.Disable();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCancel(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }

    private void OnSwitchWeapon(InputAction.CallbackContext ctx)
    {
        WeaponManager.Instance.SwitchWeapon();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
        Vector2 direction = worldPos - (Vector2)transform.position;

        if (direction.sqrMagnitude <= Mathf.Epsilon)
            return;

        aimDirection = direction.normalized;
        float lookAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

        if (playerVisual != null)
            playerVisual.rotation = Quaternion.Euler(0f, 0f, lookAngle);

        if (aimPivot != null)
            aimPivot.rotation = Quaternion.Euler(0f, 0f, lookAngle - 90f);
    }

    public void SetMoveSpeed(float value)
    {
        moveSpeed = value;
    }
}

