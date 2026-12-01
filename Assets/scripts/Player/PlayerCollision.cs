using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] Feedback feedback;

    // Cached for the coin magnet (Pickup.Update), so coins never search for the player.
    public static Transform Active { get; private set; }

    void Awake() => Active = transform;
    void OnEnable() => Active = transform;
    void OnDisable() { if (Active == transform) Active = null; }

    public void OnPickup()
    {
        gameManager.AddPickup();
        feedback.Pickup();
    }
    public void OnHitObstacle()
    {
        Haptics.Pulse();
        Active = null; // every hit ends the run: stop the magnet pulling coins onto the wreck
        gameManager.Lose();
        feedback.Hit();
    }
}
