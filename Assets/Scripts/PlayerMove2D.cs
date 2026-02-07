using UnityEngine;

public class PlayerMove2D : MonoBehaviour
{
    public float speed = 5f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector2 velocity = rb.linearVelocity;

        if (Mathf.Abs(h) > 0.01f)
            velocity.x = h * speed;

        velocity.y = rb.linearVelocity.y; 

        rb.linearVelocity = velocity;
    }
}
