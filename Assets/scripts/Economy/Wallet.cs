using UnityEngine;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance { get; private set; }

    public const int MagnetMaxLevel = 5;

    public int Coins { get; private set; }
    public int Level { get; private set; }          // lane-change upgrade
    public int MagnetLevel { get; private set; }    // coin magnet upgrade
    public event System.Action Changed;
    public int NextCost => (int)(100 * Mathf.Pow(1.5f, Level));
    public int NextMagnetCost => (int)(100 * Mathf.Pow(1.5f, MagnetLevel));
    public bool MagnetMaxed => MagnetLevel >= MagnetMaxLevel;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Earn(int n) { Coins += n; Changed?.Invoke(); }

    // Kept for existing callers: leaves the magnet level as it is.
    public void Restore(int c, int l) => Restore(c, l, MagnetLevel);

    public void Restore(int c, int l, int magnet)
    {
        Coins = c; Level = l; MagnetLevel = Mathf.Clamp(magnet, 0, MagnetMaxLevel);
        Changed?.Invoke();
    }

    public bool TryUpgrade()
    {
        int cost = NextCost;
        if (Coins < cost) return false;
        Coins -= cost; Level++;
        Telemetry.Log("upgrade_purchased", ("upgrade_id", "speed"), ("level", Level),
            ("cost", cost), ("coins_left", Coins));
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgradeMagnet()
    {
        if (MagnetMaxed) return false;
        int cost = NextMagnetCost;
        if (Coins < cost) return false;
        Coins -= cost; MagnetLevel++;
        Telemetry.Log("upgrade_purchased", ("upgrade_id", "magnet"), ("level", MagnetLevel),
            ("cost", cost), ("coins_left", Coins));
        Changed?.Invoke();
        return true;
    }
}
