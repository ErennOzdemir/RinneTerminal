using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TerminalHack : MonoBehaviour
{
    [Header("Etkilesim")]
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private Transform player;

    [Header("Bu terminalin actigi kapilar")]
    [SerializeField]
    private System.Collections.Generic.List<DoorController> doorsToOpen
        = new System.Collections.Generic.List<DoorController>();

    [Header("Ceza Ayari")]
    [Tooltip("Isaretliyse hata cezasiz olur - biyomdaki ILK terminalde bunu acik birakin")]
    [SerializeField] private bool isPenaltyFree = false;
    [SerializeField] private float failDamage = 10f;

    [Header("Mini Oyun Ayarlari")]
    [Tooltip("Cubugun bir uctan otekine gitme suresi (saniye)")]
    [SerializeField] private float sweepDuration = 1.2f;
    [Tooltip("Yesil alanin genislik orani (0-1)")]
    [SerializeField] private float greenZoneWidth = 0.18f;
    [Tooltip("Yesil alanin merkezi (0-1). 0.5 = tam orta.")]
    [SerializeField] private float greenZoneCenter = 0.5f;

    [Header("UI Referanslari")]
    [SerializeField] private GameObject hackPanel;
    [SerializeField] private RectTransform barTrack;
    [SerializeField] private RectTransform greenZoneRect;
    [SerializeField] private RectTransform cursorRect;
    [SerializeField] private TMP_Text promptText;

    [Header("Ses")]
    [SerializeField] private AudioSource successSound;
    [SerializeField] private AudioSource failSound;

    public bool IsCompleted { get; private set; }

    private bool isPlaying;
    private float cursorT; 
    private int direction = 1;
    private IDamageable playerDamageable;

    private void Start()
    {
        if (hackPanel != null) hackPanel.SetActive(false);
        if (player != null) playerDamageable = player.GetComponent<IDamageable>();
        PositionGreenZone();
    }

    private void Update()
    {
        if (IsCompleted) return;

        if (!isPlaying)
        {
            if (IsPlayerInRange() && Input.GetKeyDown(interactKey))
            {
                StartHack();
            }
            return;
        }

        if (!IsPlayerInRange())
        {
            CancelHack();
            return;
        }

        RunSweep();

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Evaluate();
        }
    }

    private void CancelHack()
    {
        isPlaying = false;
        if (hackPanel != null) hackPanel.SetActive(false);
        if (promptText != null) promptText.text = "";
    }

    private bool IsPlayerInRange()
    {
        if (player == null) return false;
        return Vector3.Distance(player.position, transform.position) <= interactRange;
    }

    private void StartHack()
    {
        isPlaying = true;
        cursorT = 0f;
        direction = 1;

        if (hackPanel != null) hackPanel.SetActive(true);
        if (promptText != null) promptText.text = "Space / Sol Tik: Durdur";
    }

    private void RunSweep()
    {
        float step = (Time.deltaTime / sweepDuration) * direction;
        cursorT += step;

        if (cursorT >= 1f) { cursorT = 1f; direction = -1; }
        else if (cursorT <= 0f) { cursorT = 0f; direction = 1; }

        if (cursorRect != null && barTrack != null)
        {
            float width = barTrack.rect.width;
            cursorRect.anchoredPosition = new Vector2(cursorT * width, cursorRect.anchoredPosition.y);
        }
    }

    private void PositionGreenZone()
    {
        if (greenZoneRect == null || barTrack == null) return;

        float width = barTrack.rect.width;
        float zoneWidthPx = width * greenZoneWidth;
        float zoneCenterPx = width * greenZoneCenter;

        greenZoneRect.sizeDelta = new Vector2(zoneWidthPx, greenZoneRect.sizeDelta.y);
        greenZoneRect.anchoredPosition = new Vector2(zoneCenterPx, greenZoneRect.anchoredPosition.y);
    }

    private void Evaluate()
    {
        float zoneMin = greenZoneCenter - greenZoneWidth * 0.5f;
        float zoneMax = greenZoneCenter + greenZoneWidth * 0.5f;
        bool success = cursorT >= zoneMin && cursorT <= zoneMax;

        isPlaying = false;
        if (hackPanel != null) hackPanel.SetActive(false);
        if (promptText != null) promptText.text = "";

        if (success) OnSuccess();
        else OnFail();
    }

    private void OnSuccess()
    {
        IsCompleted = true;
        if (successSound != null) successSound.Play();

        foreach (DoorController door in doorsToOpen)
        {
            if (door != null) door.Open();
        }

        Debug.Log($"{name}: hackleme basarili, kapilar aciliyor.");
    }

    private void OnFail()
    {
        if (failSound != null) failSound.Play();

        if (isPenaltyFree)
        {
            Debug.Log($"{name}: hackleme basarisiz (ilk terminal, ceza yok). Tekrar deneyebilirsin.");
            return;
        }

        Debug.Log($"{name}: hackleme basarisiz! Erisim Reddedildi - alarm tetiklendi.");

        if (playerDamageable != null)
        {
            Vector3 dir = player.position - transform.position;
            playerDamageable.TakeDamage(failDamage, dir.normalized);
        }

        StartCoroutine(AccessDeniedGlitch());

        // TODO: odaya alarm + dusman takviyesi cagirma sistemi buraya baglanacak
    }

    private IEnumerator AccessDeniedGlitch()
    {
        if (promptText == null) yield break;

        if (hackPanel != null) hackPanel.SetActive(true);
        promptText.text = "ERİŞİM REDDEDİLDİ";
        promptText.color = Color.red;

        yield return new WaitForSeconds(0.8f);

        if (hackPanel != null) hackPanel.SetActive(false);
        promptText.text = "";
        promptText.color = Color.white;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}