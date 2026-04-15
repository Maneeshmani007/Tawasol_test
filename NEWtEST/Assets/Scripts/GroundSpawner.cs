using UnityEngine;
using System.Collections.Generic;

public class GroundSpawner : MonoBehaviour
{
    [Header("Tile Settings")]
    [SerializeField] GameObject groundTile;
    [SerializeField] int poolSize = 20;

    [Header("World Settings")]
    [SerializeField] int tilesToKeepBehind = 2;

    Queue<GameObject> tilePool = new Queue<GameObject>();
    List<GameObject> activeTiles = new List<GameObject>();
    Dictionary<GameObject, GroundTile> tileCache = new Dictionary<GameObject, GroundTile>();

    Vector3 nextSpawnPoint;
    float tileLength;

    Transform player; // 🔥 assigned via GameManager

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(groundTile);
            obj.SetActive(false);

            tilePool.Enqueue(obj);
            tileCache[obj] = obj.GetComponent<GroundTile>();
        }
    }

    private void Start()
    {
        nextSpawnPoint = transform.position;

        // ✅ Scale-safe tile length
        Renderer rend = groundTile.GetComponentInChildren<Renderer>();
        tileLength = rend.bounds.size.z;

        for (int i = 0; i < 10; i++)
        {
            SpawnTile(i >= 3);
        }
    }

    private void Update()
    {
        CheckAndRemoveTiles();
    }

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

    public void SpawnTile(bool spawnItems)
    {
        GameObject tile = GetTileFromPool();

        tile.transform.position = nextSpawnPoint;
        tile.transform.rotation = Quaternion.identity;
        tile.SetActive(true);

        Transform endPoint = tile.transform.Find("EndPoint");
        nextSpawnPoint = endPoint.position;

        GroundTile gt = tileCache[tile];
        gt.Init(this);
        gt.ResetTile();

        if (spawnItems)
        {
            gt.SpawnObstacle();
            gt.SpawnCoins();
        }

        activeTiles.Add(tile);
    }

    void CheckAndRemoveTiles()
    {
        if (player == null || activeTiles.Count == 0) return;

        GameObject firstTile = activeTiles[0];

        if (player.position.z - firstTile.transform.position.z > tilesToKeepBehind * tileLength)
        {
            activeTiles.RemoveAt(0);
            ReturnTile(firstTile);
        }
    }

    GameObject GetTileFromPool()
    {
        return tilePool.Count > 0 ? tilePool.Dequeue() : CreateNewTile();
    }

    GameObject CreateNewTile()
    {
        GameObject obj = Instantiate(groundTile);
        tileCache[obj] = obj.GetComponent<GroundTile>();
        return obj;
    }

    public void ReturnTile(GameObject tile)
    {
        tile.SetActive(false);
        tilePool.Enqueue(tile);
    }

    public Vector3 GetPlayerSpawnPosition()
    {
        if (activeTiles.Count > 0)
        {
            return activeTiles[0].transform.position + Vector3.up * 1f;
        }

        return transform.position + Vector3.up * 1f;
    }
}