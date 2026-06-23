using System.Collections.Generic;
using UnityEngine;

public class LoadingScreenMessage : MonoBehaviour
{
    [SerializeField] private List<GameObject> _messages = new List<GameObject>();
    [SerializeField] private GameObject _standaloneTutorialMessage = null;
    [SerializeField] private GameObject _androidTutorialMessage = null;
    private GameObject _messageToBeShown;

    private void OnEnable()
    {
        ShowMessage();
    }

    private void ShowMessage()
    {
        if (IsFirstTimePlaying())
        {
#if UNITY_ANDROID
            _messageToBeShown = _androidTutorialMessage;
#endif
#if UNITY_STANDALONE
            _messageToBeShown = _standaloneTutorialMessage;
#endif
        }
        else
        {
            _messageToBeShown = _messages[Random.Range(0, _messages.Count)];
            _messageToBeShown.SetActive(true);
        }
        
    }

    private bool IsFirstTimePlaying()
    {
        if (PlayerPrefs.GetInt("isFirstTimePlaying") != 0)
        {
            PlayerPrefs.SetInt("isFirstTimePlaying", 0);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    private void OnDisable()
    {
        if(_messageToBeShown != null)
        {
            _messageToBeShown.SetActive(false);
        }
    }
}
