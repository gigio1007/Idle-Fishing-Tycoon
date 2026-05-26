using UnityEngine;

public class ZoneUnlockManager : MonoBehaviour
{
    public static ZoneUnlockManager instance;

    private const string LagoKey = "Zona_Lago_Sbloccata";
    private const string MareKey = "Zona_Mare_Sbloccata";

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public bool IsFiumeUnlocked()
    {
        return true;
    }

    public bool IsLagoUnlocked()
    {
        return PlayerPrefs.GetInt(LagoKey, 0) == 1;
    }

    public bool IsMareUnlocked()
    {
        return PlayerPrefs.GetInt(MareKey, 0) == 1;
    }

    public void UnlockLago()
    {
        PlayerPrefs.SetInt(LagoKey, 1);
        PlayerPrefs.Save();

        Debug.Log("Zona Lago sbloccata");
    }

    public void UnlockMare()
    {
        PlayerPrefs.SetInt(MareKey, 1);
        PlayerPrefs.Save();

        Debug.Log("Zona Mare sbloccata");
    }

    public void ResetZoneUnlocks()
    {
        PlayerPrefs.DeleteKey(LagoKey);
        PlayerPrefs.DeleteKey(MareKey);
        PlayerPrefs.Save();

        Debug.Log("Zone resettate");
    }
}