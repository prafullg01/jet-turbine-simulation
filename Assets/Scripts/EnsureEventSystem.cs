using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Ensures an EventSystem exists in the scene for UI interaction.
/// Automatically creates one if missing.
/// </summary>
public class EnsureEventSystem : MonoBehaviour
{
    private void Awake()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
            Debug.Log("EnsureEventSystem: Created EventSystem for UI interaction.");
        }
    }
}
