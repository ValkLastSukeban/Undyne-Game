using System.Collections;
using Cinemachine;
using UnityEngine;

internal class CameraManager : MonoBehaviour
{
    [SerializeField] private string playCameraResourcePath = string.Empty;

    internal IEnumerator InstantiateCameraCoroutine(Transform playerToFollow)
    {
        GameObject instantiatedCamera = Instantiate(Resources.Load(playCameraResourcePath) as GameObject);
        instantiatedCamera.GetComponentInChildren<CinemachineVirtualCamera>().m_Follow = playerToFollow;
        yield return null;
    }
}