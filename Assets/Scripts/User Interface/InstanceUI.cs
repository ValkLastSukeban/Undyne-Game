using UnityEngine;
using UnityEngine.SceneManagement;

public class InstanceUI : MonoBehaviour
{
    private void Awake()
    {
        SceneManager.LoadSceneAsync("UIScene", LoadSceneMode.Additive);
    }
}
