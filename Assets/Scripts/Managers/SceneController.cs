using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [SerializeField] private float countdownTime = 3.0f;
    [SerializeField] private string androidContinueMessagePath = string.Empty;
    [SerializeField] private string standaloneContinueMessagePath = string.Empty;
    private UICanvas _uiCanvas;
    private GameObject loadingScreenContinueMessage;
    private SceneData _actualSceneData;
    private AsyncOperation _actualSceneLoadOperation;
    private bool _isLoadingNextScene;

    internal SceneData ActualSceneData => _actualSceneData;
    internal void SetUICanvas(UICanvas uiCanvas) => _uiCanvas = uiCanvas;

    internal void Initialize()
    {
        _isLoadingNextScene = false;
        SetContinueMessage();
    }

    private void SetContinueMessage()
    {
#if UNITY_ANDROID
        loadingScreenContinueMessage = Instantiate(Resources.Load(androidContinueMessagePath) as GameObject, transform);
#endif
#if UNITY_STANDALONE
        loadingScreenContinueMessage = Instantiate(Resources.Load(standaloneContinueMessagePath) as GameObject, transform);
#endif
    }

    internal IEnumerator LoadPlaySceneCoroutine(bool shouldCountdown, SceneData playSceneData)
    {
        if (_isLoadingNextScene)
        {
            Debug.LogWarning("Scene Controller is already loading a scene");
            yield return null;
        }

        _isLoadingNextScene = true;

        _actualSceneData = playSceneData;

        if (shouldCountdown)
        {
            _uiCanvas.ShowNextLevelMessage();

            yield return new WaitForSecondsRealtime(countdownTime);

            _uiCanvas.HideNextLevelMessage();
        }
        
        yield return StartCoroutine(ShowLoadingScreenCoroutine());
        yield return StartCoroutine(StartLoadingPlaySceneCoroutine(_actualSceneData.SceneName));

        _isLoadingNextScene = false;
    }

    private IEnumerator ShowLoadingScreenCoroutine()
    {
        _actualSceneLoadOperation = SceneManager.LoadSceneAsync(SceneNames.LoadingScreen, LoadSceneMode.Single);
        while (!_actualSceneLoadOperation.isDone)
        {
            yield return null;
        }
        yield return StartCoroutine(CleanAsyncOperationCoroutine());
    }

    private IEnumerator CleanAsyncOperationCoroutine()
    {
        _actualSceneLoadOperation = null;
        yield return new WaitForSecondsRealtime(0.1f);
    }

    private IEnumerator StartLoadingPlaySceneCoroutine(string _sceneToLoad)
    {
        _actualSceneLoadOperation = SceneManager.LoadSceneAsync(_sceneToLoad, LoadSceneMode.Single);
        _actualSceneLoadOperation.allowSceneActivation = false;

        while (_actualSceneLoadOperation.progress < 0.9f)
        {
            yield return null;
        }
        loadingScreenContinueMessage.SetActive(true);
    }

    internal IEnumerator FinishLoadingPlaySceneCoroutine()
    {
        _actualSceneLoadOperation.allowSceneActivation = true;
        loadingScreenContinueMessage.SetActive(false);
        while (!_actualSceneLoadOperation.isDone)
        {
            yield return null;
        }
        yield return StartCoroutine(CleanAsyncOperationCoroutine());
        FindSceneData();
    }

    private void FindSceneData()
    {
        if (FindObjectOfType<SceneData>() == null)
        {
            _actualSceneData = Instantiate(_actualSceneData).GetComponent<SceneData>();
        }
        else
        {
            _actualSceneData = FindObjectOfType<SceneData>();
        }
    }

    internal Scene GetActiveScene()
    {
        return SceneManager.GetActiveScene();
    }

    internal IEnumerator LoadSceneCoroutine(string sceneName)
    {
        if (!_isLoadingNextScene)
        {
            _actualSceneLoadOperation = SceneManager.LoadSceneAsync(sceneName);
        }
        while (!_actualSceneLoadOperation.isDone)
        {
            yield return null;
        }
        CleanAsyncOperationCoroutine();
    }
}
