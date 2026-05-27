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

using UnityEngine;

public class MovimentoAmo : MonoBehaviour
{
    [Header("Velocità")]
    public float baseSpeed = 5f;

    [Header("Limiti")]
    public float minX = -10f;
    public float maxX = 10f;
    public float baseMinY = -5f;
    public float maxY = 5f;

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        float finalSpeed = baseSpeed + UpgradeStats.HookSpeedBonus;

        Vector3 movimento = new Vector3(x, y, 0f);
        transform.position += movimento * Time.deltaTime * finalSpeed;

        float finalMinY = baseMinY - UpgradeStats.ClampedRopeLengthBonus;

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, finalMinY, maxY);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}


