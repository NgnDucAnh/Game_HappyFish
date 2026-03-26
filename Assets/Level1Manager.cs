using UnityEngine;

public class Level1Manager : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f; // Đảm bảo game không bị pause khi vào scene
    }

    public void OnLevelComplete()
    {
        // Gọi hàm mở khóa level tiếp theo
        LevelUnlocker.UnlockNextLevel(1);

        // Chuyển về scene chọn màn
        UnityEngine.SceneManagement.SceneManager.LoadScene("ChooseLevelScene");
    }
}
