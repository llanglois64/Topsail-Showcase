
using System;
using UnityEngine;

/// <summary>
/// Simplified adaptation of Topsail's ocean simulation.
/// Supports directional waves, continuous phase updates,
/// water-height sampling and analytical surface normals.
/// </summary>
public class OceanSimulation : MonoBehaviour
{
    [Serializable]
    public class Wave
    {
        public float amplitude = 3f;

        [Min(0.01f)]
        public float wavelength = 100f;

        public float speed = 5f;
        public float direction;

        [NonSerialized] public float phase;
        [NonSerialized] public Vector2 waveVector;
    }

    [SerializeField] private Transform target;
    [SerializeField] private float waterLevel;
    [SerializeField] private Wave[] waves = new Wave[0];

    private const float TwoPi = 2f * Mathf.PI;

    private void Awake()
    {
        foreach (Wave wave in waves)
        {
            wave.waveVector = CalculateWaveVector(wave);
            wave.phase = UnityEngine.Random.Range(0f, TwoPi);
        }
    }

    private void Update()
    {
        Vector3 anchor = target != null
            ? target.position
            : transform.position;

        Vector2 anchorXZ = new Vector2(anchor.x, anchor.z);

        foreach (Wave wave in waves)
        {
            Vector2 newVector = CalculateWaveVector(wave);

            // Preserve phase near the target when wave
            // direction or wavelength changes.
            wave.phase += Vector2.Dot(
                anchorXZ, newVector - wave.waveVector
            );

            wave.phase += newVector.magnitude
                * wave.speed * Time.deltaTime;

            wave.phase = Mathf.Repeat(wave.phase, TwoPi);
            wave.waveVector = newVector;
        }
    }

    private Vector2 CalculateWaveVector(Wave wave)
    {
        float angle = wave.direction * Mathf.Deg2Rad;
        float frequency = TwoPi / Mathf.Max(0.01f, wave.wavelength);

        return new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ) * frequency;
    }

    public float GetWaterLevel(float x, float z)
    {
        Vector2 position = new Vector2(x, z);
        float height = waterLevel;

        // Superposition of independent directional waves.
        foreach (Wave wave in waves)
        {
            float phase = Vector2.Dot(
                position, wave.waveVector
            ) - wave.phase;

            height += wave.amplitude * Mathf.Sin(phase);
        }

        return height;
    }

    public Vector3 GetSurfaceNormal(float x, float z)
    {
        Vector2 position = new Vector2(x, z);
        Vector2 gradient = Vector2.zero;

        // Analytical derivatives of the height function.
        foreach (Wave wave in waves)
        {
            float phase = Vector2.Dot(
                position, wave.waveVector
            ) - wave.phase;

            gradient += wave.waveVector
                * wave.amplitude * Mathf.Cos(phase);
        }

        return new Vector3(
            -gradient.x, 1f, -gradient.y
        ).normalized;
    }

    public bool IsUnderwater(Vector3 position)
    {
        return position.y < GetWaterLevel(
            position.x, position.z
        );
    }
}
