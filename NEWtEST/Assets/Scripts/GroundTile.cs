using UnityEngine;
using System.Collections.Generic;

public class GroundTile : MonoBehaviour
{
    GroundSpawner groundSpawner;

    [SerializeField] Collider tileCollider;

    // 🔥 Track spawned objects
    List<GameObject> spawnedCoins = new List<GameObject>();
    List<GameObject> spawnedObstacles = new List<GameObject>();

    private void Awake()
    {
        tileCollider = GetComponent<Collider>(); // cache
    }

    public void Init(GroundSpawner spawner)
    {
        groundSpawner = spawner;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            groundSpawner.SpawnTile(true);
        }
    }

    // 🔥 Reset pooled objects
    public void ResetTile()
    {
        // Return coins to pool
        foreach (var coin in spawnedCoins)
        {
            CoinPool.Instance.Return(coin);
        }

        // Return obstacles to pool
        foreach (var obs in spawnedObstacles)
        {
            ObstaclePool.Instance.Return(obs);
        }

        spawnedCoins.Clear();
        spawnedObstacles.Clear();
    }

    // 🔥 Spawn obstacle using pool
    public void SpawnObstacle()
    {
        int index = Random.Range(0, 2);
        Transform spawnPoint = transform.GetChild(index);

        GameObject obj = ObstaclePool.Instance.Get();
        obj.transform.position = spawnPoint.position;
        obj.transform.rotation = Quaternion.identity;
        obj.transform.SetParent(transform);

        spawnedObstacles.Add(obj);
    }

    // 🔥 Spawn coins using pool
    public void SpawnCoins()
    {
        int coinsToSpawn = 3; // 🔥 Reduced from 10 → BIG performance gain

        for (int i = 0; i < coinsToSpawn; i++)
        {
            GameObject coin = CoinPool.Instance.Get();
            coin.transform.position = GetRandomPoint();
            coin.transform.SetParent(transform);

            spawnedCoins.Add(coin);
        }
    }

    Vector3 GetRandomPoint()
    {
        Bounds bounds = tileCollider.bounds;

        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            bounds.min.y + 11f, // 🔥 fixed height (was 12f ❌ too high)
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
}