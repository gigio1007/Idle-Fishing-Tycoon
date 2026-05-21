using UnityEngine;

public class AmoCatch : MonoBehaviour
{
    public Transform FishHolder;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fish"))
        {
            // FERMA movimento del pesce
            MovimentoPesci fm = collision.GetComponent<MovimentoPesci>();
            if (fm != null && !fm.Catturato)
            {
                fm.Catturato = true;
                collision.transform.SetParent(transform);
                collision.transform.localPosition = new Vector3(0, -0.5f, 0);
            }

        }
    }
}