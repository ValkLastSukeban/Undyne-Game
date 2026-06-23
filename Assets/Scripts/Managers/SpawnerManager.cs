using System.Collections;
using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    [SerializeField] private Spawners spawners = null;
    private PlayersManager playersManager;

    internal void Initialize(PlayersManager playersManager)
    {
        this.playersManager = playersManager;
    }

    internal IEnumerator InstantiateSpawnersCoroutine(GameManager gameManager, Vector3[] enemySpawnPoints, int difficultyValue)
    {
        float _difficultyFilled = 0;

        while (_difficultyFilled < difficultyValue)
        {
            EnemySpawnerData enemySpawnerData = spawners.GetEnemySpawnersByDifficulty(difficultyValue);

            if (enemySpawnPoints != null && enemySpawnerData != null)
            {
                EnemySpawner instantiatedSpawner = (Instantiate(Resources.Load("Enemy Spawner/Spawner")) as GameObject).GetComponent<EnemySpawner>();
                instantiatedSpawner.Initialize(gameManager, enemySpawnPoints, playersManager, enemySpawnerData);
                _difficultyFilled += enemySpawnerData.DifficultyValue;
            }
            else if (enemySpawnerData == null)
            {
                Debug.Log("Getting an enemy spawner returned null");
                break;
            }
            yield return null;
        }
    }
}
