using UnityEngine;

public class LimitBreakerUI : MonoBehaviour
{
    [SerializeField] private float maxGauge = 100;
    [SerializeField] private float timeBeforeDecay = 5f;
    [SerializeField] private float decayRate = 0.2f;
    private UICanvas uiCanvas = null;
    private float lastTimeIncreased = 0;
    private float actualGauge = 0;

    internal bool IsFullGauge => actualGauge == maxGauge;

    private void Start()
    {
        // UICanvas.Instance.SetupLimitBreaker(maxGauge);
    }

    private void Update()
    {
        DecayGauge();
    }

    private void DecayGauge()
    {
        if (lastTimeIncreased + timeBeforeDecay <= Time.time && actualGauge > 0)
        {
            actualGauge -= decayRate;
            UpdateSlider();
        }
    }

    private void UpdateSlider()
    {
        uiCanvas.UpdateLimitBreaker(actualGauge);
    }

    internal void IncreaseGauge(float _amount)
    {
        actualGauge += _amount;
        if (actualGauge > maxGauge)
        {
            actualGauge = maxGauge;
        }
        lastTimeIncreased = Time.time;
        UpdateSlider();
    }

    internal void EmptyGauge()
    {
        actualGauge = 0;
        UpdateSlider();
    }
}
