using UnityEngine;

public enum FishingZone
{
    Fiume,
    Lago,
    Mare
}

public static class UpgradeStats
{
    private static int GetUpgradeLevel(string upgradeName)
    {
        int fiumeLevel = PlayerPrefs.GetInt("fiume_" + upgradeName, 0);
        int lagoLevel = PlayerPrefs.GetInt("lago_" + upgradeName, 0);
        int mareLevel = PlayerPrefs.GetInt("mare_" + upgradeName, 0);

        return fiumeLevel + lagoLevel + mareLevel;
    }

    private static string GetZonePrefix(FishingZone zone)
    {
        switch (zone)
        {
            case FishingZone.Fiume:
                return "fiume_";
                case FishingZone.Lago:
                return "lago_";
            case FishingZone.Mare:
                return "mare_";
            default:
                return "fiume_";
        }
    }

    public static int EnergiaLevel
    {
        get { return GetUpgradeLevel("energia"); }
    }

    public static int CaricoLevel
    {
        get { return GetUpgradeLevel("carico"); }
    }

    public static int VelocitaAmoLevel
    {
        get { return GetUpgradeLevel("velocita_amo"); }
    }

    public static int ValorePesciLevel
    {
        get { return GetUpgradeLevel("valore_pesci"); }
    }

    public static int GetLunghezzaLenzaLevel(FishingZone zone)
    {
        string key = GetZonePrefix(zone) + "lunghezza_lenza";
        return PlayerPrefs.GetInt(key,0);
    }

    public static float SessionTime
    {
        get
        {
            // base 15 secondi, +5 per ogni livello comprato in qualunque zona
            return 15f + EnergiaLevel * 5f;
        }
    }

    public static int MaxFishCarry
    {
        get
        {
            // base 3 pesci, +3 per ogni livello comprato in qualunque zona
            return 3 + CaricoLevel * 3;
        }
    }

    public static float HookSpeedBonus
    {
        get
        {
            // base 0, +0.25 per ogni livello comprato in qualunque zona
            return VelocitaAmoLevel * 0.25f;
        }
    }

    //public static float RopeLengthBonus
    //{
    //    get
    //    {
    //        // base 0, +0.25 per ogni livello comprato in qualunque zona
    //        return LunghezzaLenzaLevel * 0.25f;
    //    }
    //}

    //public static float ClampedRopeLengthBonus
    //{
    //    get
    //    {
    //        // limite massimo di profondità extra
    //        return Mathf.Min(RopeLengthBonus, 3f);
    //    }
    //}

    public static float FishValueBonusPercent
    {
        get
        {
            // base 0%, +10% per ogni livello comprato in qualunque zona
            return ValorePesciLevel * 0.10f;
        }
    }
}
