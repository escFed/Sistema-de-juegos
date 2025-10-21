using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CursorFollow : MonoBehaviour
{
    [Header("General")]
    [Tooltip("Oculta el cursor del sistema operativo mientras este objeto esté activo.")]
    public bool hideOSCursor = true;

    [Tooltip("0 = seguir instantáneo; >0 = suavizado (unidades/seg).")]
    public float followSpeed = 0f;

    [Header("World Space (SpriteRenderer)")]
    [Tooltip("Si es null usa Camera.main (requiere una cámara con tag MainCamera).")]
    public Camera worldCamera;
    [Tooltip("Z en mundo donde querés dibujar el cursor (0 si tu mundo 2D está en z=0).")]
    public float worldZ = 0f;

    [Header("UI (Image en Canvas)")]
    [Tooltip("Actívalo si tu cursor es una Image (RectTransform) dentro de un Canvas Screen Space.")]
    public bool asUI = false;
    public RectTransform uiCursor; // asignar si asUI = true

    void OnEnable()
    {
        if (hideOSCursor) Cursor.visible = false;
    }

    void OnDisable()
    {
        if (hideOSCursor) Cursor.visible = true;
    }

    void Update()
    {
        Vector2 mouseScreen = ReadMouseScreen();

        if (asUI && uiCursor)
        {
            // Cursor de UI (Canvas: Screen Space Overlay / Camera)
            Vector3 target = new Vector3(mouseScreen.x, mouseScreen.y, 0f);
            Move(ref uiCursor, target);
            return;
        }

        // Cursor world-space (SpriteRenderer)
        Camera cam = worldCamera ? worldCamera : Camera.main;
        if (!cam) return; // sin cámara, no podemos convertir

        Vector3 screen3 = new Vector3(mouseScreen.x, mouseScreen.y, 0f);
        Vector3 world = cam.ScreenToWorldPoint(screen3);
        world.z = worldZ;

        if (followSpeed <= 0f) transform.position = world;
        else transform.position = Vector3.MoveTowards(transform.position, world, followSpeed * Time.deltaTime);
    }

    Vector2 ReadMouseScreen()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    void Move(ref RectTransform rt, Vector3 targetScreenPos)
    {
        if (followSpeed <= 0f) rt.position = targetScreenPos;
        else rt.position = Vector3.MoveTowards(rt.position, targetScreenPos, followSpeed * Time.deltaTime);
    }
}

