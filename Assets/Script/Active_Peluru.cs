using UnityEngine;

public class Active_Peluru : MonoBehaviour
{
    public Peluru peluru;
    private bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;
            peluru.ActivateShooter();
        }
    }
}
