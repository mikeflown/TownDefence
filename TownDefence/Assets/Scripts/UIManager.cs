using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject pausePanel;
    public GameObject winPopup;
    public GameObject losePopup;

    [Header("Texts")]
    public TextMeshProUGUI wheatText;
    public TextMeshProUGUI peasantsText;
    public TextMeshProUGUI warriorsText;
    public TextMeshProUGUI nextEnemiesText;
    public TextMeshProUGUI attackTimerText;

    [Header("Progress Bars")]
    public Image peasantProgressImage;
    public Image warriorProgressImage;
    public Image waveProgressImage;

    [Header("Buttons")]
    public Button hirePeasantButton;
    public Button hireWarriorButton;

    [Header("Popup Texts")]
    public TextMeshProUGUI winText;
    public TextMeshProUGUI loseText;

    private float attackCountdown;
    private float attackInterval;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnUpdateUI.AddListener(UpdateResourceAndUnitUI);

        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        pausePanel.SetActive(false);
        winPopup.SetActive(false);
        losePopup.SetActive(false);
    }

    void Update()
    {
        if (!gamePanel.activeSelf) return;

        attackCountdown = Mathf.Max(0f, attackCountdown - Time.deltaTime);

        if (waveProgressImage != null)
            waveProgressImage.fillAmount = 1f - (attackCountdown / attackInterval);

        if (attackTimerText != null)
            attackTimerText.text = $"До атаки: {Mathf.CeilToInt(attackCountdown)} сек";
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        gamePanel.SetActive(true);

        attackInterval = GameManager.Instance.config.attackInterval;
        attackCountdown = attackInterval;

        GameManager.Instance.InitGame();
    }

    private void UpdateResourceAndUnitUI()
    {
        if (wheatText) wheatText.text = $"Пшеница: {GameManager.Instance.Wheat}";
        if (peasantsText) peasantsText.text = $"Крестьяне: {GameManager.Instance.Peasants}";
        if (warriorsText) warriorsText.text = $"Воины: {GameManager.Instance.Warriors}";
        if (nextEnemiesText) nextEnemiesText.text = $"Враги в волне: {GameManager.Instance.NextEnemies}";

        if (peasantProgressImage != null)
            peasantProgressImage.fillAmount = GameManager.Instance.PeasantHireProgress;

        if (warriorProgressImage != null)
            warriorProgressImage.fillAmount = GameManager.Instance.WarriorHireProgress;

        if (hirePeasantButton != null)
            hirePeasantButton.interactable =
                GameManager.Instance.Wheat >= GameManager.Instance.config.peasantCost &&
                GameManager.Instance.PeasantHireProgress <= 0.01f;

        if (hireWarriorButton != null)
            hireWarriorButton.interactable =
                GameManager.Instance.Wheat >= GameManager.Instance.config.warriorCost &&
                GameManager.Instance.WarriorHireProgress <= 0.01f;
    }

    public void ResetAttackTimer()
    {
        attackCountdown = attackInterval;
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void ShowWinPopup()
    {
        if (winText)
            winText.text = $"Победа!\nПройдено волн: {GameManager.Instance.CurrentWave}";
        winPopup.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowLosePopup()
    {
        if (loseText)
            loseText.text = $"Поражение!\nПройдено волн: {GameManager.Instance.CurrentWave}";
        losePopup.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameManager.Instance.RestartGame();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}