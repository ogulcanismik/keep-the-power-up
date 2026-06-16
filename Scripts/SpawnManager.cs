using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] generatorPrefabs;
    public GameObject[] housePrefabs;


    public float timeScale = .2f;
    float timeScaleIncrement = 0.01f;

    public int gridSize;
    public int collisionRadius;
    public int gridX = 8;
    public int gridZ = 8;

    private int favoredRandX1, favoredRandX2, favoredRandZ1, favoredRandZ2;

    [SerializeField] float clusterChanceBig = 0;
    [SerializeField] float clusterChanceSmall = 0;
    public int houseCount = 0;



    void Start()
    {
        favoredRandX1 = Random.Range(gridX * -1, 0);
        favoredRandX2 = Random.Range(0, gridX);
        favoredRandZ1 = Random.Range(gridZ * -1, 0);
        favoredRandZ2 = Random.Range(0, gridZ);

        InvokeRepeating("SpawnHouses", 2f*(1/timeScale), 5f*(1/timeScale));
        InvokeRepeating("SpawnGenerators", 0f, 38f*(1/timeScale));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnHouses()
    {
        if(GameManager.gameRunning){
        int maxAttempts = 10; 
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            int randomPrefabIndex = Random.Range(0, housePrefabs.Length);

            int[] coords = CustomRand(attempts >= maxAttempts);
            int randx = coords[0];
            int randz = coords[1];

            Vector3 spawnPosition = new Vector3(randx * gridSize, 10, randz * gridSize);
            var hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);

            if (hitColliders.Length > 1)
            {
                spawnPosition = InsistAdjacentCells(spawnPosition);
                hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
            }

            if (hitColliders.Length <= 1)
            {
                Vector3 position = spawnPosition;
                Quaternion rotation = Quaternion.Euler(0, Random.Range(0, 4)*90, 0);
                Instantiate(housePrefabs[randomPrefabIndex], position, rotation);
                houseCount++;
                if (houseCount % 6 == 0)
                {
                    GameManager.Instance.ProposeCard();
                }

                //timeScale = timeScale + timeScaleIncrement;
                Time.timeScale = timeScale;
                return;
            }

            attempts++;
        }}
    }

    Vector3 LookAdjacentCells(Collider[] hitColliders, Vector3 spawnPosition)
    {
        if (hitColliders.Length > 1)
        {
            spawnPosition.x -= gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.z += gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.x += gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.x += gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.z -= gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.z -= gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.x -= gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        if (hitColliders.Length > 1)
        {
            spawnPosition.x -= gridSize;
            hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius);
        }
        return spawnPosition;
    }

    Vector3 InsistAdjacentCells(Vector3 spawnPosition)
    {
        int radius = 1;
        int maxRadius = 20; 

        while (radius < maxRadius)
        {
            List<Vector3> candidates = GetRingCandidates(spawnPosition, radius);
            ShuffleList(candidates);

            foreach (Vector3 testPos in candidates)
            {          
                Collider[] hits = Physics.OverlapSphere(testPos, collisionRadius);

                if (hits.Length <= 1)
                {
                    return testPos;
                }
            }
            radius++;
        }

        return spawnPosition;
    }

    void SpawnGenerators()
    {
        if (GameManager.gameRunning)
        {
            int randomPrefabIndex = Random.Range(0, generatorPrefabs.Length);

            int randx = Random.Range(gridX * -1, gridX);
            int randz = Random.Range(gridZ * -1, gridZ);

            Vector3 spawnPosition = new Vector3(randx * gridSize + gridSize / 2, 10, randz * gridSize + gridSize / 2);
            var hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius * 2);

            while (hitColliders.Length > 1)
            {
                randx = Random.Range(gridX * -1, gridX);
                randz = Random.Range(gridZ * -1, gridZ);

                spawnPosition = new Vector3(randx * gridSize + gridSize / 2, 10, randz * gridSize + gridSize / 2);
                hitColliders = Physics.OverlapSphere(spawnPosition, collisionRadius * 2);
            }
            if (hitColliders.Length <= 1)
            {
                Vector3 position = spawnPosition;
                Quaternion rotation = Quaternion.Euler(0, Random.Range(0, 4) * 90, 0);
                Instantiate(generatorPrefabs[randomPrefabIndex], position, rotation);
            }

        }
    }

    int[] CustomRand(bool forceRandom)
    {
        int[] result = new int[2];
        float dice = Random.Range(0f, 100f);
        if (forceRandom)
        {
            result[0] = Random.Range(gridX * -1, gridX);
            result[1] = Random.Range(gridZ * -1, gridZ);
            return result;
        }
        else if (dice < clusterChanceBig)
        {
            result[0] = favoredRandX1;
            result[1] = favoredRandZ1;
            return result;
        }
        else if (dice < clusterChanceBig + clusterChanceSmall)
        {
            result[0] = favoredRandX2;
            result[1] = favoredRandZ2;
            return result;
        }
        else
        {
            result[0] = Random.Range(gridX * -1, gridX);
            result[1] = Random.Range(gridZ * -1, gridZ);
            return result;
        }
    }

    List<Vector3> GetRingCandidates(Vector3 center, int radius)
    {
        List<Vector3> rings = new List<Vector3>();


        for (int x = -radius; x <= radius; x++)
        {
            rings.Add(center + new Vector3(x * gridSize, 0, radius * gridSize));
            rings.Add(center + new Vector3(x * gridSize, 0, -radius * gridSize));
        }

        for (int z = -radius + 1; z < radius; z++)
        {
            rings.Add(center + new Vector3(radius * gridSize, 0, z * gridSize));
            rings.Add(center + new Vector3(-radius * gridSize, 0, z * gridSize));
        }

        return rings;
    }


    void ShuffleList<T>(List<T> list)
    {
    for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }


}
