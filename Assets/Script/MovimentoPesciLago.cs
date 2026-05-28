using UnityEngine;
using Assets.Script;

public class MovimentoPesciLago : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float changeTime = 2f;
    public float minX = 10f;
    public float maxX = 20f;
    public float minY = -5f;
    public float maxY = 5f;

    private Vector2 direction;
    private SpriteRenderer sr;

    [Header("Catch")]
    public bool Catturato = false;
    public Transform targetFollow;
    public bool followHook = false;

    [Header("Posizione quando catturato")]
    public Vector3 caughtOffset = new Vector3(0.12f, 0.5f, 0f);

    [Header("Fish Data")]
    public string fishName;
    public int value = 10;
    public FishType fishType;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        ChangeDirection();
        InvokeRepeating(nameof(ChangeDirection), 0f, changeTime);
    }

    private void Update()
    {
        if (followHook && targetFollow != null)
        {
            transform.position = targetFollow.position + caughtOffset;
            transform.rotation = Quaternion.Euler(0, 0, 90);
            return;
        }

        if (Catturato)
            return;

        transform.position += (Vector3)direction * speed * Time.deltaTime;

        if (sr != null)
        {
            if (direction.x < 0)
                sr.flipX = false;
            else if (direction.x > 0)
                sr.flipX = true;
        }

        float x = Mathf.Clamp(transform.position.x, minX, maxX);
        float y = Mathf.Clamp(transform.position.y, minY, maxY);

        transform.position = new Vector3(x, y, transform.position.z);

        if (transform.position.x <= minX ||
            transform.position.x >= maxX ||
            transform.position.y <= minY ||
            transform.position.y >= maxY)
        {
            ChangeDirection();
        }
    }

    private void ChangeDirection()
    {
        if (Catturato)
            return;

        direction = Random.insideUnitCircle.normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!FishingGameState.isFishingGameActive)
            return;

        if (Catturato)
            return;

        if (!other.CompareTag("Hook"))
            return;

        if (FishingSession.instance == null)
        {
            Debug.LogError("FishingSession mancante nella scena Lago!");
            return;
        }

        if (!FishingSession.instance.CanCatchMoreFish())
        {
            Debug.Log("Carico massimo raggiunto. Pesce non catturato.");
            return;
        }

        Catturato = true;
        followHook = true;
        targetFollow = other.transform;

        CancelInvoke();

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.simulated = false;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        FishingSession.instance.AddFish(
            fishName,
            value,
            spriteRenderer != null ? spriteRenderer.sprite : null,
            fishType
        );
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}


//using UnityEngine;
//using Assets.Script;

//public class MovimentoPesciLago : MonoBehaviour
//{
//    [Header("Movement")]
//    public float speed = 2f;
//    public float changeTime = 2f;
//    public float minX = 10f;
//    public float maxX = 20f;
//    public float minY = -5f;
//    public float maxY = 5f;

//    private Vector2 direction;
//    private SpriteRenderer sr;

//    [Header("Catch")]
//    public bool Catturato = false;
//    public Transform targetFollow;
//    public bool followHook = false;

//    [Header("Posizione quando catturato")]
//    public Vector3 caughtOffset = new Vector3(0.12f, 0.5f, 0f);

//    [Header("Fish Data")]
//    public string fishName;
//    public int value = 10;
//    public FishType fishType;

//    private void Start()
//    {
//        sr = GetComponent<SpriteRenderer>();
//        ChangeDirection();
//        InvokeRepeating(nameof(ChangeDirection), 0f, changeTime);
//    }

//    private void Update()
//    {
//        if (followHook && targetFollow != null)
//        {
//            transform.position = targetFollow.position + caughtOffset;
//            transform.rotation = Quaternion.Euler(0, 0, 90);
//            return;
//        }

//        if (Catturato)
//            return;

//        transform.position += (Vector3)direction * speed * Time.deltaTime;

//        if (sr != null)
//        {
//            if (direction.x < 0)
//                sr.flipX = false;
//            else if (direction.x > 0)
//                sr.flipX = true;
//        }

//        float x = Mathf.Clamp(transform.position.x, minX, maxX);
//        float y = Mathf.Clamp(transform.position.y, minY, maxY);

//        transform.position = new Vector3(x, y, transform.position.z);

//        if (transform.position.x <= minX ||
//            transform.position.x >= maxX ||
//            transform.position.y <= minY ||
//            transform.position.y >= maxY)
//        {
//            ChangeDirection();
//        }
//    }

//    private void ChangeDirection()
//    {
//        if (Catturato)
//            return;

//        direction = Random.insideUnitCircle.normalized;
//    }

//    private void OnTriggerEnter2D(Collider2D other)
//    {
//        if (Catturato)
//            return;

//        if (!other.CompareTag("Hook"))
//            return;

//        if (FishingSession.instance == null)
//        {
//            Debug.LogError("FishingSession mancante nella scena Lago!");
//            return;
//        }

//        if (!FishingSession.instance.CanCatchMoreFish())
//        {
//            Debug.Log("Carico massimo raggiunto. Pesce non catturato.");
//            return;
//        }

//        Catturato = true;
//        followHook = true;
//        targetFollow = other.transform;

//        CancelInvoke();

//        Collider2D col = GetComponent<Collider2D>();
//        if (col != null)
//            col.enabled = false;

//        Rigidbody2D rb = GetComponent<Rigidbody2D>();
//        if (rb != null)
//            rb.simulated = false;

//        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

//        FishingSession.instance.AddFish(
//            fishName,
//            value,
//            spriteRenderer != null ? spriteRenderer.sprite : null,
//            fishType
//        );
//    }

//    private void OnDisable()
//    {
//        CancelInvoke();
//    }
//}
