using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Referanslar")]
    [Tooltip("Gecidi fiziksel olarak engelleyen collider (acilinca kapatilir)")]
    [SerializeField] private Collider blockingCollider;

    [Tooltip("Kapinin gorsel modeli (acilinca kenara kayar/doner).")]
    [SerializeField] private Transform doorVisual;

    [Header("Acilis Animasyonu (basit)")]
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 2.2f, 0f);
    [SerializeField] private float openDuration = 0.5f;

    public bool IsOpen { get; private set; }

    private Vector3 closedLocalPosition;
    private float openStartTime;
    private bool isAnimating;

    private void Awake()
    {
        if (doorVisual != null) closedLocalPosition = doorVisual.localPosition;
    }

    private void Update()
    {
        if (!isAnimating || doorVisual == null) return;

        float t = (Time.time - openStartTime) / openDuration;
        if (t >= 1f)
        {
            doorVisual.localPosition = closedLocalPosition + openLocalOffset;
            isAnimating = false;
            return;
        }

        doorVisual.localPosition = Vector3.Lerp(closedLocalPosition, closedLocalPosition + openLocalOffset, t);
    }

    /// <summary>Kapiyi acar. Zaten aciksa hicbir sey yapmaz.</summary>
    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;

        if (blockingCollider != null) blockingCollider.enabled = false;

        if (doorVisual != null)
        {
            openStartTime = Time.time;
            isAnimating = true;
        }

        // TODO: kapi acilis sesi
    }

    public void SetOpenInstant(bool open)
    {
        IsOpen = open;
        if (blockingCollider != null) blockingCollider.enabled = !open;
        if (doorVisual != null)
        {
            doorVisual.localPosition = open ? closedLocalPosition + openLocalOffset : closedLocalPosition;
        }
    }
}