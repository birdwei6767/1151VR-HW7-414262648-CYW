using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [System.Serializable]
    public struct CoinSpawnEntry
    {
        public string label;
        public FallingCoin prefab;
        [Range(0f, 100f)] public float rate;
    }

    [Header("Coin Prefab and Rate")]
    [SerializeField] private CoinSpawnEntry[] coinEntries = new CoinSpawnEntry[]
    {
        new CoinSpawnEntry { label = "Gold Coin (1000)", prefab = null, rate = 10f },
        new CoinSpawnEntry { label = "Silver Coin (100)", prefab = null, rate = 30f },
        new CoinSpawnEntry { label = "Copper Coin (10)", prefab = null, rate = 60f }
    };

    [Header("Spawn and fall parameter")]
    [SerializeField] private float spawnInterval = 0.8f;
    [SerializeField] private float fallSpeed = 6f;
    [SerializeField] private float spawnY = 7f;
    [SerializeField] private float minX = -7f;
    [SerializeField] private float maxX = 7f;
    [SerializeField] private float destroyY = -6f;

    private float timer;
    private bool isSpawning = true;
    private GameDirector director;

    private void Reset()
    {
        coinEntries = new CoinSpawnEntry[]
        {
            new CoinSpawnEntry { label = "Gold Coin (1000)", prefab = null, rate = 10f },
            new CoinSpawnEntry { label = "Silver Coin (100)", prefab = null, rate = 30f },
            new CoinSpawnEntry { label = "Copper Coin (10)", prefab = null, rate = 60f }
        };
    }

    public void SetDirector(GameDirector gameDirector)
    {
        director = gameDirector;
    }

    public void SetSpawningEnabled(bool enabled)
    {
        isSpawning = enabled;
    }

    private void Update()
    {
        if (!isSpawning || coinEntries == null || coinEntries.Length == 0)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        FallingCoin selectedPrefab = PickCoinByRate();
        if (selectedPrefab == null) return;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, transform.position.z);

        FallingCoin coinInstance = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);
        coinInstance.Initialize(fallSpeed, destroyY);

        if (director != null)
        {
            coinInstance.OnCaught += director.HandleCoinCaught;
        }
    }

    private FallingCoin PickCoinByRate()
    {
        float totalRate = 0f;
        for (int i = 0; i < coinEntries.Length; i++)
        {
            if (coinEntries[i].prefab != null && coinEntries[i].rate > 0f)
            {
                totalRate += coinEntries[i].rate;
            }
        }

        if (totalRate <= 0f) return null;

        float roll = Random.Range(0f, totalRate);
        float cumulative = 0f;

        for (int i = 0; i < coinEntries.Length; i++)
        {
            if (coinEntries[i].prefab == null || coinEntries[i].rate <= 0f)
                continue;

            cumulative += coinEntries[i].rate;
            if (roll <= cumulative)
            {
                return coinEntries[i].prefab;
            }
        }

        return coinEntries[coinEntries.Length - 1].prefab;
    }
}