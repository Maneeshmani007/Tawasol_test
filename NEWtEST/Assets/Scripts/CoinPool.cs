using UnityEngine;
using System.Collections.Generic;

public class CoinPool : MonoBehaviour
{
    public static CoinPool Instance;

    [SerializeField] GameObject coinPrefab;
    [SerializeField] int poolSize = 50;

    Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(coinPrefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        if (pool.Count > 0)
        {
            GameObject coin = pool.Dequeue();
            coin.SetActive(true);
            return coin;
        }

        return Instantiate(coinPrefab);
    }

    public void Return(GameObject coin)
    {
        coin.SetActive(false);
        pool.Enqueue(coin);
    }
}