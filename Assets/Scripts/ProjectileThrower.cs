using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

public class ProjectileThrower : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform origin;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Launch")]
    [SerializeField, Min(0f)] private float spawnOffset = 0.3f;
    [SerializeField] private float verticalOffset = 0f;
    [SerializeField] private float pitchOffsetDegrees = 0f;
    [SerializeField] private float launchForce = 500f;
    [SerializeField] private bool useGravity = true;

    [Header("Input (Input System)")]
    [SerializeField] private InputActionProperty fireAction;

    private void Awake()
    {
        if (origin == null && Camera.main != null)
        {
            origin = Camera.main.transform;
        }
    }

    private void OnEnable()
    {
        EnableInputAction(true);
    }

    private void OnDisable()
    {
        EnableInputAction(false);
    }

    public void SetOrigin(Transform originTransform)
    {
        origin = originTransform;
    }

    private void EnableInputAction(bool enable)
    {
        if (!HasInputAction())
        {
            return;
        }

        InputAction action = fireAction.action;
        if (enable)
        {
            action.performed += OnFirePerformed;
            action.Enable();
        }
        else
        {
            action.performed -= OnFirePerformed;
            action.Disable();
        }
    }

    private void OnFirePerformed(InputAction.CallbackContext context)
    {
        ThrowProjectile();
    }

    private void Update()
    {
        if (HasInputAction() && !Application.isEditor)
        {
            return;
        }

        if (TapStartedThisFrame())
        {
            ThrowProjectile();
        }
    }

    private bool TapStartedThisFrame()
    {
        if (Touchscreen.current != null)
        {
            foreach (TouchControl touch in Touchscreen.current.touches)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    return true;
                }
            }
        }

        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }

    private void ThrowProjectile()
    {
        if (origin == null || projectilePrefab == null)
        {
            return;
        }

        Vector3 forward = origin.forward;
        if (Mathf.Abs(pitchOffsetDegrees) > 0.001f)
        {
            forward = Quaternion.AngleAxis(pitchOffsetDegrees, origin.right) * forward;
        }
        Vector3 spawnPosition = origin.position + forward * spawnOffset + origin.up * verticalOffset;
        Quaternion spawnRotation = Quaternion.LookRotation(forward, Vector3.up);
        GameObject projectileInstance = Instantiate(projectilePrefab, spawnPosition, spawnRotation);
        GameAudio.Instance?.PlayPlayerShoot(spawnPosition);

        if (projectileInstance.TryGetComponent(out Rigidbody rb))
        {
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.useGravity = useGravity;
            rb.AddForce(forward * launchForce, ForceMode.Impulse);
        }
    }

    private bool HasInputAction()
    {
        return fireAction != null && fireAction.action != null;
    }
}
