using UnityEngine;
using UnityEngine.Events;

public class AnimationEvent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public UnityEvent unityEvent;
    public UnityEvent unityEventTwo;

    public void InvokeEvent()
    {
        unityEvent.Invoke();
    }

    public void InvokeSecondEvent()
    {
        unityEventTwo.Invoke();
    }
}
