using System.Collections.Generic;
using UnityEngine;

public class RoomEncounter : MonoBehaviour
{
    [Header("Bu odadaki dusmanlar")]
    [SerializeField] private List<GameObject> enemies = new List<GameObject>();

    [SerializeField] private List<DoorController> doorsToOpen = new List<DoorController>();

    [Header("Durum")]
    [SerializeField] private bool startsLocked = true;

    public bool IsCleared { get; private set; }

    private int aliveCount;

    private void Start()
    {
        // Null olanlari (silinmis referanslar) ayikla
        enemies.RemoveAll(e => e == null);
        aliveCount = enemies.Count;

        if (aliveCount == 0)
        {
            // Odada hic dusman yoksa (ornegin sadece gecis odasi) direkt acik say
            ClearRoom();
            return;
        }

        if (!startsLocked)
        {
            foreach (DoorController door in doorsToOpen)
                door.SetOpenInstant(true);
        }
    }

    public void RegisterEnemy(GameObject enemy)
    {
        if (!enemies.Contains(enemy))
        {
            enemies.Add(enemy);
            aliveCount++;
        }
    }

    public void NotifyEnemyDefeated(GameObject enemy)
    {
        if (!enemies.Remove(enemy)) return;

        aliveCount = Mathf.Max(0, aliveCount - 1);

        if (aliveCount <= 0 && !IsCleared)
        {
            ClearRoom();
        }
    }

    private void ClearRoom()
    {
        IsCleared = true;
        foreach (DoorController door in doorsToOpen)
        {
            if (door != null) door.Open();
        }
        Debug.Log($"{name}: oda temizlendi, kapilar aciliyor.");
    }
}