using UnityEngine;
using Assets.Script;

public class MovimentoPesciFiume : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float changeTime = 2f;

    public float minX = 10f;
    public float maxX = 20f;
    public float minY = -5f;
    public float maxY = 5f;

    Vector2 direction;
    SpriteRenderer sr;

    [Header("Catch")]
    public bool Catturato = false;

    public Transform targetFollow;
    public bool followHook = false;

    [Header("Fish Data")]
    public string fishName;
    public int value = 10;
    public float bonus = 0.1f;

    public FishType fishType;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        ChangeDirection();
        InvokeRepeating(nameof(ChangeDirection), 0f, changeTime);
    }

    void Update()
    {
        // =========================
        // SE CATTURATO SEGUE AMO
        // =========================
        if (followHook && targetFollow != null)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                targetFollow.position + new Vector3(0.12f, 0.5f, 0),
                10f * Time.deltaTime
            );

            transform.rotation = Quaternion.Euler(0, 0, 90);
            return;
        }

        // =========================
        // MOVIMENTO NORMALE
        // =========================
        if (Catturato)
            return;

        transform.position += (Vector3)direction * speed * Time.deltaTime;

        if (direction.x < 0)
            sr.flipX = false;
        else if (direction.x > 0)
            sr.flipX = true;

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
        if (Catturato)
            return;

        direction = Random.insideUnitCircle.normalized;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (Catturato) return;

        if (other.CompareTag("Hook"))
        {
            Catturato = true;

            followHook = true;
            targetFollow = other.transform;

            FishingSession.instance.AddFish(
                fishName,
                value,
                GetComponent<SpriteRenderer>().sprite,
                fishType
            );
        }
    }

    void OnDisable()
    {
        CancelInvoke();
    }
}