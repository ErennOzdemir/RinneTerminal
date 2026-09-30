using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DoorTriggerZone : MonoBehaviour
{
    [Header("Acilacak kapilar")]
    [SerializeField] private List<DoorController> doorsToOpen = new List<DoorController>();

    [Header("Ayar")]
    [Tooltip("Isaretliyse sadece Player tag'li nesne tetikler")]
    [SerializeField] private string playerTag = "Player";

    [Tooltip("Isaretliyse bir kez tetiklenir, tekrar girince yeniden acmaya calismaz")]
    [SerializeField] private bool triggerOnce = true;

    public bool HasTriggered { get; private set; }

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (!col.isTrigger)
        {
            Debug.LogWarning($"{name}: Collider 'Is Trigger' isaretli degil, otomatik isaretleniyor.");
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && HasTriggered) return;
        if (!string.IsNullOrEmpty(playerTag) && !other.CompareTag(playerTag)) return;

        HasTriggered = true;

        foreach (DoorController door in doorsToOpen)
        {
            if (door != null) door.Open();
        }

        Debug.Log($"{name}: tetiklendi, kapilar aciliyor.");
    }
}