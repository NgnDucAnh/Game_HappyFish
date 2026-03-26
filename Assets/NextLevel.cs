using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public Level1Manager levelManager;

    // Hàm này sẽ được gọi từ Button (OnClick)
    public void OnClickNextLevel()
    {
        levelManager.OnLevelComplete();
    }
}
