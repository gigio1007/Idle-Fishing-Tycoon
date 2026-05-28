//using UnityEngine;
//using Assets.Script;

//public class MovimentoPesciFiume : MonoBehaviour
//{
//    [Header("Movement")]
//    public float speed = 2f;
//    public float changeTime = 2f;

//    public float minX = 10f;
//    public float maxX = 20f;
//    public float minY = -5f;
//    public float maxY = 5f;

//    Vector2 direction;
//    SpriteRenderer sr;

//    [Header("Catch")]
//    public bool Catturato = false;

//    public Transform targetFollow;
//    public bool followHook = false;

//    [Header("Fish Data")]
//    public string fishName;
//    public int value = 10;
//    public float bonus = 0.1f;

//    public FishType fishType;

//    void Start()
//    {
//        sr = GetComponent<SpriteRenderer>();

//        ChangeDirection();
//        InvokeRepeating(nameof(ChangeDirection), 0f, changeTime);
//    }

//    void Update()
//    {
//        // =========================
//        // SE CATTURATO SEGUE AMO
//        // =========================
//        if (followHook && targetFollow != null)
//        {
//            transform.position = Vector3.Lerp(
//                transform.position,
//                targetFollow.position + new Vector3(0.12f, 0.5f, 0),
//                10f * Time.deltaTime
//            );

//            transform.rotation = Quaternion.Euler(0, 0, 90);
//            return;
//        }

//        // =========================
//        // MOVIMENTO NORMALE
//        // =========================
//        if (Catturato)
//            return;

//        transform.position += (Vector3)direction * speed * Time.deltaTime;

//        if (direction.x < 0)
//            sr.flipX = false;
//        else if (direction.x > 0)
//            sr.flipX = true;

//        float x = Mathf.Clamp(transform.position.x, minX, maxX);
//        float y = Mathf.Clamp(transform.position.y, minY, maxY);

//        transform.position = new Vector3(x, y, 0f);

//        if (transform.position.x <= minX || transform.position.x >= maxX ||
//            transform.position.y <= minY || transform.position.y >= maxY)
//        {
//            ChangeDirection();
//        }
//    }

//    void ChangeDirection()
//    {
//        if (Catturato)
//            return;

//        direction = Random.insideUnitCircle.normalized;
//    }

//    void OnTriggerEnter2D(Collider2D other)
//    {
//        if (Catturato) return;

//        if (other.CompareTag("Hook"))
//        {
//            Catturato = true;

//            followHook = true;
//            targetFollow = other.transform;

//            FishingSession.instance.AddFish(
//                fishName,
//                value,
//                GetComponent<SpriteRenderer>().sprite,
//                fishType
//            );
//        }
//    }

//    void OnDisable()
//    {
//        CancelInvoke();
//    }
//}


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

    private Vector3 originalScale;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;

        ChangeDirection();
        InvokeRepeating(nameof(ChangeDirection), 0f, changeTime);
    }

    private void Update()
    {
        // Stessa logica del Lago:
        // segue l'amo direttamente, senza Lerp e senza SetParent.
        if (followHook && targetFollow != null)
        {
            transform.position = targetFollow.position + caughtOffset;
            transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            transform.localScale = originalScale;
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
            Debug.LogError("FishingSession mancante nella scena Fiume!");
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

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        transform.localScale = originalScale;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        FishingSession.instance.AddFish(
            fishName,
            GetValueByFishType(),
            spriteRenderer != null ? spriteRenderer.sprite : null,
            fishType
        );

        Debug.Log("Pesce Fiume catturato e bloccato sull'amo: " + fishName);
    }

    private int GetValueByFishType()
    {
        switch (fishType)
        {
            case FishType.Pesce1:
                return 10;

            case FishType.Pesce2:
                return 25;

            case FishType.Pesce3:
                return 50;

            case FishType.Pesce4:
                return 100;

            default:
                return value;
        }
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}

