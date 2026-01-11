using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    [SerializeField] private float launchForce = 10f;
    [SerializeField] private float lifetimeSeconds = 10f;
    [SerializeField] private bool useGravity = false;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning("TowerProjectile requires a Rigidbody to function.");
        }
    }

    private void OnEnable()
    {
        if (lifetimeSeconds > 0f)
        {
            Destroy(gameObject, lifetimeSeconds);
        }
    }

    public void Launch(Vector3 direction)
    {
        if (rb == null)
        {
            return;
        }

        direction = direction.sqrMagnitude > 0f ? direction.normalized : transform.forward;
        rb.useGravity = useGravity;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.AddForce(direction * launchForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckHit(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        CheckHit(other);
    }

    private void CheckHit(Collider collider)
    {
        var enemy = collider.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.HandleHitByProjectile(null);
            Destroy(gameObject);
        }
    }
}
