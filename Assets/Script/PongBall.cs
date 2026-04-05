using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PongBall : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 direction = Vector2.zero;
    public float speed;
    public float force;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void OnEnable()
    {
       if(rb == null){
            rb = GetComponent<Rigidbody2D>();
       } 
       ThrowBall();
    }

    private Vector2 GenerateRandomDirection()
    {
        float randomvalue = Random.Range(0f, 2f * Mathf.PI * 360f);
        return new Vector2(Mathf.Cos(randomvalue), Mathf.Sin(randomvalue));
    }

    private void ThrowBall()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.AddForce(GenerateRandomDirection() * speed * force);
    }
}
