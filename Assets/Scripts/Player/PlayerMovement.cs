using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarlari")]
    [Tooltip("Maksimum hareket hizi (m/s)")]
    [SerializeField] private float moveSpeed = 6f;

    [Tooltip("Hedef hiza ulasma suresi - buyuk deger = daha agir/yavas hizlanma hissi")]
    [SerializeField] private float acceleration = 12f;

    [Tooltip("Tus birakildiginda yavaslama hizi")]
    [SerializeField] private float deceleration = 14f;

    [Header("Nisan Alma Ayarlari")]
    [Tooltip("Karakterin govdesinin ne kadar hizli imlece dondugu (derece/saniye)")]
    [SerializeField] private float rotationSpeed = 720f;

    private Rigidbody rb;

    public bool MovementLocked { get; set; }

    public Vector3 CurrentVelocity
    {
        get => currentVelocity;
        set => currentVelocity = value;
    }

    public Vector3 InputDirection =>
    Quaternion.Euler(0f, 45f, 0f) * new Vector3(moveInput.x, 0f, moveInput.y);

    private Camera mainCamera;
    private Vector3 currentVelocity;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;

        rb.freezeRotation = true;
    }

    private void Update()
    {
        // Girdiyi her frame okuyoruz, uygulamayi FixedUpdate'te yapiyoruz
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    private void FixedUpdate()
    {
        HandleMovement();
        HandleAiming();
    }

    private void HandleMovement()
    {
        // Dash sirasinda normal hareket devre disi
        if (MovementLocked) return;

        Vector3 targetDirection = InputDirection;
        Vector3 targetVelocity = targetDirection * moveSpeed;

        // Girdi varsa hizlan, yoksa yavasla 
        float rate = (moveInput.sqrMagnitude > 0.01f) ? acceleration : deceleration;
        currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        // Y eksenindeki mevcut hizi (yercekimi/ziplama vb.) koruyarak uygula
        Vector3 newVelocity = currentVelocity;
        newVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = newVelocity;
    }

    private void HandleAiming()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (!groundPlane.Raycast(ray, out float distance)) return;

        Vector3 lookDirection = ray.GetPoint(distance) - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        rb.MoveRotation(Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        ));
    }
}
