using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Spawner Data", menuName = "Scriptable Objects/Spawner Data")]
public class EnemySpawnerData : ScriptableObject
{
    [SerializeField] private PoolableEnemy enemyPrefab = null;
    [SerializeField] private int maxSpawnedUnits = 1;
    [SerializeField] private float secondsBetweenSpawns = 5;
    [SerializeField] private float minSpawnDistanceFromPlayer = 5;
    [SerializeField] private float difficultyValue = 1;

    internal PoolableEnemy EnemyPrefab => enemyPrefab;
    internal int MaxSpawnedUnits => maxSpawnedUnits;
    internal float SecondsBetweenSpawns => secondsBetweenSpawns;
    internal float MinSpawnDistanceFromPlayer => minSpawnDistanceFromPlayer;
    internal float DifficultyValue => difficultyValue;
}
