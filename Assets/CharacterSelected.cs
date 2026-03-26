using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Đảm bảo thêm namespace TextMeshPro
using UnityEngine.SceneManagement;

public class CharacterSelected : MonoBehaviour
{
    private int index;
    [SerializeField] GameObject[] characters;
    [SerializeField] TMP_Text characterText; // Sử dụng TMP_Text thay vì Text

    public static string selectedCharacter = ""; // Lưu nhân vật đã chọn

    void Start()
    {
        index = 0;
        selectCharacter();
    }

    public void onPrevBtn()
    {
        if (index == 1)
        {
            index--;
        }
        selectCharacter();
    }

    public void onNextBtn()
    {
        if (index == 0)
        {
            index++;
        }
        selectCharacter();
    }

    private void selectCharacter()
    {
        for (int i = 0; i < characters.Length; i++) 
        {
            if (i == index) 
            {
                characters[i].GetComponent<SpriteRenderer>().color = Color.white;
                characters[i].GetComponent<Animator>().enabled = true;
            }
            else
            {
                characters[i].GetComponent<SpriteRenderer>().color = Color.black;
                characters[i].GetComponent<Animator>().enabled = false;
            }
        }

        // Cập nhật TextMeshPro với tên của nhân vật hiện tại
        if (index == 0)
        {
            characterText.text = "Lily"; // Hiển thị tên Happy
        }
        else if (index == 1)
        {
            characterText.text = "Happy"; // Hiển thị tên Lily
        }
    }

    public void OnStartGame()
    {
        if (index == 0)
        {
            selectedCharacter = "Lily";
        }
        else if (index == 1)
        {
            selectedCharacter = "Happy";
        }

        SceneManager.LoadScene("ChooseLevelScene"); // Chuyển sang Map1Scene
    }
}
