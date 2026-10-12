using System.Collections;
using UnityEngine;

/// <summary>
/// Pusu kuran dusman: oyuncu gorus acisinin disindayken (kor noktada) bekler,
/// oyuncu belirli bir mesafeye girince kisa bir uyari (ses/gorsel) verip
/// hizli bir hucum baslatir. Vurunca gerisin geri pusu noktasina doner.
/// RoomEncounter'a kaydolur, olunce ona haber verir.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class KoseFaresi : MonoBehaviour, IDamageable
{
    private enum State { Lurking, Telegraphing, Lunging, Returning, Stunned }

    [Header("Can")]
    [SerializeField] private float maxHealth = 20f;

    [Header("Pusu")]
    [Tooltip("Oyuncuyu fark etme mesafesi (kor nokta varsayimi: bu mesafeye girene kadar hareketsiz)")]
    [SerializeField] private float ambushRange = 10f;
    [Tooltip("Uyari suresi - oyuncunun tepki verebilecegi pay")]
    [SerializeField] private float telegraphDuration = 0.5f;
    [Tooltip("Hucum hizi")]
    [SerializeField] private float lungeSpeed = 9f;
    [Tooltip("Hucumun maksimum suresi (hedefe ulasamazsa iptal eder)")]
    [SerializeField] private float lungeMaxDuration = 0.6f;

    [Header("Saldiri")]
    [SerializeField] private float contactDamage = 12f;
    [SerializeField] private float contactRange = 1f;

    [Header("Donus")]
    [SerializeField] private float returnSpeed = 3f;
    [Tooltip("Pusu noktasina kac metre yaklasinca durur")]
    [SerializeField] private float returnStopDistance = 0.3f;

    [Header("Baglantilar")]
    [SerializeField] private RoomEncounter room;
    [SerializeField] private Transform player;

    [Header("Uyari (Telegraph) - istege bagli")]
    [Tooltip("Uyari anında yakilacak gorsel (ornegin kirmizi bir isik/parlama)")]
    [SerializeField] private GameObject telegraphVisual;
    [SerializeField] private AudioSource telegraphSound;

    [Header("Gorsel - istege bagli")]
    [SerializeField] private Renderer bodyRenderer;
    [SerializeField] private float flashTime = 0.1f;

    private Rigidbody rb;
    private IDamageable playerDamageable;
    private State state = State.Lurking;
    private float health;
    private Vector3 ambushPoint;
    private float flashUntil;
    private Color originalColor;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        health = maxHealth;
        ambushPoint = transform.position;

        if (bodyRenderer != null) originalColor = bodyRenderer.material.color;
        if (telegraphVisual != null) telegraphVisual.SetActive(false);
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
        if (player != null) playerDamageable = player.GetComponent<IDamageable>();

        if (room != null) room.RegisterEnemy(gameObject);
    }

    private void Update()
    {
        if (bodyRenderer != null && flashUntil > 0f && Time.time >= flashUntil)
        {
            bodyRenderer.material.color = originalColor;
            flashUntil = 0f;
        }

        if (state == State.Lurking && player != null)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= ambushRange)
            {
                StartCoroutine(TelegraphThenLunge());
            }
        }
    }

    private void FixedUpdate()
    {
        switch (state)
        {
            case State.Lunging:
                DoLunge();
                break;
            case State.Returning:
                DoReturn();
                break;
                // Lurking, Telegraphing, Stunned: hareketsiz bekler
        }
    }

    private IEnumerator TelegraphThenLunge()
    {
        state = State.Telegraphing;

        if (telegraphVisual != null) telegraphVisual.SetActive(true);
        if (telegraphSound != null) telegraphSound.Play();

        // Oyuncuya donup hazirlaniyormus gibi gorunsun
        if (player != null)
        {
            Vector3 dir = (player.position - transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f) rb.rotation = Quaternion.LookRotation(dir.normalized);
        }

        yield return new WaitForSeconds(telegraphDuration);

        if (telegraphVisual != null) telegraphVisual.SetActive(false);

        lungeStartTime = Time.time;
        lungeDirection = player != null
            ? (player.position - transform.position).normalized
            : transform.forward;
        lungeDirection.y = 0f;

        state = State.Lunging;
    }

    private float lungeStartTime;
    private Vector3 lungeDirection;

    private void DoLunge()
    {
        if (Time.time - lungeStartTime >= lungeMaxDuration)
        {
            StartReturning();
            return;
        }

        if (player != null && Vector3.Distance(transform.position, player.position) <= contactRange)
        {
            if (playerDamageable != null)
            {
                playerDamageable.TakeDamage(contactDamage, lungeDirection);
            }
            StartReturning();
            return;
        }

        Vector3 velocity = lungeDirection * lungeSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    private void StartReturning()
    {
        state = State.Returning;
        Vector3 stopVelocity = Vector3.zero;
        stopVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = stopVelocity;
    }

    private void DoReturn()
    {
        Vector3 toAmbush = ambushPoint - transform.position;
        toAmbush.y = 0f;

        if (toAmbush.magnitude <= returnStopDistance)
        {
            Vector3 stopVelocity = Vector3.zero;
            stopVelocity.y = rb.linearVelocity.y;
            rb.linearVelocity = stopVelocity;
            state = State.Lurking;
            return;
        }

        Vector3 velocity = toAmbush.normalized * returnSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    public void TakeDamage(float amount, Vector3 hitDirection)
    {
        health -= amount;

        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = Color.white;
            flashUntil = Time.time + flashTime;
        }

        if (health <= 0f) Die();
    }

    private void Die()
    {
        if (room != null) room.NotifyEnemyDefeated(gameObject);
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(Application.isPlaying ? ambushPoint : transform.position, ambushRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, contactRange);
    }
}