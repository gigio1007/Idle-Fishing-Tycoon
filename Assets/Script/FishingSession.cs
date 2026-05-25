using System.Collections.Generic;
using UnityEngine;
using Assets.Script;
public class FishingSession : MonoBehaviour
{
    public static FishingSession instance;

    [System.Serializable]
    public class FishData
    {
        public string fishName;
        public int value;
        public float bonus;
        public Sprite icon;
        public FishType type;

        public int GetFinalValue()
        {
            return Mathf.RoundToInt(value + (value * bonus));
        }
    }

    public List<FishData> caughtFish = new List<FishData>();

    void Awake()
    {
        instance = this;
    }

    public void AddFish(string name, int value, Sprite icon, FishType type)
    {
        caughtFish.Add(new FishData
        {
            fishName = name,
            value = value,
            icon = icon,
            type = type
        });
        Debug.Log("Aggiunto pesce: " + name);
        Debug.Log("Totale pesci: " + caughtFish.Count);
    }

    public void Clear()
    {
        caughtFish.Clear();
    }
}