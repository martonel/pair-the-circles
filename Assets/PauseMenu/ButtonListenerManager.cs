using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ButtonListenerManager : MonoBehaviour
{
    public Button myButton;

    public List<UnityEngine.Events.UnityAction> listeners = new List<UnityEngine.Events.UnityAction>();

    void Start()
    {
        // Példa listener hozzáadása
        AddListener(() => Debug.Log("First Listener"));
        AddListener(() => Debug.Log("Second Listener"));
    }

    public void AddListener(UnityEngine.Events.UnityAction action)
    {
        listeners.Add(action);
        myButton.onClick.AddListener(action);
    }

    public void RemoveLastListener()
    {
        if (listeners.Count > 0)
        {
            // Utolsó listener eltávolítása
            UnityEngine.Events.UnityAction lastListener = listeners[listeners.Count - 1];
            myButton.onClick.RemoveListener(lastListener);
            listeners.RemoveAt(listeners.Count - 1);
        }
        else
        {
            Debug.Log("No listeners to remove!");
        }
    }
}