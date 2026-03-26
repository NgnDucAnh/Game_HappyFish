using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ChooseLevelUI : MonoBehaviour
{
    public Button[] levelButtons; // 3 nút chọn màn
    public Image[] levelImages;   // hình ảnh tương ứng để làm hiệu ứng chọn
    public Button playButton;
    public Button backButton;
    public GameObject lockedPanel; // panel hiện nếu màn chưa mở

    private int selectedLevel = -1;
    private bool[] unlockedLevels = new bool[3]; // mặc định chỉ unlock level 0

    void Start()
    {   
         int highestUnlocked = PlayerPrefs.GetInt("HighestUnlockedLevel", 0);

        for (int i = 0; i < unlockedLevels.Length; i++)
    {
        unlockedLevels[i] = i <= highestUnlocked;
    }


        // Gán sự kiện nút
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int index = i; // cần biến trung gian
            levelButtons[i].onClick.AddListener(() => OnLevelSelect(index));
        }

        playButton.onClick.AddListener(OnPlay);
        backButton.onClick.AddListener(OnBack);

        lockedPanel.SetActive(false);
    }

    void OnLevelSelect(int levelIndex)
    {
        if (!unlockedLevels[levelIndex])
        {
            Debug.Log("Level chưa được mở!");
            lockedPanel.SetActive(true);
            return;
        }

        selectedLevel = levelIndex;

        // Cập nhật hiệu ứng chọn level
        for (int i = 0; i < levelImages.Length; i++)
        {
            levelImages[i].color = (i == selectedLevel) ? Color.white : Color.gray;
        }
    }

    void OnPlay()
    {
        if (selectedLevel == -1)
        {
            Debug.Log("Bạn chưa chọn màn nào.");
            return;
        }

        string sceneName = $"Map_{selectedLevel + 1}"; // ví dụ Level1, Level2...
        SceneManager.LoadScene(sceneName);
    }

    void OnBack()
    {
        SceneManager.LoadScene("StartGameScene");
    }

    public void CloseLockedPanel()
    {
        lockedPanel.SetActive(false);
    }
}
