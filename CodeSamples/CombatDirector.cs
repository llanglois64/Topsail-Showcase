
using System;
using UnityEngine;

/// <summary>
/// Simplified adaptation of Topsail's combat director.
/// Generates enemy encounters using weighted selection,
/// exponential group costs and geometric spawn distribution.
/// </summary>
public class CombatDirector : MonoBehaviour
{
    [Serializable]
    private class EnemyType
    {
        public GameObject prefab;

        [Min(1)] public int cost = 1;
        [Min(0f)] public float weight = 1f;
    }

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private OceanSimulation ocean;
    [SerializeField] private EnemyType[] enemyTypes;

    [Header("Encounter Budget")]
    [SerializeField, Min(1f)]
    private float groupCostMultiplier = 1.3f;

    [Header("Spawn Distribution")]
    [SerializeField, Min(1f)]
    private float spawnRadius = 400f;

    [SerializeField, Min(0f)]
    private float minimumSpacing = 45f;

    [SerializeField, Min(1)]
    private int maximumEnemies = 20;

    [SerializeField] private float spawnHeight = 2f;

    public void SpawnEncounter(int budget)
    {
        if (player == null || ocean == null ||
            enemyTypes == null || budget <= 0)
            return;

        float radius = Mathf.Max(1f, spawnRadius);

        // Convert minimum chord distance into angular spacing.
        float ratio = Mathf.Clamp01(
            minimumSpacing / (2f * radius)
        );

        float angularSpacing =
            2f * Mathf.Asin(ratio) * Mathf.Rad2Deg;

        int spatialLimit = angularSpacing > 0.001f
            ? Mathf.FloorToInt(360f / angularSpacing)
            : maximumEnemies;

        int spawnLimit = Mathf.Max(
            1, Mathf.Min(maximumEnemies, spatialLimit)
        );

        if (minimumSpacing > 2f * radius)
            spawnLimit = 1;

        float baseAngle = UnityEngine.Random.Range(0f, 360f);
        float angleStep = 360f / spawnLimit;

        int totalBaseCost = 0;

        for (int count = 0; count < spawnLimit; count++)
        {
            EnemyType enemy = SelectEnemy(
                budget, totalBaseCost, count
            );

            if (enemy == null)
                break;

            SpawnEnemy(
                enemy.prefab,
                baseAngle + count * angleStep,
                radius
            );

            totalBaseCost += Mathf.Max(1, enemy.cost);
        }
    }

    private EnemyType SelectEnemy(
        int budget, int baseCost, int count)
    {
        float totalWeight = 0f;
        EnemyType fallback = null;

        foreach (EnemyType enemy in enemyTypes)
        {
            if (!IsAffordable(enemy, budget, baseCost, count))
                continue;

            totalWeight += enemy.weight;
            fallback = enemy;
        }

        if (totalWeight <= 0f)
            return null;

        // Weighted random selection among affordable enemies.
        float roll = UnityEngine.Random.Range(0f, totalWeight);

        foreach (EnemyType enemy in enemyTypes)
        {
            if (!IsAffordable(enemy, budget, baseCost, count))
                continue;

            roll -= enemy.weight;

            if (roll < 0f)
                return enemy;
        }

        return fallback;
    }

    private bool IsAffordable(
        EnemyType enemy, int budget, int baseCost, int count)
    {
        if (enemy == null || enemy.prefab == null ||
            enemy.weight <= 0f)
            return false;

        int proposedCost = baseCost + Mathf.Max(1, enemy.cost);

        return CalculateGroupCost(
            proposedCost, count + 1
        ) <= budget;
    }

    private float CalculateGroupCost(int baseCost, int count)
    {
        // Larger groups become exponentially more expensive,
        // accounting for the difficulty of simultaneous enemies.
        float multiplier = Mathf.Pow(
            Mathf.Max(1f, groupCostMultiplier),
            count - 1
        );

        return Mathf.Ceil(baseCost * multiplier);
    }

    private void SpawnEnemy(
        GameObject prefab, float angle, float radius)
    {
        float radians = angle * Mathf.Deg2Rad;

        Vector3 direction = new Vector3(
            Mathf.Cos(radians), 0f, Mathf.Sin(radians)
        );

        Vector3 position = player.position + direction * radius;

        position.y = ocean.GetWaterLevel(
            position.x, position.z
        ) + spawnHeight;

        Quaternion rotation = Quaternion.LookRotation(-direction);

        Instantiate(prefab, position, rotation);
    }
}
