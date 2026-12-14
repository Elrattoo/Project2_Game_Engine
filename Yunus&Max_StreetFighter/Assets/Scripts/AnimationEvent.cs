using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationEvent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //public UnityEvent unityEvent;
    //public UnityEvent unityEventTwo;
    public List<UnityEvent> events;

    public void InvokeEvent(int eventIndex)
    {
       events[eventIndex].Invoke();
    }

    //public void InvokeSecondEvent()
    //{
    //    unityEventTwo.Invoke();
    //}

}
