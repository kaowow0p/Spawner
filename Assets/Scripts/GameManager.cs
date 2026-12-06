using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const float WaitBeforeSpawn = 2f;

    [SerializeField] private List<Spawner> _spawners;

    private void Start()
    {
        StartCoroutine(StartSpawnRoutine());
    }

    private IEnumerator StartSpawnRoutine()
    {
        WaitForSeconds waitForSeconds = new WaitForSeconds(WaitBeforeSpawn);

        while (true)
        {
            yield return waitForSeconds;
            Spawner spawner = GetRandomSpawner();
            spawner.Spawn();
        }
    }

    private Spawner GetRandomSpawner()
    {
        return _spawners[Random.Range(0, _spawners.Count)];
    }
}
