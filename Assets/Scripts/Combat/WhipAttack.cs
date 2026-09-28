using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Sol tikla kirbac saldirisi. 
/// icindeki IDamageable nesnelere saldiri basina bir kez hasar verir.

public class WhipAttack : MonoBehaviour
{
    [Header("Saldiri")]
    [SerializeField] private float damage = 10f;
    [Tooltip("Tiklama ile vurus ani arasindaki gecikme (savurma hissi)")]
    [SerializeField] private float windup = 0.06f;
    [Tooltip("Kirbacin gorunur ve aktif kaldigi sure")]
    [SerializeField] private float activeTime = 0.12f;
    [SerializeField] private float cooldown = 0.35f;

    [Header("Vurus Alani (karakterin yerel uzayinda)")]
    [SerializeField] private Vector3 hitboxCenter = new Vector3(0f, 0.5f, 1.75f);
    [SerializeField] private Vector3 hitboxSize = new Vector3(1.2f, 1f, 3f);
    [SerializeField] private LayerMask targetLayers = ~0;

    [Header("Gorsel (istege bagli)")]
    [Tooltip("Saldiri sirasinda acilip kapanan placeholder kirbac modeli")]
    [SerializeField] private GameObject whipVisual;

    private bool isAttacking;
    private float nextAttackTime;

    private void Start()
    {
        if (whipVisual != null) whipVisual.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isAttacking && Time.time >= nextAttackTime)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + cooldown;

        yield return new WaitForSeconds(windup);

        if (whipVisual != null) whipVisual.SetActive(true);
        DealDamage();

        yield return new WaitForSeconds(activeTime);

        if (whipVisual != null) whipVisual.SetActive(false);
        isAttacking = false;
    }

    private void DealDamage()
    {
        Vector3 worldCenter = transform.TransformPoint(hitboxCenter);
        Collider[] hits = Physics.OverlapBox(
            worldCenter, hitboxSize * 0.5f, transform.rotation, targetLayers,
            QueryTriggerInteraction.Ignore);

        // Ayni nesne birden fazla collider'a sahipse iki kez vurma
        HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();

        foreach (Collider hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue; // kendine vurma

            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target == null || !alreadyHit.Add(target)) continue;

            Vector3 direction = (hit.transform.position - transform.position).normalized;
            target.TakeDamage(damage, direction);
        }
    }

    // Sahne gorunumunde vurus alanini goster 
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(hitboxCenter, hitboxSize);
    }
}