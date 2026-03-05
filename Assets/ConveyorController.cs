using UnityEngine;

public class ConveyorController : MonoBehaviour
{
    public IndustrialMotorController motor; // Motor scriptin buraya
    public Renderer beltRenderer;           // Bant�n kendisi (Mesh Renderer) buraya

    [Header("Ayarlar")]
    public float visualSpeedMultiplier = 0.05f;  // G�r�nt� ak�� h�z� (Texture)
    public float physicalSpeedMultiplier = 2.0f; // Kutu itme h�z� (Fizik)

    private float currentScroll = 0f;

    void Update() // Sadece G�r�nt� (Texture Kayd�rma)
    {
        if (motor != null && motor.currentRPM > 1f)
        {
            // RPM'e g�re dokuyu kayd�r
            float moveAmount = motor.currentRPM * visualSpeedMultiplier * Time.deltaTime;
            currentScroll += moveAmount;

            // Texture'� Y ekseninde (veya desenine g�re X) kayd�r
            beltRenderer.material.mainTextureOffset = new Vector2(0, currentScroll);
        }
    }

    void OnCollisionStay(Collision collision) // Fiziksel �tme
    {
        // 1. Motor duruyorsa hi� u�ra�ma
        if (motor == null || motor.currentRPM < 5f) return;

        // 2. �arpan �eyin Rigidbody'si var m�?
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

        // 3. Varsa ve "Kinematic" de�ilse it
        if (rb != null && !rb.isKinematic)
        {
            // --- Y�N TAY�N� (EN �NEML� KISIM) ---
            // Band�n Mavi Ok (Forward) y�n�n� al
            Vector3 pushDirection = transform.forward;

            // H�z hesab�: RPM ile do�ru orant�l�
            float targetSpeed = motor.currentRPM * physicalSpeedMultiplier * 0.01f;

            // --- HATA AYIKLAMA (DEBUG) ---
            // Sahne ekran�nda (Scene View) kutudan ��kan K�rm�z� �izgiyi ara!
            Debug.DrawRay(collision.transform.position, pushDirection * 2f, Color.red);

            // --- HAREKET ETT�RME ---
            // Mevcut h�z� al
            Vector3 newVelocity = rb.linearVelocity;

            // Sadece X ve Z (Yatay) h�z�n� de�i�tir, Y (D��me) kals�n
            // Bu sayede kutu havada u�maz, banda yap���k gider
            newVelocity.x = pushDirection.x * targetSpeed;
            newVelocity.z = pushDirection.z * targetSpeed;

            // Yeni h�z� uygula
            rb.linearVelocity = newVelocity;
        }
    }
}