using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject startButton = null;
    [SerializeField] private GameObject optionsButton = null;
    [SerializeField] private GameObject quitButton = null;
    [SerializeField] private GameObject optionsSubmenu = null;
    private GameManager _gameManager;

    internal void Initialize(GameManager gameManager)
    {
        _gameManager = gameManager;
    }
    
    public void OnClickStartGame()
    {
        _gameManager.StartNewGame();
    }

    public void OnClickQuit()
    {
        _gameManager.QuitGame();
    }

    public void OnClickOptions()
    {
        DeactivateMainMenuButtons();
        optionsSubmenu.SetActive(true);
    }

    public void OnSubmenuClosure()
    {
        optionsSubmenu.SetActive(false);
        ActivateMainMenuButtons();
    }

    private void ActivateMainMenuButtons()
    {
        startButton.SetActive(true);
        optionsButton.SetActive(true);
        quitButton.SetActive(true);
    }

    private void DeactivateMainMenuButtons()
    {
        startButton.SetActive(false);
        optionsButton.SetActive(false);
        quitButton.SetActive(false);
    }
}
