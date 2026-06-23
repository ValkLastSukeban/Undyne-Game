using UnityEngine;
using UnityEngine.UI;

public abstract class HealthBar : MonoBehaviour
{
    [SerializeField] private Image filling = null;    

    internal void UpdateHealthBarFilling(float actualValue, float maxValue)
    {
        filling.fillAmount = actualValue / maxValue;
    }

    internal void Show()
    {
        gameObject.SetActive(true);
    }

    internal void Hide()
    {
        gameObject.SetActive(false);
    }
}
