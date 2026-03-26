using UnityEngine;

public class HealthTimer : MonoBehaviour
{
    public WaterChecker waterChecker;
    public WaterHealthManager healthManager;

    private float timer = 0f;
    public float timeToLoseHealth = 4f;
    public float timeToGainHealth = 1f;

    void Update()
    {
        timer += Time.deltaTime;

        if (!waterChecker.IsInWater())
        {
            if (timer >= timeToLoseHealth)
            {
                healthManager.LoseHealth(1);
                timer = 0f;
            }
        }
        else
        {
            if (timer >= timeToGainHealth)
            {
                healthManager.GainHealth(1);
                timer = 0f;
            }
        }
    }
}
