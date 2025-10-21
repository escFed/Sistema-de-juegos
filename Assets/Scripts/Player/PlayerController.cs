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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        input.Player.Attack.performed += ctx => WeaponManager.Instance.Shoot();
    }

    private void OnDisable()
    {
        input.Player.Move.performed -= ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Move.canceled -= ctx => moveInput = Vector2.zero;
        input.Player.Attack.performed -= ctx => WeaponManager.Instance.Shoot();
        input.Disable();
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
}

