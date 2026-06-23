using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayersManager : MonoBehaviour
{
    [SerializeField] private GameObject _playerPrefab = null;
    private List<GameObject> players = new List<GameObject>();

    internal IEnumerator InstantiatePlayerCoroutine(GameManager gameManager, UICanvas uiCanvas)
    {
        GameObject instantiatedPlayer = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
        instantiatedPlayer.GetComponent<PlayerHealth>().SetHealthbar(uiCanvas.PlayerHealthbar);
        instantiatedPlayer.GetComponent<PlayerController>().Initialize(gameManager);
        AddPlayer(instantiatedPlayer);
        yield return null;
    }

    private void AddPlayer(GameObject playerToAdd)
    {
        players.Add(playerToAdd);
    }

    internal void ClearPlayersList()
    {
        players.Clear();
        players.TrimExcess();
    }

    internal Vector3 GetPlayerPosition(int playerID)
    {
        if (players.Count == 0)
        {
            Debug.LogWarning("There's no players registered");
            return Vector3.zero;
        }
        else if (players[playerID] == null)
        {
            Debug.LogWarning("There's no players registered at given ID: " + playerID);
            return Vector3.zero;
        }
        return players[playerID].transform.position;
    }

    internal IEnumerator StorePlayersStats()
    {   
        yield return null;
    }

    internal int GetRandomPlayerID()
    {
        return UnityEngine.Random.Range(0,players.Count);
    }

    internal Transform GetRandomPlayerTransform()
    {
        int randomizedPlayerIndex = UnityEngine.Random.Range(0, players.Count);
        if (PlayerExists(randomizedPlayerIndex))
        {
            return players[randomizedPlayerIndex].transform;
        }
        else
        {
            return transform;
        }
    }

    internal Transform GetLastAddedPlayer()
    {
        return players[players.Count - 1].transform;
    }

    private bool PlayerExists(int index)
    {
        if (players[index] != null)
        {
            return true;
        }
        else
        {
            Debug.Log("Player not found");
            return false;
        }
    }
}
