using UnityEngine;

public class Active_PeluruKiri : MonoBehaviour
{
    [Header("Shooter")]
    public PeluruKiri shooter;   // drag object ShooterLeft ke sini

    private bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!activated && other.CompareTag("Player"))
        {
            activated = true;
            shooter.ActivateShooter();
        }
    }
}
