using System;
using UnityEngine;
using UnityEngine.UI;

public class UICanvas : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text _killCounterNumberText = null;
    [SerializeField] private TMPro.TMP_Text _actualLevelNumberText = null;
    [SerializeField] private PlayerHealthbar _playerHealthbar = null;
    [SerializeField] private Image _nextLevelMessage = null;
    [SerializeField] private Image _gameOverMessage = null;
    [SerializeField] private GameObject _mobileInterface = null;
    private GameManager _gameManager;


    internal PlayerHealthbar PlayerHealthbar => _playerHealthbar;

    void Awake()
    {
#if UNITY_ANDROID
        _mobileInterface.SetActive(true);
#endif
    }

    internal void Initialize(GameManager gameManager, int actualLevelNumber)
    {
        _gameManager = gameManager;
        _actualLevelNumberText.text = actualLevelNumber.ToString();
    }

    internal void UpdateKillCounterText(string _text)
    {
        _killCounterNumberText.text = _text;
    }
    internal void UpdateHealthBarFilling(float actualValue, float maxValue)
    {
        _playerHealthbar.UpdateHealthBarFilling(actualValue, maxValue);
    }
    internal void UpdateLimitBreaker(float actualGauge)
    {
        throw new NotImplementedException();
    }
    internal void ShowNextLevelMessage()
    {
        _nextLevelMessage.gameObject.SetActive(true);
    }
    internal void HideNextLevelMessage()
    {
        _nextLevelMessage.gameObject.SetActive(false);
    }
    internal void ShowGameOver()
    {
        _gameOverMessage.gameObject.SetActive(true);
    }
    private void HideGameOverScreen()
    {
        _gameOverMessage.gameObject.SetActive(false);
    }
    public void OnMainMenuButtonClick()
    {
        _gameOverMessage.gameObject.SetActive(false);
        _gameManager.OnLoadMainMenu();
    }
    public void OnStartOverButtonClick()
    {
        _gameOverMessage.gameObject.SetActive(false);
    }
    
}
