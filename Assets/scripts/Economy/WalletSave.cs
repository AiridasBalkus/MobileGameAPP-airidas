using UnityEngine;

public static class WalletSave
{
    const string CoinsKey = "wallet.coins", LevelKey = "wallet.level", MagnetKey = "wallet.magnet";

    public static void Save(Wallet w)
    {
        PlayerPrefs.SetInt(CoinsKey, w.Coins);
        PlayerPrefs.SetInt(LevelKey, w.Level);
        PlayerPrefs.SetInt(MagnetKey, w.MagnetLevel);
        PlayerPrefs.Save();                     // flush to disk now
    }

    public static void Load(Wallet w) =>
        w.Restore(PlayerPrefs.GetInt(CoinsKey, 0), PlayerPrefs.GetInt(LevelKey, 0),
                  PlayerPrefs.GetInt(MagnetKey, 0));

    public static void Reset(Wallet w)
    {
        PlayerPrefs.DeleteKey(CoinsKey);
        PlayerPrefs.DeleteKey(LevelKey);
        PlayerPrefs.DeleteKey(MagnetKey);
        PlayerPrefs.Save();
        w.Restore(0, 0, 0);
    }
}
