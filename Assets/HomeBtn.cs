using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeBtn : MonoBehaviour
{
    // Phương thức này sẽ được gọi khi nút được nhấn
    public void GoToHomeScene()
{
    SceneManager.LoadScene("StartGameScene");
}

public void GoToChooseCharacterScene()
{
    SceneManager.LoadScene("ChooseCharacterScene");
}

}
