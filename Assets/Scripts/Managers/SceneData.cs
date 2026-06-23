using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneData : MonoBehaviour
{
    [SerializeField] private string _sceneName = string.Empty;
    [SerializeField] private Transform[] _sceneEnemySpawnPoints = new Transform[0];
    [SerializeField] private ObjectHealth[] _destructableObjects = new ObjectHealth[0];

    internal string SceneName => _sceneName;

    private void OnValidate()
    {
        if (transform.position != Vector3.zero)
        {
            transform.position = Vector3.zero;
        }
    }

    internal Vector3[] GetEnemySpawnPoints()
    {
        Vector3[] spawnPointPositions = new Vector3[_sceneEnemySpawnPoints.Length];
        for (int i = 0; i < spawnPointPositions.Length; i++)
        {
            spawnPointPositions[i] = _sceneEnemySpawnPoints[i].position;
        }
        return spawnPointPositions;
    }

    internal IEnumerator InitializeDestructableObjects(Transform healthBarHolder)
    {
        for (int i = 0; i < _destructableObjects.Length; i++)
        {
            _destructableObjects[i].Initialize(healthBarHolder);
        }
        yield return null;
    }


}
