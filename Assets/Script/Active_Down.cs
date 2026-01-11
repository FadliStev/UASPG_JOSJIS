using UnityEngine;

public class Active_Down : MonoBehaviour
{
    public LIft_Down liftDown;   // drag object LiftDown ke sini

    private bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (activated) return;

        activated = true;

        if (liftDown != null)
        {
            liftDown.ActivateLift();
            
        }
        
    }
}
