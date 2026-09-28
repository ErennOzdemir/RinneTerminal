using UnityEngine;
using UnityEngine.UI;

/// Hasar gormezlik (i-frame) veren atilma. 
/// PlayerMovement ile birlikte calisir.

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerMovement))]
public class DashAbility : MonoBehaviour
{
    [Header("Dash Ayarlari")]
    [SerializeField] private KeyCode dashKey = KeyCode.Space;
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.18f;
    [SerializeField] private float cooldown = 1.2f;

    [Header("Hasar Gormezlik (i-frame)")]
    [Tooltip("Dash basladiktan kac saniye sonra hasar gormezlik biter (dash suresinden kisa olabilir)")]
    [SerializeField] private float invulnerableTime = 0.2f;

    [Header("HUD (istege bagli)")]
    [Tooltip("Image Type = Filled olan bir UI Image. Dolulugu bekleme durumunu gosterir.")]
    [SerializeField] private Image cooldownFill;

    /// Hasar sistemi bunu kontrol edip true iken hasari yok sayar.
    public bool IsInvulnerable { get; private set; }

    /// Boss "EKSIK" saldirisi veya Gozetmen sayaci dash'i kapatirken false yapar.
    public bool CanDash { get; set; } = true;

    public bool IsDashing { get; private set; }

    private Rigidbody rb;
    private PlayerMovement movement;
    private Vector3 dashDirection;
    private float dashEndTime;
    private float invulnerableEndTime;
    private float nextDashTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (CanDash && !IsDashing && Time.time >= nextDashTime && Input.GetKeyDown(dashKey))
        {
            StartDash();
        }

        // i-frame bitisi
        if (IsInvulnerable && Time.time >= invulnerableEndTime)
        {
            IsInvulnerable = false;
        }

        UpdateCooldownUI();
    }

    private void FixedUpdate()
    {
        if (!IsDashing) return;

        if (Time.time >= dashEndTime)
        {
            EndDash();
            return;
        }

        Vector3 velocity = dashDirection * dashSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    private void StartDash()
    {
        Debug.Log("Dash basladi");
        // Yon: tus basiliysa o yone, degilse karakterin baktigi yone
        Vector3 inputDir = movement.InputDirection;
        dashDirection = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : transform.forward;
        dashDirection.y = 0f;

        IsDashing = true;
        IsInvulnerable = true;
        movement.MovementLocked = true;

        dashEndTime = Time.time + dashDuration;
        invulnerableEndTime = Time.time + invulnerableTime;
        nextDashTime = Time.time + cooldown;
    }

    private void EndDash()
    {
        IsDashing = false;
        movement.MovementLocked = false;

        // Dash sonrasi hareket scripti dash hizindan devam etsin, aniden takilmasin
        movement.CurrentVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
    }

    private void UpdateCooldownUI()
    {
        if (cooldownFill == null) return;

        float remaining = Mathf.Max(0f, nextDashTime - Time.time);
        cooldownFill.fillAmount = 1f - (remaining / cooldown);
    }
}