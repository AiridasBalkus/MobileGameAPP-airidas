using UnityEngine;

public class Pickup : PooledItem
{
    const float SpinSpeed = 120f; // degrees per second
    const float BobHeight = 0.15f;
    const float BobSpeed = 3f;
    // Coin magnet: radius 1.5 + 1.0 per level (level capped at Wallet.MagnetMaxLevel).
    const float MagnetBaseRadius = 1.5f;
    const float MagnetRadiusPerLevel = 1.0f;
    const float MagnetSpeed = 20f;  // above the player's top speed (12 u/s) so coins always catch up
    float _baseY;
    bool _attracted;                // latched once in range, so a coin never drops out of the pull

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnEnable()
    {
        _baseY = transform.position.y; // pool sets the position before enabling
        _attracted = false;
    }

    protected override void Update()
    {
        base.Update();
        if (!isActiveAndEnabled) return; // released by base.Update this frame

        var p = transform.position;
        var player = PlayerCollision.Active;
        if (player != null && (_attracted || InMagnetRange(p, player.position)))
        {
            _attracted = true;
            // Time.deltaTime is 0 while paused, so the pull stops with the game.
            p = Vector3.MoveTowards(p, player.position, MagnetSpeed * Time.deltaTime);
        }
        else
        {
            p.y = _baseY + Mathf.Sin(Time.time * BobSpeed + p.z) * BobHeight;
        }
        transform.SetPositionAndRotation(p, Quaternion.Euler(0f, Time.time * SpinSpeed, 0f));
    }

    static bool InMagnetRange(Vector3 coin, Vector3 player)
    {
        var wallet = Wallet.Instance;
        if (wallet == null) return false;
        int level = Mathf.Min(wallet.MagnetLevel, Wallet.MagnetMaxLevel);
        if (level <= 0) return false;
        float r = MagnetBaseRadius + MagnetRadiusPerLevel * level;
        return (coin - player).sqrMagnitude <= r * r;
    }

    void OnTriggerEnter(Collider other)
    {
        var pickup = other.GetComponent<PlayerCollision>();
        if (pickup == null) return;
        pickup.OnPickup();
        Pool.Release(this);
    }
}
