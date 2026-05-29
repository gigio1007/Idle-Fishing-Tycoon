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
        public int baseValue;
        public int finalValue;
        public float bonusPercent;
        public Sprite icon;
        public FishType type;
    }

    public List<FishData> caughtFish = new List<FishData>();

    private void Awake()
    {
        instance = this;
    }

    public bool CanCatchMoreFish()
    {
        return caughtFish.Count < UpgradeStats.MaxFishCarry;
    }

    public void AddFish(string name, int value, Sprite icon, FishType type)
    {
        if (!CanCatchMoreFish())
        {
            Debug.Log("Carico massimo raggiunto");
            return;
        }

        float bonus = UpgradeStats.FishValueBonusPercent;
        int finalValue = Mathf.RoundToInt(value + value * bonus);

        caughtFish.Add(new FishData
        {
            fishName = name,
            baseValue = value,
            finalValue = finalValue,
            bonusPercent = bonus,
            icon = icon,
            type = type
        });

        Debug.Log("Pesce aggiunto: " + name + " valore finale: " + finalValue);
    }

    public void Clear()
    {
        caughtFish.Clear();
    }
}

//using System.Collections.Generic;
//using UnityEngine;
//using Assets.Script;

//public class FishingSession : MonoBehaviour
//{
//    public static FishingSession instance;

//    [System.Serializable]
//    public class FishData
//    {
//        public string fishName;
//        public int baseValue;
//        public int finalValue;
//        public float bonusPercent;
//        public Sprite icon;
//        public FishType type;
//    }

//    public List<FishData> caughtFish = new List<FishData>();

//    private void Awake()
//    {
//        instance = this;
//    }

//    public bool CanCatchMoreFish()
//    {
//        return caughtFish.Count < UpgradeStats.MaxFishCarry;
//    }

//    public int CurrentFishCount()
//    {
//        return caughtFish.Count;
//    }

//    public void AddFish(string name, int value, Sprite icon, FishType type)
//    {
//        if (!CanCatchMoreFish())
//        {
//            Debug.Log("Carico massimo raggiunto: " + UpgradeStats.MaxFishCarry);
//            return;
//        }

//        float bonus = UpgradeStats.FishValueBonusPercent;
//        int finalValue = Mathf.RoundToInt(value + value * bonus);

//        caughtFish.Add(new FishData
//        {
//            fishName = name,
//            baseValue = value,
//            finalValue = finalValue,
//            bonusPercent = bonus,
//            icon = icon,
//            type = type
//        });

//        Debug.Log("Aggiunto pesce: " + name);
//        Debug.Log("Valore base: " + value + " | Valore finale: " + finalValue);
//        Debug.Log("Totale pesci: " + caughtFish.Count + "/" + UpgradeStats.MaxFishCarry);
//    }

//    public void Clear()
//    {
//        caughtFish.Clear();
//    }
//}
