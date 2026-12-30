
using System;
using UnityEngine;
using UnityEngine.UI;

public class ClassicAdvancedSettings : MonoBehaviour
{
    public static ClassicAdvancedSettings Instance;

    [Header("Gyroscope")]
    public bool gyroscopeEnabled = true;
    public GyroscopeMode gyroscopeMode = GyroscopeMode.ScopeOn;

    [Header("Camera Sensitivity")]
    [Range(1, 300)] public float tppNoScope = 120;
    [Range(1, 300)] public float fppNoScope = 110;
    [Range(1, 300)] public float redDot = 55;
    [Range(1, 300)] public float scope2x = 45;
    [Range(1, 300)] public float scope3x = 35;
    [Range(1, 300)] public float scope4x = 25;
    [Range(1, 300)] public float scope6x = 15;
    [Range(1, 300)] public float scope8x = 10;

    [Header("ADS Sensitivity")]
    [Range(1, 300)] public float adsNoScope = 100;
    [Range(1, 300)] public float adsRedDot = 50;
    [Range(1, 300)] public float ads2x = 40;
    [Range(1, 300)] public float ads3x = 30;
    [Range(1, 300)] public float ads4x = 22;
    [Range(1, 300)] public float ads6x = 12;
    [Range(1, 300)] public float ads8x = 8;

    [Header("Gyroscope Sensitivity")]
    [Range(1, 400)] public float gyroNoScope = 300;
    [Range(1, 400)] public float gyroRedDot = 300;
    [Range(1, 400)] public float gyro2x = 280;
    [Range(1, 400)] public float gyro3x = 240;
    [Range(1, 400)] public float gyro4x = 200;
    [Range(1, 400)] public float gyro6x = 100;
    [Range(1, 400)] public float gyro8x = 70;

    [Header("Free Look")]
    [Range(1, 300)] public float tppFreeLook = 120;
    [Range(1, 300)] public float fppFreeLook = 100;
    [Range(1, 300)] public float parachuteFreeLook = 120;

    [Header("Scope Speed")]
    [Range(1, 300)] public float scopeSwitchSpeed = 100;
    [Range(1, 300)] public float scopeOpenSpeed = 100;

    [Header("Controls")]
    public bool aimAssist = true;
    public bool quickScopeSwitch = true;
    public bool peekAndFire = true;
    public bool holdToAim = false;
    public bool leftFireButton = true;

    [Header("UI References")]
    public Toggle gyroToggle;
    public Dropdown gyroModeDropdown;
    public Slider gyroRedDotSlider;
    public Slider gyro2xSlider;
    public Slider gyro3xSlider;
    public Slider gyro4xSlider;
    public Slider gyro6xSlider;
    public Slider gyro8xSlider;

    public enum GyroscopeMode
    {
        Off,
        ScopeOn,
        AlwaysOn
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadSettings();
        ApplyGyroscope();
        UpdateUI();
    }

    private void Update()
    {
        ApplyGyroscope();
    }

    public void SetGyroscopeEnabled(bool enabled)
    {
        gyroscopeEnabled = enabled;

        if (!enabled)
            gyroscopeMode = GyroscopeMode.Off;
        else if (gyroscopeMode == GyroscopeMode.Off)
            gyroscopeMode = GyroscopeMode.ScopeOn;

        ApplyGyroscope();
        SaveSettings();
    }

    public void SetGyroscopeMode(int mode)
    {
        gyroscopeMode = (GyroscopeMode)Mathf.Clamp(
            mode, 0, Enum.GetValues(typeof(GyroscopeMode)).Length - 1
        );

        gyroscopeEnabled = gyroscopeMode != GyroscopeMode.Off;
        ApplyGyroscope();
        SaveSettings();
    }

    public void SetGyroRedDot(float value)
    {
        gyroRedDot = Mathf.Clamp(value, 1, 400);
        SaveSettings();
    }

    public void SetGyro2x(float value)
    {
        gyro2x = Mathf.Clamp(value, 1, 400);
        SaveSettings();
    }

    public void SetGyro3x(float value)
    {
        gyro3x = Mathf.Clamp(value, 1, 400);
        SaveSettings();
    }

    public void SetGyro4x(float value)
    {
        gyro4x = Mathf.Clamp(value, 1, 400);
        SaveSettings();
    }

    public void SetGyro6x(float value)
    {
        gyro6x = Mathf.Clamp(value, 1, 400);
        SaveSettings();
    }

    public void SetGyro8x(float value)
    {
        gyro8x = Mathf.Clamp(value, 1, 400);
        SaveSettings();
    }

    public void SetCameraSensitivity(string scope, float value)
    {
        value = Mathf.Clamp(value, 1, 300);

        switch (scope)
        {
            case "TPP": tppNoScope = value; break;
            case "FPP": fppNoScope = value; break;
            case "RedDot": redDot = value; break;
            case "2x": scope2x = value; break;
            case "3x": scope3x = value; break;
            case "4x": scope4x = value; break;
            case "6x": scope6x = value; break;
            case "8x": scope8x = value; break;
        }

        SaveSettings();
    }

    public void SetADSSensitivity(string scope, float value)
    {
        value = Mathf.Clamp(value, 1, 300);

        switch (scope)
        {
            case "NoScope": adsNoScope = value; break;
            case "RedDot": adsRedDot = value; break;
            case "2x": ads2x = value; break;
            case "3x": ads3x = value; break;
            case "4x": ads4x = value; break;
            case "6x": ads6x = value; break;
            case "8x": ads8x = value; break;
        }

        SaveSettings();
    }

    public float GetGyroSensitivity(string scope)
    {
        switch (scope)
        {
            case "RedDot": return gyroRedDot;
            case "2x": return gyro2x;
            case "3x": return gyro3x;
            case "4x": return gyro4x;
            case "6x": return gyro6x;
            case "8x": return gyro8x;
            default: return gyroNoScope;
        }
    }

    public void ApplyGyroscope()
    {
        bool active = gyroscopeEnabled &&
                      gyroscopeMode != GyroscopeMode.Off;

        if (SystemInfo.supportsGyroscope && active)
            Input.gyro.enabled = true;
        else if (SystemInfo.supportsGyroscope)
            Input.gyro.enabled = false;
    }

    public Vector2 GetGyroscopeInput()
    {
        if (!SystemInfo.supportsGyroscope ||
            !Input.gyro.enabled ||
            !gyroscopeEnabled)
            return Vector2.zero;

        Vector3 rotation = Input.gyro.rotationRateUnbiased;

        return new Vector2(rotation.y, -rotation.x);
    }

    public bool ShouldUseGyroscope(bool isAiming)
    {
        if (!gyroscopeEnabled)
            return false;

        switch (gyroscopeMode)
        {
            case GyroscopeMode.AlwaysOn:
                return true;

            case GyroscopeMode.ScopeOn:
                return isAiming;

            default:
                return false;
        }
    }

    public void ResetAllSettings()
    {
        tppNoScope = 120;
        fppNoScope = 110;
        redDot = 55;
        scope2x = 45;
        scope3x = 35;
        scope4x = 25;
        scope6x = 15;
        scope8x = 10;

        adsNoScope = 100;
        adsRedDot = 50;
        ads2x = 40;
        ads3x = 30;
        ads4x = 22;
        ads6x = 12;
        ads8x = 8;

        gyroNoScope = 300;
        gyroRedDot = 300;
        gyro2x = 280;
        gyro3x = 240;
        gyro4x = 200;
        gyro6x = 100;
        gyro8x = 70;

        gyroscopeEnabled = true;
        gyroscopeMode = GyroscopeMode.ScopeOn;

        scopeSwitchSpeed = 100;
        scopeOpenSpeed = 100;

        SaveSettings();
        ApplyGyroscope();
        UpdateUI();
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetInt("CM_GyroEnabled", gyroscopeEnabled ? 1 : 0);
        PlayerPrefs.SetInt("CM_GyroMode", (int)gyroscopeMode);

        SaveFloat("TPP", tppNoScope);
        SaveFloat("FPP", fppNoScope);
        SaveFloat("RedDot", redDot);
        SaveFloat("2x", scope2x);
        SaveFloat("3x", scope3x);
        SaveFloat("4x", scope4x);
        SaveFloat("6x", scope6x);
        SaveFloat("8x", scope8x);

        SaveFloat("ADS_NoScope", adsNoScope);
        SaveFloat("ADS_RedDot", adsRedDot);
        SaveFloat("ADS_2x", ads2x);
        SaveFloat("ADS_3x", ads3x);
        SaveFloat("ADS_4x", ads4x);
        SaveFloat("ADS_6x", ads6x);
        SaveFloat("ADS_8x", ads8x);

        SaveFloat("GYRO_NoScope", gyroNoScope);
        SaveFloat("GYRO_RedDot", gyroRedDot);
        SaveFloat("GYRO_2x", gyro2x);
        SaveFloat("GYRO_3x", gyro3x);
        SaveFloat("GYRO_4x", gyro4x);
        SaveFloat("GYRO_6x", gyro6x);
        SaveFloat("GYRO_8x", gyro8x);

        SaveFloat("Free_TPP", tppFreeLook);
        SaveFloat("Free_FPP", fppFreeLook);
        SaveFloat("Free_Parachute", parachuteFreeLook);

        SaveFloat("ScopeSwitch", scopeSwitchSpeed);
        SaveFloat("ScopeOpen", scopeOpenSpeed);

        PlayerPrefs.SetInt("CM_AimAssist", aimAssist ? 1 : 0);
        PlayerPrefs.SetInt("CM_QuickScope", quickScopeSwitch ? 1 : 0);
        PlayerPrefs.SetInt("CM_PeekFire", peekAndFire ? 1 : 0);
        PlayerPrefs.SetInt("CM_HoldAim", holdToAim ? 1 : 0);
        PlayerPrefs.SetInt("CM_LeftFire", leftFireButton ? 1 : 0);

        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        gyroscopeEnabled =
            PlayerPrefs.GetInt("CM_GyroEnabled", 1) == 1;

        gyroscopeMode = (GyroscopeMode)Mathf.Clamp(
            PlayerPrefs.GetInt("CM_GyroMode", 1), 0, 2
        );

        tppNoScope = LoadFloat("TPP", 120);
        fppNoScope = LoadFloat("FPP", 110);
        redDot = LoadFloat("RedDot", 55);
        scope2x = LoadFloat("2x", 45);
        scope3x = LoadFloat("3x", 35);
        scope4x = LoadFloat("4x", 25);
        scope6x = LoadFloat("6x", 15);
        scope8x = LoadFloat("8x", 10);

        adsNoScope = LoadFloat("ADS_NoScope", 100);
        adsRedDot = LoadFloat("ADS_RedDot", 50);
        ads2x = LoadFloat("ADS_2x", 40);
        ads3x = LoadFloat("ADS_3x", 30);
        ads4x = LoadFloat("ADS_4x", 22);
        ads6x = LoadFloat("ADS_6x", 12);
        ads8x = LoadFloat("ADS_8x", 8);

        gyroNoScope = LoadFloat("GYRO_NoScope", 300);
        gyroRedDot = LoadFloat("GYRO_RedDot", 300);
        gyro2x = LoadFloat("GYRO_2x", 280);
        gyro3x = LoadFloat("GYRO_3x", 240);
        gyro4x = LoadFloat("GYRO_4x", 200);
        gyro6x = LoadFloat("GYRO_6x", 100);
        gyro8x = LoadFloat("GYRO_8x", 70);

        tppFreeLook = LoadFloat("Free_TPP", 120);
        fppFreeLook = LoadFloat("Free_FPP", 100);
        parachuteFreeLook = LoadFloat("Free_Parachute", 120);

        scopeSwitchSpeed = LoadFloat("ScopeSwitch", 100);
        scopeOpenSpeed = LoadFloat("ScopeOpen", 100);

        aimAssist = PlayerPrefs.GetInt("CM_AimAssist", 1) == 1;
        quickScopeSwitch = PlayerPrefs.GetInt("CM_QuickScope", 1) == 1;
        peekAndFire = PlayerPrefs.GetInt("CM_PeekFire", 1) == 1;
        holdToAim = PlayerPrefs.GetInt("CM_HoldAim", 0) == 1;
        leftFireButton = PlayerPrefs.GetInt("CM_LeftFire", 1) == 1;
    }

    private void SaveFloat(string key, float value)
    {
        PlayerPrefs.SetFloat("CM_" + key, value);
    }

    private float LoadFloat(string key, float defaultValue)
    {
        return PlayerPrefs.GetFloat("CM_" + key, defaultValue);
    }

    private void UpdateUI()
    {
        if (gyroToggle != null)
            gyroToggle.isOn = gyroscopeEnabled;

        if (gyroModeDropdown != null)
            gyroModeDropdown.SetValueWithoutNotify((int)gyroscopeMode);

        SetSlider(gyroRedDotSlider, gyroRedDot);
        SetSlider(gyro2xSlider, gyro2x);
        SetSlider(gyro3xSlider, gyro3x);
        SetSlider(gyro4xSlider, gyro4x);
        SetSlider(gyro6xSlider, gyro6x);
        SetSlider(gyro8xSlider, gyro8x);
    }

    private void SetSlider(Slider slider, float value)
    {
        if (slider != null)
            slider.SetValueWithoutNotify(value);
    }
}
