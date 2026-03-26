using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Đảm bảo import SceneManagement

public class StartGame : MonoBehaviour
{
    // Phương thức này sẽ được gọi khi nút được nhấn
    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("ChooseCharacterScene"); // Chuyển sang scene "ChooseCharacterScene"
    }
}
