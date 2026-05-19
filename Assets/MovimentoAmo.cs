using UnityEngine;
using UnityEngine.InputSystem;

public class LimiteCamera : MonoBehaviour
{
    [SerializeField] float stepTraslazione = 0.01f;
    [SerializeField] float stepRotazione = 0.05f;
    //public float speed = 5f;
    //private Rigidbody2D rb;
    //private Vector2 input;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    rb = GetComponent<Rigidbody2D>();
    //}

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(0, stepTraslazione, 0);
        }
        else
            if (Keyboard.current.sKey.isPressed)
            {
                transform.Translate(0, -stepTraslazione, 0);
            }
            else
                if (Keyboard.current.aKey.isPressed)
                {
                    transform.Translate(-stepRotazione, 0, 0);
                }
                else
                    if (Keyboard.current.dKey.isPressed)
                    {
                        transform.Translate(stepRotazione, 0, 0);
                    }
    }

    //void FixedUpdate()
    //{
    //    rb.linearVelocity = input * speed;
    //}
}
