using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private bool isPaused = false;

    internal IEnumerator PauseGameByTime(float _timePaused)
    {
        if (!isPaused)
        {
            isPaused = true;

            Time.timeScale = 0f;

            yield return new WaitForSecondsRealtime(_timePaused);

            ResumeGame();
        }
        else
        {
            ErrorMessage();
        }
    }

    internal void PauseGame()
    {
        if (!isPaused)
        {
            isPaused = true;

            Time.timeScale = 0f;
        }
        else
        {
            ErrorMessage();
        }
    }

    private void ErrorMessage(){
        Debug.LogWarning("Game already paused");
    }

    public void ResumeGame()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
        }
    }

}
