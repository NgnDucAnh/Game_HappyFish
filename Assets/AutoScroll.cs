using UnityEngine;
using UnityEngine.UI;

public class AutoScroll : MonoBehaviour
{
    public ScrollRect scrollRect; // Kéo Scroll View vào đây
    public float scrollSpeed = 0.5f; // Tốc độ cuộn

    private void Update()
    {
        if (scrollRect.verticalNormalizedPosition > 0) 
        {
            scrollRect.verticalNormalizedPosition -= scrollSpeed * Time.deltaTime;
        }
    }
}
