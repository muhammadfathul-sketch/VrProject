using UnityEngine;
using TMPro;

public class JoystickInputDebugger : MonoBehaviour
{
    public TextMeshProUGUI debugText;
    public float axisThreshold = 0.2f;

    private KeyCode[] joystickButtons;

    void Start()
    {
        // Buat array semua KeyCode joystick button
        joystickButtons = new KeyCode[20];
        for (int i = 0; i < joystickButtons.Length; i++)
        {
            joystickButtons[i] = (KeyCode)((int)KeyCode.JoystickButton0 + i);
        }
    }

    void Update()
    {
        string inputLog = "";

        // Cek semua tombol joystick
        foreach (KeyCode key in joystickButtons)
        {
            if (Input.GetKeyDown(key))
            {
                inputLog += $"Button Pressed: {key}\n";
            }
        }

        // Cek semua axis umum
        CheckAxis("Horizontal", ref inputLog);
        CheckAxis("Vertical", ref inputLog);
        CheckAxis("Fire1", ref inputLog);
        CheckAxis("Fire2", ref inputLog);
        CheckAxis("Fire3", ref inputLog);
        CheckAxis("Jump", ref inputLog);
        CheckAxis("Submit", ref inputLog);
        CheckAxis("Cancel", ref inputLog);

        // Tambahan: Cek axis 0–9 (dari Input Manager lama)
        for (int i = 0; i <= 9; i++)
        {
            string axisName = "Joystick Axis " + i;
            float value = Input.GetAxisRaw("Axis" + i);
            if (Mathf.Abs(value) > axisThreshold)
            {
                inputLog += $"{axisName}: {value:F2}\n";
            }
        }

        debugText.text = string.IsNullOrEmpty(inputLog) ? "No input detected..." : inputLog;
    }

    void CheckAxis(string axisName, ref string log)
    {
        float value = Input.GetAxisRaw(axisName);
        if (Mathf.Abs(value) > axisThreshold)
        {
            log += $"Axis {axisName}: {value:F2}\n";
        }
    }
}
