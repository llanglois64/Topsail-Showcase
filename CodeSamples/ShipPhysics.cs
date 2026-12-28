
using UnityEngine;

/// <summary>
/// Simplified adaptation of Topsail's ship physics system.
/// Implements multi-point buoyancy, directional water resistance,
/// propulsion and speed-dependent steering.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ShipPhysics : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OceanSimulation ocean;
    [SerializeField] private Transform[] buoyancyPoints;

    [Header("Buoyancy")]
    [SerializeField] private float buoyancyStrength = 20f;
    [SerializeField] private float buoyancyDamping = 10f;

    [Header("Propulsion")]
    [SerializeField] private float propulsionStrength = 5f;

    [Header("Water Resistance")]
    [SerializeField] private float forwardResistance = 0.3f;
    [SerializeField] private float lateralResistance = 2.5f;
    [SerializeField] private float angularResistance = 2f;

    [Header("Steering")]
    [SerializeField] private float steeringStrength = 0.8f;
    [SerializeField] private float stationarySteering = 0.15f;
    [SerializeField] private float fullSteeringSpeed = 8f;

    private Rigidbody rb;

    public float Throttle { get; private set; }
    public float Steering { get; private set; }

    public Vector3 Forward =>
        Vector3.ProjectOnPlane(
            transform.forward, Vector3.up
        ).normalized;

    public Vector3 Right =>
        Vector3.Cross(Vector3.up, Forward);

    public float ForwardSpeed =>
        Vector3.Dot(rb.linearVelocity, Forward);

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetInput(float throttle, float steering)
    {
        Throttle = Mathf.Clamp01(throttle);
        Steering = Mathf.Clamp(steering, -1f, 1f);
    }

    private void FixedUpdate()
    {
        if (rb.isKinematic)
            return;

        ApplyBuoyancy();
        ApplyPropulsion();
        ApplyWaterResistance();
        ApplySteering();
    }

    private void ApplyBuoyancy()
    {
        if (ocean == null || buoyancyPoints == null)
            return;

        int validPoints = 0;

        foreach (Transform point in buoyancyPoints)
        {
            if (point != null)
                validPoints++;
        }

        if (validPoints == 0)
            return;

        float massPerPoint = rb.mass / validPoints;

        foreach (Transform point in buoyancyPoints)
        {
            if (point == null)
                continue;

            Vector3 position = point.position;

            float depth = ocean.GetWaterLevel(
                position.x, position.z
            ) - position.y;

            if (depth <= 0f)
                continue;

            float verticalVelocity =
                rb.GetPointVelocity(position).y;

            float lift = depth * buoyancyStrength;

            float damping = Mathf.Max(0f, verticalVelocity)
                * buoyancyDamping;

            float force = Mathf.Max(0f, lift - damping)
                * massPerPoint;

            // Applying forces at individual hull points
            // naturally produces pitch and roll.
            rb.AddForceAtPosition(
                Vector3.up * force,
                position,
                ForceMode.Force
            );
        }
    }

    private void ApplyPropulsion()
    {
        rb.AddForce(
            Forward * Throttle * propulsionStrength,
            ForceMode.Acceleration
        );
    }

    private void ApplyWaterResistance()
    {
        Vector3 velocity = rb.linearVelocity;

        float forwardSpeed = Vector3.Dot(velocity, Forward);
        float lateralSpeed = Vector3.Dot(velocity, Right);

        // Greater lateral resistance reduces sideways drift.
        Vector3 drag =
            -Forward * forwardSpeed * forwardResistance
            -Right * lateralSpeed * lateralResistance;

        rb.AddForce(drag, ForceMode.Acceleration);

        rb.AddTorque(
            -Vector3.up * rb.angularVelocity.y
            * angularResistance,
            ForceMode.Acceleration
        );
    }

    private void ApplySteering()
    {
        float speedFactor = Mathf.Clamp01(
            ForwardSpeed / Mathf.Max(0.01f, fullSteeringSpeed)
        );

        float effectiveness = Mathf.Lerp(
            stationarySteering, 1f, speedFactor
        );

        rb.AddTorque(
            Vector3.up * Steering
            * steeringStrength * effectiveness,
            ForceMode.Acceleration
        );
    }
}
