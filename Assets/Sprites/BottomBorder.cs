using UnityEngine;

public class BottomBorder : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Apple"))
        {
            Destroy(collision.gameObject); // Olma yo'qoladi
            GameManager.instance.GameOver(); // O'yin tugaydi
        }
    }
}
