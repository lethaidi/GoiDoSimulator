using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemyAI : MonoBehaviour
{
    public GameObject prefab;
    public Transform spawnPoint;
    public float indexTime = 2f;

    private bool isSpawning = false;

    // Danh sách lưu các Customer đã spawn enemy
    private HashSet<GameObject> spawnedCustomers = new HashSet<GameObject>();

    void Update()
    {
        if (isSpawning) return;

        // Tìm tất cả customer trong scene
        GameObject[] customers = GameObject.FindGameObjectsWithTag("Customer");

        // Không có customer → thoát
        if (customers.Length == 0) return;

        // Tìm Customer mới chưa spawn enemy lần nào
        foreach (GameObject c in customers)
        {
            if (!spawnedCustomers.Contains(c))
            {
                StartCoroutine(SpawnForCustomer(c));
                break;
            }
        }
    }

    IEnumerator SpawnForCustomer(GameObject customer)
    {
        isSpawning = true;

        yield return new WaitForSeconds(indexTime);

        Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        // Lưu lại rằng customer này đã được spawn enemy
        spawnedCustomers.Add(customer);

        isSpawning = false;
    }
}
