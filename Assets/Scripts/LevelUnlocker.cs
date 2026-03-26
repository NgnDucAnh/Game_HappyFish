using UnityEngine;

public class LevelUnlocker : MonoBehaviour
{
    public static void UnlockNextLevel(int currentLevel)
    {
        int highestUnlocked = PlayerPrefs.GetInt("HighestUnlockedLevel", 0);

        if (currentLevel >= highestUnlocked)
        {
            PlayerPrefs.SetInt("HighestUnlockedLevel", currentLevel + 1);
            PlayerPrefs.Save();
            Debug.Log("Unlocked level " + (currentLevel + 1));
        }
    }
}
