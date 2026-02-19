using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Resources")]
    public int initialWheat = 50;
    public int harvestPerPeasant = 2;
    public int consumptionPerWarrior = 1;

    [Header("Units Costs")]
    public int peasantCost = 10;
    public int warriorCost = 20;

    [Header("Timers (seconds)")]
    public float harvestInterval = 5f;
    public float consumptionInterval = 10f;
    public float peasantHireTime = 8f;
    public float warriorHireTime = 12f;
    public float attackInterval = 30f;
    public float randomEventInterval = 60f;

    [Header("Enemies")]
    public int baseEnemies = 2;
    public float enemyGrowth = 1.2f;

    [Header("Ratios")]
    public int warriorKillRatio = 1;
    public int peasantKillRatio = 3;
}