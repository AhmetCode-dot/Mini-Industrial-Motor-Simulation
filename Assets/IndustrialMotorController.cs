using UnityEngine;

public enum MotorState
{
    Idle,       // Beklemede
    Running,    // Çalýþýyor
    Warning,    // Uyarý (Isýnma)
    Error       // Hata (Aþýrý Isýnma/Arýza)
}

public class IndustrialMotorController : MonoBehaviour
{
    [Header("Fiziksel Deðerler")]
    public float currentRPM = 0f;
    public float temperature = 25f;
    public float vibrationLevel = 0f; // Titreþim verisi (Dijital ikiz için önemli)

    [Header("Ayarlar & Limitler")]
    public float targetRunRPM = 2800f; // Hedeflenen çalýþma hýzý
    public float accelerationRate = 2f; // Hýzlanma ivmesi (Atalet)
    public float maxTemparature = 120f;
    public float warningTemp = 70f;
    public float dangerTemp = 95f;
    public float ambientTemp = 25f; // Ortam sýcaklýðý

    [Header("Referanslar")]
    public Transform shaftObject; // Dönen parça
    public Renderer motorBodyRenderer; // Renk deðiþimi için (Emission kullanýlacak)

    // Gerçekçi dokuyu bozmamak için renk deðiþimini Emission ile yapacaðýz
    private Material motorMaterial;
    private int emissionColorId;

    [Header("Durumlar")]
    public MotorState currentState = MotorState.Idle;
    public bool isMotorOn = false;
    public bool fanBroken = false;
    public bool overload = false;

    // RPM yumuþatma için
    private float currentVelocityRef;

    void Start()
    {
        // Material referansýný al (Performans için Start'ta önbelleðe alýyoruz)
        if (motorBodyRenderer != null)
        {
            motorMaterial = motorBodyRenderer.material;
            motorMaterial.EnableKeyword("_EMISSION"); // Emission'ý aktif et
            emissionColorId = Shader.PropertyToID("_EmissionColor");
        }
    }

    void Update()
    {
        HandlePhysics();
        CheckStatus();
        ApplyVisuals();
    }

    void HandlePhysics()
    {
        // 1. RPM Mantýðý (SmoothDamp ile gerçekçi atalet)
        float targetRPM = 0f;

        if (currentState != MotorState.Error && isMotorOn)
        {
            targetRPM = targetRunRPM;

            // Aþýrý yük varsa motor zorlanýr, hýz düþer
            if (overload) targetRPM *= 0.85f;
        }

        // Motor anýnda durmaz veya hýzlanmaz, bir eylemsizliði vardýr:
        currentRPM = Mathf.SmoothDamp(currentRPM, targetRPM, ref currentVelocityRef, 1f / accelerationRate);

        // Þaftý Döndür
        if (shaftObject != null)
        {
            // RPM -> Derece/Saniye dönüþümü (RPM * 360 / 60) = RPM * 6
            shaftObject.Rotate(Vector3.forward, currentRPM * 6f * Time.deltaTime);
            // NOT: Asset'e göre Vector3.forward, .up veya .right olabilir. Deneyerek bulabilirsin.
        }

        // 2. Sýcaklýk Mantýðý (Termodinamik simülasyonu)
        float heatGeneration = 0f;

        // Dönme sürtünmesinden kaynaklý ýsý
        if (currentRPM > 10f)
            heatGeneration += (currentRPM / targetRunRPM) * 5f;

        // Aþýrý yük varsa çok hýzlý ýsýnýr (I^2*R mantýðý)
        if (overload && isMotorOn)
            heatGeneration += 15f;

        // Soðutma
        float coolingFactor = fanBroken ? 0.2f : 1.0f; // Fan bozuksa az soður
        float cooling = (temperature - ambientTemp) * 0.1f * coolingFactor;

        temperature += (heatGeneration - cooling) * Time.deltaTime;
        temperature = Mathf.Clamp(temperature, ambientTemp, maxTemparature);

        // 3. Titreþim Simülasyonu (Sensör verisi gibi)
        // RPM arttýkça ve overload varsa titreþim artar
        vibrationLevel = (currentRPM / targetRunRPM) * (overload ? 2.5f : 0.5f);
        if (fanBroken) vibrationLevel += 1.0f; // Fan bozuksa balanssýzlýk yapar
    }

    void CheckStatus()
    {
        if (temperature >= dangerTemp)
        {
            currentState = MotorState.Error;
            isMotorOn = false; // Güvenlik kilidi: Motoru kapat
        }
        else if (temperature >= warningTemp)
        {
            currentState = MotorState.Warning;
        }
        else if (isMotorOn && currentRPM > 100f)
        {
            currentState = MotorState.Running;
        }
        else
        {
            currentState = MotorState.Idle;
        }
    }

    void ApplyVisuals()
    {
        if (motorMaterial == null) return;

        Color targetEmission = Color.black; // Iþýk yok (Idle)

        switch (currentState)
        {
            case MotorState.Running:
                // Hafif yeþil bir hale (isteðe baðlý, genelde normalde yanmaz)
                targetEmission = new Color(0, 0.2f, 0);
                break;
            case MotorState.Warning:
                // Sarý uyarý parlamasý
                targetEmission = new Color(0.5f, 0.5f, 0);
                break;
            case MotorState.Error:
                // Kýrmýzý hata parlamasý (Yanýp sönme efekti eklenebilir)
                float pulse = Mathf.PingPong(Time.time * 5f, 1f);
                targetEmission = new Color(pulse, 0, 0);
                break;
        }

        // Rengi yumuþak geçiþle uygula
        Color currentEmission = motorMaterial.GetColor(emissionColorId);
        motorMaterial.SetColor(emissionColorId, Color.Lerp(currentEmission, targetEmission, Time.deltaTime * 5f));
    }

    // UI Kontrolleri için Public Metotlar
    public void TogglePower() { isMotorOn = !isMotorOn; if (currentState == MotorState.Error) ResetMotor(); }
    public void ToggleOverload() => overload = !overload;
    public void ToggleFan() => fanBroken = !fanBroken;

    public void ResetMotor()
    {
        isMotorOn = false;
        temperature = ambientTemp;
        currentState = MotorState.Idle;
        fanBroken = false;
        overload = false;
    }
}