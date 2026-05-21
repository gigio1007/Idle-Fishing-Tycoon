using UnityEngine;

public class MovimentoPesciMare : MonoBehaviour
{
    public float speed = 2f;
    public float changeTime = 2f;

    public float minX = 10f;
    public float maxX = 20f;
    public float minY = -5f;
    public float maxY = 5f;

    Vector2 direction;
    SpriteRenderer sr;
    public bool Catturato = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        ChangeDirection();
        InvokeRepeating("ChangeDirection", 0f, changeTime);
    }

    // Update is called once per frame
    void Update()
    {
        if(Catturato)
            return;
        
        transform.position += (Vector3)direction * speed * Time.deltaTime;

        if (direction.x < 0)
        {
            sr.flipX = true;
        }
        else if (direction.x > 0)
        {
            sr.flipX = false;
        }

        float x = Mathf.Clamp(transform.position.x, minX, maxX);
        float y = Mathf.Clamp(transform.position.y, minY, maxY);

        transform.position = new Vector3(x, y, 0f);

        if (transform.position.x <= minX || transform.position.x >= maxX ||
            transform.position.y <= minY || transform.position.y >= maxY)
        {
            ChangeDirection();
        }

    }

    void ChangeDirection()
    {
        if(Catturato)
            return;
        direction = Random.insideUnitCircle.normalized;
    }
}