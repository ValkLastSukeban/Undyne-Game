using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CameraManager))]
[RequireComponent(typeof(SpawnerManager))]
[RequireComponent(typeof(SceneController))]
[RequireComponent(typeof(TimeManager))]
[RequireComponent(typeof(KillCounter))]
[RequireComponent(typeof(PlayersManager))]
public class GameManager : MonoBehaviour
{
    [SerializeField] private Scenes _playScenesData = null;
    [SerializeField] private string _mainMenuCanvasPath = "Interface/Main Menu Canvas";
    [SerializeField] private string _uiCanvasPath = "Interface/UI Canvas";
    [SerializeField] private string _healthBarHolderPath = "Interface/HealthBar Holder";
    private UICanvas _uiCanvas;
    private HealthBarHolder _healthBarHolder;
    private CameraManager _cameraManager;
    private SceneController _sceneController;
    private SpawnerManager _spawnerManager;
    private TimeManager _timeManager;
    private KillCounter _killCounter;
    private PlayersManager _playersManager;
    private InputActions _inputActions;
    private int _actualLevelNumber;

    internal HealthBarHolder GetHealthBarHolder()
    {
        if (_healthBarHolder == null)
        {
            _healthBarHolder = Instantiate(Resources.Load(_healthBarHolderPath) as GameObject).GetComponent<HealthBarHolder>();
        }
        return _healthBarHolder;
    }

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        _cameraManager = GetComponent<CameraManager>();
        _sceneController = GetComponent<SceneController>();
        _spawnerManager = GetComponent<SpawnerManager>();
        _timeManager = GetComponent<TimeManager>();
        _killCounter = GetComponent<KillCounter>();
        _playersManager = GetComponent<PlayersManager>();
        _uiCanvas = GetComponentInChildren<UICanvas>();
        _inputActions = new InputActions();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }
    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void Start()
    {
        InstantiateMainMenuCanvas();
        _sceneController.Initialize();
        _spawnerManager.Initialize(_playersManager);
        _killCounter.Initialize(this);
        _actualLevelNumber = 1;
    }

    private void InstantiateMainMenuCanvas()
    {
        if (_sceneController.GetActiveScene().name == SceneNames.MainMenu)
        {
            MainMenu instantiatedMenu = (Instantiate(Resources.Load(_mainMenuCanvasPath)) as GameObject).GetComponent<MainMenu>();
            instantiatedMenu.Initialize(this);
        }
    }

    internal void StartNewGame()
    {
        _actualLevelNumber = 1;
        _killCounter.ResetLevelKillCount();
        _killCounter.ResetTotalKillCount();
        StartCoroutine(LoadNextPlaySceneCoroutine(false));
    }

    private IEnumerator LoadNextPlaySceneCoroutine(bool shouldCountdown)
    {
        _timeManager.PauseGame();
        yield return StartCoroutine(_playersManager.StorePlayersStats());
        yield return StartCoroutine(_sceneController.LoadPlaySceneCoroutine(shouldCountdown, _playScenesData.GetRandomPlayScene()));

        while (_inputActions.UI.Click.triggered == false)
        {
            yield return null;
        }

        _killCounter.SetAmountToNextLevel(Random.Range(5, 5 * (_actualLevelNumber)));

        yield return StartCoroutine(_sceneController.FinishLoadingPlaySceneCoroutine());
        yield return StartCoroutine(InstantiateUICanvasCoroutine());

        _sceneController.SetUICanvas(_uiCanvas);
        _killCounter.SetUICanvas(_uiCanvas);
        
        yield return StartCoroutine(_playersManager.InstantiatePlayerCoroutine(this, _uiCanvas));
        yield return StartCoroutine(_cameraManager.InstantiateCameraCoroutine(_playersManager.GetLastAddedPlayer()));
        yield return StartCoroutine(_spawnerManager.InstantiateSpawnersCoroutine(this, _sceneController.ActualSceneData.GetEnemySpawnPoints(), _actualLevelNumber));
        yield return StartCoroutine(_sceneController.ActualSceneData.InitializeDestructableObjects(GetHealthBarHolder().transform));

        _timeManager.ResumeGame();
    }

    private IEnumerator InstantiateUICanvasCoroutine()
    {
        _uiCanvas = Instantiate(Resources.Load(_uiCanvasPath) as GameObject).GetComponent<UICanvas>();
        _uiCanvas.Initialize(this, _actualLevelNumber);
        yield return null;
    }

    internal void QuitGame()
    {
        Application.Quit();
    }

    internal void LevelFinished()
    {
        StartCoroutine(LoadNextPlaySceneCoroutine(true));
        _playersManager.ClearPlayersList();
        _actualLevelNumber++;
        _killCounter.ResetLevelKillCount();
    }

    internal void GameOver()
    {
        _uiCanvas.ShowGameOver(); 
        _playersManager.ClearPlayersList();
        _actualLevelNumber = 1;
    }

    internal void OnLoadMainMenu()
    {
        StartCoroutine(LoadMainMenuCoroutine());
    }
    private IEnumerator LoadMainMenuCoroutine()
    {
        yield return _sceneController.LoadSceneCoroutine(SceneNames.MainMenu);
        InstantiateMainMenuCanvas();
    }
    internal void OnEnemyKilled()
    {
        _killCounter.IncreaseKillCounter(1);
    }
}
