using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "EventChannel/Player Controller Channel")]
public class PlayerControllerChannelSO : ScriptableObject
{
    public UnityAction<Vector2> OnSendMovementInput;

    internal void SendMovementInput(Vector2 input)
    {
        if(OnSendMovementInput != null)
        {
            OnSendMovementInput.Invoke(input);
        }
        else
        {
            Debug.Log("No event listeners on Send Movement");
        }
    }
}
