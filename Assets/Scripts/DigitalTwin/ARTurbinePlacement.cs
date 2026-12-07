using System.Collections.Generic;
using UnityEngine;
#if UNITY_XR_ARFOUNDATION
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
#endif

namespace DigitalTwin
{
    /// <summary>
    /// AR Placement & Touch Interaction Controller for Android mobile deployment.
    /// Handles AR plane surface raycasting, tap-to-place, pinch-to-scale, and two-finger rotate.
    /// Gracefully falls back when running in Unity Editor or on non-AR devices.
    /// </summary>
    public class ARTurbinePlacement : MonoBehaviour
    {
        [Header("=== Turbine Root Target ===")]
        public GameObject turbineObject;

        [Header("=== Placement Settings ===")]
        public bool isPlaced = false;
        public float initialScale = 0.35f; // Good tabletop scale for mobile AR
        public float minScale = 0.05f;
        public float maxScale = 1.5f;

#if UNITY_XR_ARFOUNDATION
        private ARRaycastManager arRaycastManager;
        private ARPlaneManager arPlaneManager;
        private static List<ARRaycastHit> hits = new List<ARRaycastHit>();
#endif

        private float currentScale;
        private Camera activeCamera;

        private void Start()
        {
            activeCamera = Camera.main;
            currentScale = initialScale;

            if (turbineObject == null)
            {
                EngineController ec = FindAnyObjectByType<EngineController>();
                if (ec != null) turbineObject = ec.gameObject;
            }

#if UNITY_XR_ARFOUNDATION
            arRaycastManager = FindAnyObjectByType<ARRaycastManager>();
            arPlaneManager = FindAnyObjectByType<ARPlaneManager>();
#endif

            // Check if running on mobile device with AR
            bool isMobileAR = Application.isMobilePlatform && SystemInfo.supportsGyroscope;
            if (!isMobileAR && turbineObject != null)
            {
                // In Editor / Desktop mode, keep turbine placed and visible
                isPlaced = true;
            }
        }

        private void Update()
        {
            HandleTouchGestures();
        }

        private void HandleTouchGestures()
        {
            if (turbineObject == null) return;

            // --- 1. Single Tap: AR Placement on Plane ---
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    // Avoid placement if clicking on UI
                    if (UnityEngine.EventSystems.EventSystem.current != null &&
                        UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        return;
                    }

#if UNITY_XR_ARFOUNDATION
                    if (arRaycastManager != null && !isPlaced)
                    {
                        if (arRaycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                        {
                            Pose hitPose = hits[0].pose;
                            PlaceTurbineAt(hitPose.position, hitPose.rotation);
                            return;
                        }
                    }
#endif
                    // Also check for 3D Raycast to tap AR Maintenance Hotspots
                    Ray ray = activeCamera.ScreenPointToRay(touch.position);
                    if (Physics.Raycast(ray, out RaycastHit hitInfo, 50f))
                    {
                        ARMaintenanceHotspot hotspot = hitInfo.collider.GetComponentInParent<ARMaintenanceHotspot>();
                        if (hotspot != null)
                        {
                            TurbineDigitalTwinUI ui = FindAnyObjectByType<TurbineDigitalTwinUI>();
                            if (ui != null)
                            {
                                ui.ShowComponentInspectionPopup(hotspot.GetInspectionDetails());
                            }
                        }
                    }
                }
            }

            // --- 2. Two-Finger Gestures: Pinch to Scale & Twist to Rotate ---
            if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                // Pinch scale
                Vector2 touch0Prev = touch0.position - touch0.deltaPosition;
                Vector2 touch1Prev = touch1.position - touch1.deltaPosition;

                float prevDistance = (touch0Prev - touch1Prev).magnitude;
                float currentDistance = (touch0.position - touch1.position).magnitude;
                float deltaDistance = currentDistance - prevDistance;

                if (Mathf.Abs(deltaDistance) > 1.5f)
                {
                    currentScale += deltaDistance * 0.001f;
                    currentScale = Mathf.Clamp(currentScale, minScale, maxScale);
                    turbineObject.transform.localScale = Vector3.one * currentScale;
                }

                // Two-finger horizontal rotation
                float avgDeltaX = (touch0.deltaPosition.x + touch1.deltaPosition.x) * 0.5f;
                if (Mathf.Abs(avgDeltaX) > 1f)
                {
                    turbineObject.transform.Rotate(Vector3.up, -avgDeltaX * 0.35f, Space.World);
                }
            }

            // Desktop Mouse click on hotspots support
            if (Input.GetMouseButtonDown(0) && Input.touchCount == 0)
            {
                if (UnityEngine.EventSystems.EventSystem.current != null &&
                    UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    return;
                }

                Ray ray = activeCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hitInfo, 50f))
                {
                    ARMaintenanceHotspot hotspot = hitInfo.collider.GetComponentInParent<ARMaintenanceHotspot>();
                    if (hotspot != null)
                    {
                        TurbineDigitalTwinUI ui = FindAnyObjectByType<TurbineDigitalTwinUI>();
                        if (ui != null)
                        {
                            ui.ShowComponentInspectionPopup(hotspot.GetInspectionDetails());
                        }
                    }
                }
            }
        }

        public void PlaceTurbineAt(Vector3 worldPos, Quaternion worldRot)
        {
            if (turbineObject == null) return;

            turbineObject.transform.position = worldPos;
            // Face towards user camera
            Vector3 lookDir = (activeCamera.transform.position - worldPos);
            lookDir.y = 0;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                turbineObject.transform.rotation = Quaternion.LookRotation(lookDir);
            }
            turbineObject.transform.localScale = Vector3.one * currentScale;
            turbineObject.SetActive(true);
            isPlaced = true;
            Debug.Log("[ARTurbinePlacement] Turbine anchored in AR space at: " + worldPos);
        }

        public void ResetPlacement()
        {
            isPlaced = false;
        }
    }
}
