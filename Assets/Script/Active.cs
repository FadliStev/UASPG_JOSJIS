using UnityEngine;

public class Active : MonoBehaviour
{
    public Lift lift;   // drag object Lift ke sini
    private bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;
            lift.ActivateLift();

        }
    }
}
