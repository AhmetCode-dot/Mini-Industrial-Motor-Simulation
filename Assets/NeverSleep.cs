using UnityEngine;

public class NeverSleep : MonoBehaviour
{
    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>(); // Küp asla sleep modda kalmasýn.

        if (rb != null)
        {
           
            rb.sleepThreshold = 0.0f; // Asla uyuma eþiði (0 yaparsan hiç uyumaz)

            
        }
    }

    void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && rb.IsSleeping())
        {
            rb.WakeUp(); // Eðer uyuduysa zorla uyandýr!
        }
    }
}