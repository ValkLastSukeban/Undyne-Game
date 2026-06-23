using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ObjectPool))]
public class EnemySpawner : MonoBehaviour
{
    private Vector3[] sceneEnemySpawnPoints;
    private GameManager gameManager;
    private ObjectPool enemyPool;
    private int maxSpawnedUnits;
    private float secondsBetweenSpawns;
    private float minSpawnDistanceFromPlayer;
    private PlayersManager _playersManager;

    private int _actualSpawnedUnits = 0;
    private bool _isSpawning = false;
    private int _numberOfSpawningTries; //Contar as tentativas para evitar stack overflow da função
    private Vector3 _randomPosition;

    private void Awake()
    {
        enemyPool = GetComponent<ObjectPool>();
    }

    internal void Initialize(GameManager gameManager, Vector3[] sceneEnemySpawnPoints, PlayersManager playersManager, EnemySpawnerData spawnerData)
    {
        this.gameManager = gameManager;
        this.sceneEnemySpawnPoints = sceneEnemySpawnPoints;
        this._playersManager = playersManager;
        maxSpawnedUnits = spawnerData.MaxSpawnedUnits;
        secondsBetweenSpawns = spawnerData.SecondsBetweenSpawns;
        minSpawnDistanceFromPlayer = spawnerData.MinSpawnDistanceFromPlayer;
        enemyPool.SetPoolableObject(spawnerData.EnemyPrefab);
    }

    private void Update()
    {
        TryToSpawn();
    }

    private void TryToSpawn()
    {
        if (!_isSpawning && _actualSpawnedUnits < maxSpawnedUnits)
        {
            StartCoroutine(SpawnEnemyCoroutine());
        }
    }

    private IEnumerator SpawnEnemyCoroutine()
    {
        _isSpawning = true;

        GameObject enemyToSpawn = enemyPool.GetPoolObject();

        enemyToSpawn.GetComponent<PoolableEnemy>().SetOwnerSpawner(this);

        _actualSpawnedUnits++;

        _numberOfSpawningTries = 0;
        enemyToSpawn.transform.position = RandomizeSpawnPoint();

        enemyToSpawn.gameObject.SetActive(true);
        enemyToSpawn.GetComponent<EnemyController>().Initialize(_playersManager, gameManager.GetHealthBarHolder().transform);

        yield return new WaitForSeconds(secondsBetweenSpawns);

        _isSpawning = false;
    }

    private Vector3 RandomizeSpawnPoint()
    {
        _randomPosition = sceneEnemySpawnPoints[Random.Range(0, sceneEnemySpawnPoints.Length)];

        if (Vector3.Distance(_randomPosition, _playersManager.GetPlayerPosition(0)) > minSpawnDistanceFromPlayer)
        {
            return _randomPosition;
        }
        else if(_numberOfSpawningTries <= sceneEnemySpawnPoints.Length)
        {
            _numberOfSpawningTries++;
            return RandomizeSpawnPoint();
        }
        else
        {
            Debug.LogWarning("Spawn point not found, instantiation will be on first scene enemy spawn point");
            _randomPosition = sceneEnemySpawnPoints[0];
        }
        return _randomPosition;
    }

    internal void OnEnemyKilled()
    {
        gameManager.OnEnemyKilled();
        DecreaseEnemyCount();
    }

    private void DecreaseEnemyCount()
    {
        _actualSpawnedUnits--;
    }
}
