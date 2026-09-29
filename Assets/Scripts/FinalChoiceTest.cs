using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Finaldeki "SALDIR!" aninin prototipi. Ayri bir test sahnesinde kullanilir.
/// - "SALDIR!" yazisi cikar, saldiri tusu basiliysa birakilana kadar beklenir
/// - 5 saniyelik geri sayim baslar, dash kapalidir, muzik kesilir
/// - Geri sayimda saldirirsan: KOTU SON
/// - Geri sayim biterse: senaryolu (olumcul olmayan) vurus, GERCEK SON
/// Amac: oyuncu gercekten bekliyor mu, yoksa "bozuldu" mu saniyor, bunu gozlemlemek.
/// </summary>
public class FinalChoiceTest : MonoBehaviour
{
    private enum State { Idle, WaitingForRelease, Countdown, BadEnding, GoodEnding }

    [Header("Referanslar")]
    [SerializeField] private DashAbility playerDash;
    [SerializeField] private Rigidbody playerBody;
    [SerializeField] private TMP_Text centerText;
    [Tooltip("Tam ekran beyaz Image. Yaziyla ayni Canvas'ta, yazinin ALTINDA durmali.")]
    [SerializeField] private Image flashOverlay;
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource tickSound;

    [Header("Ayarlar")]
    [SerializeField] private float countdownSeconds = 5f;
    [Tooltip("Sahne basladiktan kac saniye sonra kendiliginden baslasin (0 = sadece tusla).")]
    [SerializeField] private float autoStartDelay = 8f;
    [SerializeField] private KeyCode startKey = KeyCode.T;
    [SerializeField] private KeyCode restartKey = KeyCode.R;
    [SerializeField] private float scriptedHitForce = 10f;

    private State state = State.Idle;
    private float sceneStartTime;
    private float choiceShownTime;
    private float countdownStartTime;
    private int lastShownSecond;

    private void Start()
    {
        sceneStartTime = Time.time;
        centerText.text = "";
        SetOverlayAlpha(0f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(restartKey))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        switch (state)
        {
            case State.Idle:
                bool autoStart = autoStartDelay > 0f && Time.time - sceneStartTime >= autoStartDelay;
                if (Input.GetKeyDown(startKey) || autoStart) BeginChoice();
                break;

            case State.WaitingForRelease:
                // Saldiri tusu basiliyken geri sayim baslamaz
                if (!Input.GetMouseButton(0)) StartCountdown();
                break;

            case State.Countdown:
                UpdateCountdown();
                break;
        }
    }

    private void BeginChoice()
    {
        state = State.WaitingForRelease;
        choiceShownTime = Time.time;

        if (playerDash != null) playerDash.CanDash = false;
        StartCoroutine(FadeMusic(0.5f));

        centerText.color = Color.white;
        centerText.text = "SALDIR!";
    }

    private void StartCountdown()
    {
        state = State.Countdown;
        countdownStartTime = Time.time;
        lastShownSecond = Mathf.CeilToInt(countdownSeconds);
        UpdateCountdownText(lastShownSecond);
    }

    private void UpdateCountdown()
    {
        // Geri sayim sirasinda herhangi bir saldiri = kotu son
        if (Input.GetMouseButtonDown(0))
        {
            EndBad();
            return;
        }

        float remaining = countdownSeconds - (Time.time - countdownStartTime);
        if (remaining <= 0f)
        {
            EndGood();
            return;
        }

        int second = Mathf.CeilToInt(remaining);
        if (second != lastShownSecond)
        {
            lastShownSecond = second;
            UpdateCountdownText(second);
        }
    }

    private void UpdateCountdownText(int second)
    {
        centerText.text = $"SALDIR!\n{second}";
        if (tickSound != null) tickSound.Play();
    }

    private void EndBad()
    {
        state = State.BadEnding;
        float reaction = Time.time - choiceShownTime;
        Debug.Log($"[SALDIR TEST] KOTU SON. Oyuncu 'SALDIR!' gorundukten {reaction:F2} sn sonra saldirdi.");
        StartCoroutine(EndingRoutine("KÖTÜ SON\n(döngü sıfırlanır)"));
    }

    private void EndGood()
    {
        state = State.GoodEnding;
        Debug.Log("[SALDIR TEST] GERCEK SON. Oyuncu bekledi.");

        // Senaryolu vurus: itme var, hasar yok (olumcul degil)
        if (playerBody != null)
        {
            playerBody.AddForce(-playerBody.transform.forward * scriptedHitForce, ForceMode.VelocityChange);
        }
        StartCoroutine(EndingRoutine("GERÇEK SON\n(güneşli sabah)"));
    }

    private IEnumerator EndingRoutine(string endingText)
    {
        centerText.text = "";
        float duration = 0.6f;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            SetOverlayAlpha(t / duration);
            yield return null;
        }
        SetOverlayAlpha(1f);

        centerText.color = Color.black;
        centerText.text = endingText + $"\n\n<size=50%>{restartKey}: yeniden dene</size>";
    }

    private IEnumerator FadeMusic(float duration)
    {
        if (music == null) yield break;

        float startVolume = music.volume;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            music.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }
        music.volume = 0f;
    }

    private void SetOverlayAlpha(float alpha)
    {
        if (flashOverlay == null) return;
        Color c = flashOverlay.color;
        c.a = alpha;
        flashOverlay.color = c;
    }
}