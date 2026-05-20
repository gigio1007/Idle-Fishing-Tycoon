using UnityEngine;

public class CatturaAmo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Fish"))
        {
            collision.transform.SetParent(transform);

            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if(rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
            collision.transform.localPosition = new Vector3(0,-0.5f, 0);    
        }
    }
}
