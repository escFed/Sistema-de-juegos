using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Vector2 moveInput;
    private Vector2 aimDirection;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform aimPivot;

    private Rigidbody2D rb;
    private InputSystem_Actions input;

    public bool IsMoving => moveInput != Vector2.zero;
    public static PlayerController Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += OnMove;
        input.Player.Move.canceled += OnMoveCancel;
        input.Player.Attack.performed += OnAttack;
        input.Player.SwitchWeapon.performed += OnSwitchWeapon;
    }

    private void OnDisable()
    {
        input.Player.Move.performed -= OnMove;
        input.Player.Move.canceled -= OnMoveCancel;
        input.Player.Attack.performed -= OnAttack;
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

    private void OnAttack(InputAction.CallbackContext ctx)
    {
        WeaponManager.Instance.Shoot();
    }

    private void OnSwitchWeapon(InputAction.CallbackContext ctx)
    {
        WeaponManager.Instance.SwitchWeapon();
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        aimDirection = (worldPos - (Vector2)transform.position).normalized;

        if (aimPivot != null)
        {
            float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg - 90f;
            aimPivot.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    public void SetMoveSpeed(float value)
    {
        moveSpeed = value;
    }
}

