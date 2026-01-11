using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARAnchorManager anchorManager;
    [SerializeField] private GameObject towerPrefab;

    private static readonly List<ARRaycastHit> Hits = new();

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnValidate()
    {
        ResolveReferences();
    }

    private void ResolveReferences()
    {
        if (raycastManager == null)
        {
            raycastManager = GetComponent<ARRaycastManager>();
        }

        if (raycastManager == null)
        {
            raycastManager = GetComponentInParent<ARRaycastManager>();
        }

        if (raycastManager == null)
        {
            raycastManager = FindFirstObjectByType<ARRaycastManager>();
        }

        if (anchorManager == null)
        {
            anchorManager = GetComponent<ARAnchorManager>();
        }

        if (anchorManager == null)
        {
            anchorManager = GetComponentInParent<ARAnchorManager>();
        }

        if (anchorManager == null)
        {
            anchorManager = FindFirstObjectByType<ARAnchorManager>();
        }
    }

    private void Update()
    {
        if (towerPrefab == null || raycastManager == null)
        {
            return;
        }

        if (!TapStartedThisFrame(out Vector2 screenPosition))
        {
            return;
        }

        TrackableType planeTypes = TrackableType.PlaneWithinPolygon | TrackableType.PlaneWithinBounds | TrackableType.PlaneEstimated;
        bool hitFound = raycastManager.Raycast(screenPosition, Hits, planeTypes);
        if (!hitFound && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPosition);
            hitFound = raycastManager.Raycast(ray, Hits, planeTypes);
        }

        if (!hitFound)
        {
            return;
        }

        ARRaycastHit hit = Hits[0];
        Pose hitPose = hit.pose;
        Transform parent = TryCreateAnchor(hitPose, hit)?.transform;
        Instantiate(towerPrefab, hitPose.position, hitPose.rotation, parent);
        GameAudio.Instance?.PlayTowerPlace(hitPose.position);
    }

    private bool TapStartedThisFrame(out Vector2 screenPosition)
    {
        screenPosition = default;

        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    screenPosition = touch.position.ReadValue();
                    return true;
                }
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            screenPosition = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }

    private ARAnchor TryCreateAnchor(Pose pose, ARRaycastHit hit)
    {
        if (anchorManager == null)
        {
            return null;
        }

        ARAnchor anchor = null;
        if (hit.trackable is ARPlane plane)
        {
            anchor = anchorManager.AttachAnchor(plane, pose);
        }

        // Fallback for platforms or ARFoundation versions without a successful attach call.
        if (anchor == null)
        {
            GameObject anchorObject = new GameObject("TowerAnchor");
            anchorObject.transform.SetPositionAndRotation(pose.position, pose.rotation);
            anchor = anchorObject.AddComponent<ARAnchor>();

            Transform trackablesParent = null;
            XROrigin xrOrigin = anchorManager != null ? anchorManager.GetComponentInParent<XROrigin>() : null;
            if (xrOrigin != null)
            {
                trackablesParent = xrOrigin.TrackablesParent;
            }

            if (trackablesParent != null)
            {
                anchorObject.transform.SetParent(trackablesParent, worldPositionStays: true);
            }
        }

        if (anchor == null)
        {
            Debug.LogWarning("TowerPlacement: Failed to create anchor. Placing tower without anchoring.");
        }

        return anchor;
    }

}
