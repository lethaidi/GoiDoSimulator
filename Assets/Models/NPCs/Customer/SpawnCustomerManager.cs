using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCustomerManager : MonoBehaviour
{
    public List<GameObject> prefabs;
    public List<Transform> spawnPoints;

    private bool isSpawning = false;

    void Update()
    {
        // Nếu không có customer trong scene → spawn mới
        if (!isSpawning && FindObjectOfType<CustomerCall>() == null)
        {
            StartCoroutine(WaitSpawn());
        }
    }

    IEnumerator WaitSpawn()
    {
        isSpawning = true;

        // random thời gian chờ 3–7 giây chẳng hạn
        float waitTime = Random.Range(3f, 7f);
        yield return new WaitForSeconds(waitTime);

        Spawn();

        isSpawning = false;
    }

    void Spawn()
    {
        int index = Random.Range(0, spawnPoints.Count);
        Transform spawnPoint = spawnPoints[index];

        GameObject prefab = prefabs[Random.Range(0, prefabs.Count)];

        Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
    }
}
