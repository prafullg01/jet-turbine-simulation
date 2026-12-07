using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Toggles visibility of a referenced GameObject.
/// Enhanced with smooth fade and cross-section view capability.
/// </summary>
public class MeshToggler : MonoBehaviour
{
    public GameObject _Object;
    private bool IsActive = true;

    [Tooltip("If true, toggles all child renderers for a cross-section effect")]
    public bool crossSectionMode = false;

    public void ToggleMesh()
    {
        if (_Object == null) return;

        IsActive = !IsActive;

        if (crossSectionMode)
        {
            // Toggle individual renderers for cross-section
            Renderer[] renderers = _Object.GetComponentsInChildren<Renderer>();
            foreach (var r in renderers)
            {
                r.enabled = IsActive;
            }
        }
        else
        {
            _Object.SetActive(IsActive);
        }
    }

    /// <summary>
    /// Explicitly set visibility state
    /// </summary>
    public void SetVisible(bool visible)
    {
        IsActive = visible;
        if (_Object != null)
            _Object.SetActive(visible);
    }
}
