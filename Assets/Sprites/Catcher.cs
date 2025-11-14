using UnityEngine;
using UnityEngine.InputSystem;

public class Catcher : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float move = 0f;

        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            move = -1f;
        else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            move = 1f;

        transform.Translate(Vector2.right * move * speed * Time.deltaTime);

        // Ekran chegarasida qolish
        float x = Mathf.Clamp(transform.position.x, -8f, 8f);
        transform.position = new Vector2(x, transform.position.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Apple"))
        {
            Destroy(collision.gameObject); // Olma yo‘qoladi
            GameManager.instance.AddScore(1); // +1 ball
        }
    }
}
