using UnityEngine;
using UnityEngine.UI;

public class MotorUI : MonoBehaviour
{
    // Yeni script ismini referans alýyoruz
    public IndustrialMotorController motor;

    [Header("UI Elementleri")]
    public Text rpmText;
    public Text tempText;
    public Text stateText;
    public Text vibrationText; // Yeni eklenen veri

    // Durum renkleri için statik tanýmlar
    private readonly Color colorIdle = Color.gray;
    private readonly Color colorRunning = new Color(0, 0.8f, 0); // Koyu yeþil (okunabilir)
    private readonly Color colorWarning = new Color(1f, 0.6f, 0); // Turuncu
    private readonly Color colorError = Color.red;

    void Update()
    {
        if (motor == null) return;

        // RPM Gösterimi
        rpmText.text = $"RPM: {motor.currentRPM:F0}"; // Ondalýk gösterme

        // Sýcaklýk Gösterimi
        tempText.text = $"Temp: {motor.temperature:F1} °C";

        // Titreþim (Opsiyonel)
        if (vibrationText != null)
            vibrationText.text = $"Vibration: {motor.vibrationLevel:F2} mm/s";

        // Durum Metni ve Rengi
        stateText.text = motor.currentState.ToString().ToUpper();

        switch (motor.currentState)
        {
            case MotorState.Idle:
                stateText.color = colorIdle;
                rpmText.color = colorIdle;
                break;
            case MotorState.Running:
                stateText.color = colorRunning;
                rpmText.color = colorRunning;
                break;
            case MotorState.Warning:
                stateText.color = colorWarning;
                tempText.color = colorWarning;
                break;
            case MotorState.Error:
                stateText.color = colorError;
                tempText.color = colorError;
                break;
        }
    }

    // Buton Baðlantýlarý
    public void OnPowerBtn() => motor.TogglePower();
    public void OnOverloadBtn() => motor.ToggleOverload();
    public void OnFanBtn() => motor.ToggleFan();
    public void OnResetBtn() => motor.ResetMotor();
}