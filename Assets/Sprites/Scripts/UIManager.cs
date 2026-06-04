using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD: Health Elements")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("HUD: Weapon Elements")]
    [SerializeField] private Image currentWeaponIcon;
    [SerializeField] private Image reloadProgressBar;
    [SerializeField] private GameObject reloadContainer;

    [Header("HUD: Wave Elements")]
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI timerText;

    // For tracking the Game Over UI screen
    [Header("Screens")]
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (reloadContainer != null) reloadContainer.SetActive(false);

        // Ensure the Game Over screen is safely hidden at start
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    // === HEALTH BAR CONTROLS ===
    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        if (healthBarFill != null && maxHealth > 0)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
        }
    }

    // === WEAPON & ICON CONTROLS ===
    public void UpdateWeaponIcon(Sprite weaponSprite)
    {
        if (currentWeaponIcon == null) return;

        if (weaponSprite != null)
        {
            currentWeaponIcon.enabled = true;
            currentWeaponIcon.sprite = weaponSprite;
        }
        else
        {
            currentWeaponIcon.enabled = false;
        }
    }

    // === RELOAD TIMER CONTROLS ===
    public void SetReloadActive(bool isActive)
    {
        if (reloadContainer != null)
        {
            reloadContainer.SetActive(isActive);
        }
    }

    public void UpdateReloadProgress(float progressAmount)
    {
        if (reloadProgressBar != null)
        {
            reloadProgressBar.fillAmount = Mathf.Clamp01(progressAmount);
        }
    }

    // === WAVE DISPLAY CONTROLS ===
    public void UpdateWaveDisplay(int currentWaveIndex)
    {
        if (waveText != null)
        {
            waveText.text = $"WAVE: {currentWaveIndex + 1}";
        }
    }

    public void UpdateNextWaveTimer(float timeRemaining)
    {
        if (timerText == null) return;

        if (timeRemaining > 0.05f)
        {
            timerText.enabled = true;
            timerText.text = $"NEXT WAVE IN: {timeRemaining:F1}s";
        }
        else
        {
            timerText.enabled = false;
        }
    }

    // Controls the Player Death screen feedback
    public void TriggerGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
    public void UpdateInteractText(string text)
    {
        // Replace 'healthText' with your interaction Text component if you have one!
        if (healthText != null)
        {
            healthText.text = text;
        }
    }
}
