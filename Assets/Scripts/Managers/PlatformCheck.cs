using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformCheck : MonoBehaviour
{
    private void Awake()
    {
#if UNITY_STANDALONE
        gameObject.SetActive(false);
#endif
    }
}
