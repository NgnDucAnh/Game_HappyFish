using UnityEngine;

public class Goal : MonoBehaviour
{
    public GameObject CompletePanel; // <- Khai báo panel hoàn thành

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CompletePanel.SetActive(true); // <- Hiện panel khi hoàn thành
        }
    }
}
