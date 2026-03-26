using UnityEngine;
using UnityEngine.UI;

public class WaterHealthManager : MonoBehaviour
{
    public SharkController sharkController;
    public int maxHealth = 10;
    private int currentHealth;
    public Image[] waterDrops;

    public Sprite fullDrop;
    public Sprite emptyDrop;

    private AudioManager audioManager;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateWaterBar();

        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void LoseHealth(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;
        UpdateWaterBar();
    }

    public void GainHealth(int amount)
{
    // Nếu máu đã đầy, không làm gì cả
    if (currentHealth >= maxHealth)
        return;

    currentHealth += amount;
    if (currentHealth > maxHealth) currentHealth = maxHealth;
    UpdateWaterBar();

    // Phát âm thanh khi máu được tăng lên
    if (audioManager != null)
    {
        audioManager.PlayWaterSound();
    }
}


    void UpdateWaterBar()
    {
        for (int i = 0; i < waterDrops.Length; i++)
        {
            if (i < currentHealth)
                waterDrops[i].sprite = fullDrop;
            else
                waterDrops[i].sprite = emptyDrop;
        }

        if (currentHealth <= 0)
        {
            sharkController.Die();
        }
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
