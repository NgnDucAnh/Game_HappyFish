using System.Collections;
using UnityEngine;

public class coroutine : MonoBehaviour
{
    public GameObject targetObject; // Đối tượng cần chớp tắt

    void Start()
    {
        if (targetObject != null) // Kiểm tra nếu có đối tượng
        {
            StartCoroutine(Blink(targetObject));
        }
        else
        {
            Debug.LogError("Chưa gán GameObject vào script!");
        }
    }

    IEnumerator Blink(GameObject obj)
    {
        while (true)
        {
            obj.SetActive(false); // Tắt vật thể
            yield return new WaitForSeconds(0.5f); // Chờ 5 giây
            obj.SetActive(true); // Bật vật thể trở lại
            yield return new WaitForSeconds(0.5f); // Chờ 5 giây
        }
    }
}
