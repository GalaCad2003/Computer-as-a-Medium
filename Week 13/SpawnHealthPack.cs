using UnityEngine;
using System.Collections;

public class SpawnHealthPack : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnHealthPackRoutine());
    }
    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator SpawnHealthPackRoutine()
    {
        while (isSpawning == true)
        {
            Spawn();
            
            yield return new WaitForSeconds(5f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity);
    }
}