using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns platforms upward with random X and random vertical gaps.
/// Useful for Doodle Jump style games.
/// </summary>
public class DoodlePlatformSpawner : MonoBehaviour
{
    [Header("Platform")]
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private Transform followTarget;

    [Header("Spawn Range")]
    [SerializeField] private float minX = -7f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float minYStep = 1f;
    [SerializeField] private float maxYStep = 2f;

    [Header("Amount")]
    [SerializeField] private int startPlatforms = 12;
    [SerializeField] private float spawnAheadDistance = 12f;

    private float nextY;
    private readonly List<GameObject> spawnedPlatforms = new List<GameObject>();

    private void Start()
    {
        if (followTarget == null && Camera.main != null)
        {
            followTarget = Camera.main.transform;
        }

        ResetSpawner();
    }

    private void Update()
    {
        if (platformPrefab == null || followTarget == null) return;

        float topSpawnLine = followTarget.position.y + spawnAheadDistance;
        while (nextY < topSpawnLine)
        {
            SpawnNextPlatform();
        }
    }

    public void ResetSpawner()
    {
        for (int i = spawnedPlatforms.Count - 1; i >= 0; i--)
        {
            if (spawnedPlatforms[i] != null)
            {
                Destroy(spawnedPlatforms[i]);
            }
        }

        spawnedPlatforms.Clear();
        nextY = transform.position.y;

        for (int i = 0; i < startPlatforms; i++)
        {
            SpawnNextPlatform();
        }
    }

    private void SpawnNextPlatform()
    {
        if (platformPrefab == null) return;

        float x = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(x, nextY, transform.position.z);
        GameObject platform = Instantiate(platformPrefab, spawnPosition, Quaternion.identity);
        spawnedPlatforms.Add(platform);

        nextY += Random.Range(minYStep, maxYStep);
    }
}
