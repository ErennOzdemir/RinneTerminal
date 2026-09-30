using UnityEngine;

/// Kirbaci test etmek icin basit hedef. Vurulunca rengi yanip soner ve konsola yazar.

public class DummyTarget : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 30f;
    [SerializeField] private float flashTime = 0.1f;
    [SerializeField] private RoomEncounter room;

    private Renderer rend;
    private Color originalColor;
    private float flashUntil;

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalColor = rend.material.color;
    }

    public void TakeDamage(float amount, Vector3 hitDirection)
    {
        health -= amount;
        Debug.Log($"{name} hasar aldi: {amount}, kalan can: {health}");

        if (rend != null)
        {
            rend.material.color = Color.white;
            flashUntil = Time.time + flashTime;
        }

        if (health <= 0f)
        {
            if (room != null) room.NotifyEnemyDefeated(gameObject);
            Destroy(gameObject);
        }


    }

    private void Update()
    {
        if (rend != null && flashUntil > 0f && Time.time >= flashUntil)
        {
            rend.material.color = originalColor;
            flashUntil = 0f;
        }
    }
}