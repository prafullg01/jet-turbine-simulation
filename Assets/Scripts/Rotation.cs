using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Rotates a GameObject continuously around a configurable axis.
/// Speed is controlled externally by EngineController via RotationVector magnitude.
/// </summary>
public class Rotation : MonoBehaviour
{
    [Tooltip("Rotation axis and speed (degrees/sec). Magnitude = speed.")]
    public Vector3 RotationVector = new Vector3(0, 0, 500f);

    private void Update()
    {
        this.gameObject.transform.Rotate(RotationVector * Time.deltaTime);
    }
}
