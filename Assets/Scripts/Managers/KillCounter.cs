using UnityEngine;

public class KillCounter : MonoBehaviour
{
    private GameManager _gameManager;
    private UICanvas _uiCanvas;
    private int _actualLevelKillCount;
    private int _totalKillCount;
    private int _amountToNextLevel;
    public void SetAmountToNextLevel(int _amountToNextLevel) => this._amountToNextLevel = _amountToNextLevel;
    internal void SetUICanvas(UICanvas uiCanvas) => _uiCanvas = uiCanvas;

    public void Initialize(GameManager gameManager)
    {
        _gameManager = gameManager;
        ResetLevelKillCount();
        ResetTotalKillCount();
    }

    public void ResetLevelKillCount()
    {
        _actualLevelKillCount = 0;
    }

    internal void ResetTotalKillCount(){
        _totalKillCount = 0;
    }

    public void IncreaseKillCounter(int amount)
    {
        if (amount >= 0)
        {
            _actualLevelKillCount += amount;
            _totalKillCount += amount;
            _uiCanvas.UpdateKillCounterText(_totalKillCount.ToString());
            CheckCounter();
        }
        else
        {
            Debug.LogWarning("Send only positive numbers to Increase Kill Counter");
        }
    }

    private void CheckCounter()
    {
        if (_actualLevelKillCount >= _amountToNextLevel)
        {
            _gameManager.LevelFinished();
        }
    }
}
