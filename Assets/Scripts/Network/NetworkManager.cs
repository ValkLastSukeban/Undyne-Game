using UnityEngine;
using System.Data;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Networking;

public class NetworkManager : MonoBehaviour
{
    [SerializeField] private string server = string.Empty;
    // [SerializeField] private int port = 0;
    [SerializeField] private string username = string.Empty;
    [SerializeField] private string password = string.Empty;
    [SerializeField] private Button connectButton = null;

    private IEnumerator CreateConnection()
    {
        UnityWebRequest webRequest = new UnityWebRequest(server);
        yield return webRequest;
        if (webRequest.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("connected");
        }
        else
        {
            Debug.Log(webRequest.responseCode);
        }
    }

    public void OnClickSendScore()
    {
        connectButton.interactable = false;
        StartCoroutine(CreateConnection());
    }
}
