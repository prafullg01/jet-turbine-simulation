using UnityEngine;

/// <summary>
/// Orbit camera controller for desktop and multi-turbine fleet mode.
/// Left-click drag to rotate, scroll to zoom, right-click drag to pan.
/// Supports smooth camera fly-in transitions between different turbine units in the fleet.
/// </summary>
public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Orbit Settings")]
    public float distance = 3.8f;
    public float minDistance = 1f;
    public float maxDistance = 25f;
    public float orbitSpeed = 5f;
    public float zoomSpeed = 2f;
    public float panSpeed = 0.5f;

    [Header("Auto Rotation")]
    public bool autoRotate = false;
    public float autoRotateSpeed = 10f;

    private float currentX = 25f;
    private float currentY = 15f;
    private Vector3 panOffset = Vector3.zero;

    // Smooth transition variables
    private Transform desiredTarget;
    private float desiredDistance;
    private Vector3 currentTargetPos;
    private bool isTransitioning = false;

    private void Start()
    {
        if (target == null)
        {
            EngineController engine = FindAnyObjectByType<EngineController>();
            if (engine != null)
                target = engine.transform;
        }

        if (target != null)
        {
            currentTargetPos = target.position;
            desiredDistance = distance;
            Vector3 dir = transform.position - target.position;
            distance = Mathf.Clamp(dir.magnitude, minDistance, maxDistance);
            currentX = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            currentY = Mathf.Asin(Mathf.Clamp(dir.y / distance, -1f, 1f)) * Mathf.Rad2Deg;
        }
    }

    /// <summary>
    /// Smoothly focuses the camera on a new turbine unit or the fleet overview.
    /// </summary>
    public void FocusOn(Transform newTarget, float newDistance)
    {
        desiredTarget = newTarget;
        desiredDistance = newDistance;
        isTransitioning = true;
    }

    private void LateUpdate()
    {
        // Smooth target transition
        if (isTransitioning && desiredTarget != null)
        {
            currentTargetPos = Vector3.Lerp(currentTargetPos, desiredTarget.position, Time.deltaTime * 4.5f);
            distance = Mathf.Lerp(distance, desiredDistance, Time.deltaTime * 4.5f);
            panOffset = Vector3.Lerp(panOffset, Vector3.zero, Time.deltaTime * 5f);

            if (Vector3.Distance(currentTargetPos, desiredTarget.position) < 0.05f &&
                Mathf.Abs(distance - desiredDistance) < 0.1f)
            {
                target = desiredTarget;
                currentTargetPos = target.position;
                distance = desiredDistance;
                isTransitioning = false;
            }
        }
        else if (target != null)
        {
            currentTargetPos = target.position;
        }

        // Left mouse drag - orbit
        if (Input.GetMouseButton(0) && !IsPointerOverUI())
        {
            currentX += Input.GetAxis("Mouse X") * orbitSpeed;
            currentY -= Input.GetAxis("Mouse Y") * orbitSpeed;
            currentY = Mathf.Clamp(currentY, -80f, 80f);
        }

        // Right mouse drag - pan
        if (Input.GetMouseButton(1))
        {
            panOffset += transform.right * -Input.GetAxis("Mouse X") * panSpeed * 0.1f;
            panOffset += transform.up * -Input.GetAxis("Mouse Y") * panSpeed * 0.1f;
        }

        // Scroll - zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
            desiredDistance = distance;
        }

        // Auto rotate
        if (autoRotate && !Input.GetMouseButton(0))
        {
            currentX += autoRotateSpeed * Time.deltaTime;
        }

        // Apply orbit
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = currentTargetPos + offset + panOffset;
        transform.LookAt(currentTargetPos + panOffset);

        // Middle mouse button - reset pan
        if (Input.GetMouseButtonDown(2))
        {
            panOffset = Vector3.zero;
        }
    }

    private bool IsPointerOverUI()
    {
        return UnityEngine.EventSystems.EventSystem.current != null &&
               UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
    }
}
