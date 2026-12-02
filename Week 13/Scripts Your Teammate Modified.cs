// HealthPickup.cs
using UnityEngine;
public class HealthPickup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null) return;

        if (playerHealth.health >= 100) return;

        playerHealth.health = Mathf.Min(playerHealth.health + 10, 100);
        Destroy(gameObject);
    }
}

// SpawnHealth.cs
using UnityEngine;
using System.Collections;
public class SpawnHealth : MonoBehaviour
{
    public GameObject healthPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
void Start()
    {
        StartCoroutine(SpawnHealthNow());
    }
    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator SpawnHealthNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);
        Destroy(Instantiate(healthPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}