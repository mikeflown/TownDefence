using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameConfig config;

    public int Wheat { get; private set; }
    public int Peasants { get; private set; }
    public int Warriors { get; private set; }
    public int CurrentWave { get; private set; } = 0;
    public int NextEnemies { get; private set; }
    public float PeasantHireProgress { get; private set; } = 0f;
    public float WarriorHireProgress { get; private set; } = 0f;
    public UnityEvent OnUpdateUI;
    public AudioSource audioSource;
    public AudioClip harvestSound;
    public AudioClip consumeSound;
    public AudioClip attackSound;
    public AudioClip hireSound;
    public AudioClip eventSound;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void InitGame()
    {
        Wheat = config.initialWheat;
        Peasants = 5;
        Warriors = 0;
        NextEnemies = config.baseEnemies;
        CurrentWave = 0;
        PeasantHireProgress = 0f;
        WarriorHireProgress = 0f;

        StartCoroutine(HarvestTimer());
        StartCoroutine(ConsumptionTimer());
        StartCoroutine(AttackTimer());
        StartCoroutine(RandomEventTimer());

        OnUpdateUI?.Invoke();
    }

    IEnumerator HarvestTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(config.harvestInterval);
            if (Peasants > 0)
            {
                Wheat += Peasants * config.harvestPerPeasant;
                if (harvestSound) audioSource.PlayOneShot(harvestSound);
                OnUpdateUI?.Invoke();
            }
        }
    }

    IEnumerator ConsumptionTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(config.consumptionInterval);
            if (Warriors > 0)
            {
                int required = Warriors * config.consumptionPerWarrior;
                Wheat -= required;
                if (consumeSound) audioSource.PlayOneShot(consumeSound);
                if (Wheat < 0)
                {
                    CalculateStarvationDeaths(-Wheat);
                    Wheat = 0;
                }
                OnUpdateUI?.Invoke();
            }
        }
    }

    IEnumerator HirePeasantTimer()
    {
        float elapsed = 0f;
        while (elapsed < config.peasantHireTime)
        {
            elapsed += Time.deltaTime;
            PeasantHireProgress = elapsed / config.peasantHireTime;
            OnUpdateUI?.Invoke();
            yield return null;
        }
        PeasantHireProgress = 0f;
        Peasants++;
        if (hireSound) audioSource.PlayOneShot(hireSound);
        OnUpdateUI?.Invoke();
    }

    IEnumerator HireWarriorTimer()
    {
        float elapsed = 0f;
        while (elapsed < config.warriorHireTime)
        {
            elapsed += Time.deltaTime;
            WarriorHireProgress = elapsed / config.warriorHireTime;
            OnUpdateUI?.Invoke();
            yield return null;
        }
        WarriorHireProgress = 0f;
        Warriors++;
        if (hireSound) audioSource.PlayOneShot(hireSound);
        OnUpdateUI?.Invoke();
    }

    IEnumerator AttackTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(config.attackInterval);
            if (attackSound) audioSource.PlayOneShot(attackSound);
            HandleAttack(NextEnemies);
            CurrentWave++;
            NextEnemies = Mathf.RoundToInt(NextEnemies * config.enemyGrowth);
            UIManager.Instance.ResetAttackTimer();

            OnUpdateUI?.Invoke();

            if (Peasants <= 0)
            {
                UIManager.Instance.ShowLosePopup();
                yield break;
            }
            if (CurrentWave >= 10)
            {
                UIManager.Instance.ShowWinPopup();
                yield break;
            }
        }
    }

    IEnumerator RandomEventTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(config.randomEventInterval);
            if (Random.value < 0.1f)
            {
                Peasants = Mathf.Max(0, Peasants - 5);
                if (eventSound) audioSource.PlayOneShot(eventSound);
                OnUpdateUI?.Invoke();
            }
        }
    }

    public void HirePeasant()
    {
        if (PeasantHireProgress > 0f || Wheat < config.peasantCost) return;
        Wheat -= config.peasantCost;
        StartCoroutine(HirePeasantTimer());
        OnUpdateUI?.Invoke();
    }

    public void HireWarrior()
    {
        if (WarriorHireProgress > 0f || Wheat < config.warriorCost) return;
        Wheat -= config.warriorCost;
        StartCoroutine(HireWarriorTimer());
        OnUpdateUI?.Invoke();
    }

    private void HandleAttack(int enemies)
    {
        int remainingEnemies = enemies;

        if (Warriors > 0)
        {
            int warriorsKilled = Mathf.Min(Warriors, remainingEnemies);
            Warriors -= warriorsKilled;
            remainingEnemies -= warriorsKilled;
        }

        if (remainingEnemies > 0)
        {
            int peasantsKilled = Mathf.Min(Peasants, remainingEnemies * config.peasantKillRatio);
            Peasants -= peasantsKilled;
        }
    }

    private void CalculateStarvationDeaths(int deficit)
    {
        int remainingDeficit = deficit;

        if (Warriors > 0)
        {
            int warriorsKilled = Mathf.Min(Warriors, remainingDeficit);
            Warriors -= warriorsKilled;
            remainingDeficit -= warriorsKilled;
        }

        if (remainingDeficit > 0)
        {
            int peasantsKilled = Mathf.Min(Peasants, remainingDeficit * config.peasantKillRatio);
            Peasants -= peasantsKilled;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}