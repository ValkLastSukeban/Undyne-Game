using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class HealthBarHolder : MonoBehaviour
{
    private Canvas _canvas = null;

    private void Awake()
    {
        _canvas = GetComponent<Canvas>();
    }

    private void Initialize()
    {
        SetCanvasCamera();
    }

    private void SetCanvasCamera()
    {
        _canvas.worldCamera = Camera.main;
    }
}