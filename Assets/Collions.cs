using System.Collections;
using UnityEngine;

public class Collions : MonoBehaviour
{
    public WaterHealthManager healthManager;
    public float pushDistance = 0.5f;
    public float damageInterval = 1f;

    private bool isTouchingCat = false;
    private Coroutine damageCoroutine;

    private AudioManager audioManager;

    private void Start()
    {
        // Tìm đối tượng AudioManager trong scene
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cat"))
        {
            isTouchingCat = true;
            Debug.Log("touching");
            damageCoroutine = StartCoroutine(DamageOverTime(collision));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cat"))
        {
            isTouchingCat = false;
            if (damageCoroutine != null)
                StopCoroutine(damageCoroutine);
        }
    }

    IEnumerator DamageOverTime(Collision2D catCollision)
    {
        while (isTouchingCat)
        {
            if (healthManager != null)
                healthManager.LoseHealth(1);

            // Phát âm thanh khi chạm
            if (audioManager != null)
                audioManager.PlayDamageSound();
            else
                Debug.LogWarning("AudioManager not found!");

            // Rung màn hình nếu có Camera
            if (Camera.main != null)
                StartCoroutine(ShakeScreen());
            else
                Debug.LogError("Main Camera is NULL — hãy gắn tag 'MainCamera' cho camera chính.");

            // Đẩy shark ra khỏi cat ngay lập tức
            Vector2 pushDirection = (transform.position - catCollision.transform.position).normalized;
            transform.position += (Vector3)(pushDirection * pushDistance);

            yield return new WaitForSeconds(damageInterval);
            

        }
    }

    IEnumerator ShakeScreen(float duration = 0.2f, float magnitude = 0.1f)
    {
        Vector3 originalPos = Camera.main.transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            Camera.main.transform.localPosition = originalPos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }

        Camera.main.transform.localPosition = originalPos;
    }
}
