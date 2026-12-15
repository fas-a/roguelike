// using UnityEngine;

// public class Room : MonoBehaviour
// {
//     // [SerializeField] private GameObject exit;

//     // private int enemiesAlive;
//     // private bool isCleared;

//     // private void OnEnable()
//     // {
//     //     EnemyStats.OnEnemyDied += HandleEnemyDied;
//     // }

//     // private void OnDisable()
//     // {
//     //     EnemyStats.OnEnemyDied -= HandleEnemyDied;
//     // }

//     // private void Start()
//     // {
//     //     if (exit != null) exit.SetActive(false);

//     //     enemiesAlive = GetComponentsInChildren<EnemyStats>().Length;
//     //     if (enemiesAlive == 0) Clear();
//     // }

//     // private void HandleEnemyDied(EnemyStats enemy)
//     // {
//     //     if (isCleared || !enemy.transform.IsChildOf(transform)) return;

//     //     enemiesAlive--;
//     //     if (enemiesAlive <= 0) Clear();
//     // }

//     // public void AddEnemies(int count)
//     // {
//     //     if (count <= 0) return;
//     //     isCleared = false;
//     //     enemiesAlive += count;
//     //     if (exit != null) exit.SetActive(false);
//     // }

//     // private void Clear()
//     // {
//     //     isCleared = true;
//     //     if (exit != null) exit.SetActive(true);
//     // }
// }
using UnityEngine;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    [SerializeField] private List<RoomExit> door;
    public Transform playerSpawnPoint;
}
