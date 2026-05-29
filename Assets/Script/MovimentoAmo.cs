//using UnityEngine;
//using UnityEngine.InputSystem;


//public class MovimentoAmo : MonoBehaviour
//{
//    public float speed = 5f;

//    public float minX = -10f;
//    public float maxX = 10f;
//    public float minY = -5f;
//    public float maxY = 5f;

//    void Update()
//    {
//        float x = Input.GetAxis("Horizontal");
//        float y = Input.GetAxis("Vertical");

//        Vector3 movimento = new Vector3(x, y, 0f);

//        transform.position += movimento * Time.deltaTime * speed;

//        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
//        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);

//        transform.position = new Vector3(clampedX, clampedY, 0f);
//    }
//}

using Unity.VisualScripting;
using UnityEngine;

public class MovimentoAmo : MonoBehaviour
{
    [Header("Zone")]
    [SerializeField] private FishingZone fishingZone = FishingZone.Fiume;

    [Header("Velocità")]
    public float baseSpeed = 5f;

    [Header("Limiti")]
    public float minX = -10f;
    public float maxX = 10f;
    public float maxY = 5f;

    [Header("Limiti per lenza")]
    private float[] depthLimitsByLevel = new float[]
    {
        32f,
        -11f,
        -54f,
        -97f
    };

    private void Update()
    {
        if(!FishingGameState.isFishingGameActive)
            return;


        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        float finalSpeed = baseSpeed + UpgradeStats.HookSpeedBonus;

        Vector3 movimento = new Vector3(x, y, 0f);
        transform.position += movimento * Time.deltaTime * finalSpeed;

        float finalMinY = GetCurrentDepthLimit();

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, finalMinY, maxY);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    private float GetCurrentDepthLimit()
    {
        int lenzaLevel = UpgradeStats.GetLunghezzaLenzaLevel(fishingZone);
        lenzaLevel = Mathf.Clamp(lenzaLevel, 0, 3);
        if(depthLimitsByLevel == null || depthLimitsByLevel.Length == 0)
        {
            Debug.LogWarning("Depth limits array is not set up correctly.");
            return -2.5f; // Default depth limit
        }
        lenzaLevel = Mathf.Clamp(lenzaLevel, 0, depthLimitsByLevel.Length - 1);
        return depthLimitsByLevel[lenzaLevel];
    }
}


