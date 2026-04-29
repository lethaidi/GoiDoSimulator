using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public bool isSpawn = false, canSpawn = false;
    public int minIndex, maxIndex;
    public PlayerMove playerMove;

    void Update()
    {
        if (playerMove.isExploded) canSpawn = false;

        if (Input.GetKeyDown(KeyCode.S))
        {
            Spawn();
        }
        if (!isSpawn && canSpawn)
        {
            isSpawn = true;
            StartCoroutine(WaitSpawn());
        }
    }

    void Spawn()
    {
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        WarnLight warn = newEnemy.GetComponent<WarnLight>();
        if (warn != null)
        {
            warn.wallMask = LayerMask.GetMask("Wall");
        }
    }

    IEnumerator WaitSpawn()
    {
        int temp = Random.Range(minIndex, maxIndex);
        yield return new WaitForSeconds(temp);
        isSpawn = false;
        Spawn();
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            canSpawn = false;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            canSpawn = false;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            canSpawn = true;
        }
    }
}
