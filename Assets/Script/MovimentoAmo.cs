using UnityEngine;
using UnityEngine.InputSystem;


public class MovimentoAmo : MonoBehaviour
{
    public float speed = 5f;

    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 movimento = new Vector3(x, y, 0f);

        transform.position += movimento * Time.deltaTime * speed;

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);

        transform.position = new Vector3(clampedX, clampedY, 0f);
    }
}

