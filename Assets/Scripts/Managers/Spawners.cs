using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Spawners Datas", menuName = "Scriptable Objects/Spawners Datas")]
internal class Spawners : ScriptableObject
{
    [SerializeField] private EnemySpawnerData[] enemySpawnerDatas = new EnemySpawnerData[0];

    internal EnemySpawnerData GetEnemySpawnersByDifficulty(int totalDifficultyValue)
    {
        List<EnemySpawnerData> enemySpawnersAvailable = new List<EnemySpawnerData>();

        for (int i = 0; i < enemySpawnerDatas.Length; i++)
        {
            if (enemySpawnerDatas[i].DifficultyValue <= totalDifficultyValue)
            {
                enemySpawnersAvailable.Add(enemySpawnerDatas[i]);
            }
        }
        return enemySpawnersAvailable[Random.Range(0, enemySpawnersAvailable.Count)];
    }
}