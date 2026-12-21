using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class AimCursor : MonoBehaviour
{
    static int capturedFrame = -1;
    public static bool CanFire => Cursor.lockState == CursorLockMode.Locked && capturedFrame != Time.frameCount;
    void OnEnable()
    {
        if (!Application.isBatchMode) Capture();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Release();
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) Capture();
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused) Release();
    }

    void OnDisable() => Release();

    static void Capture()
    {
        capturedFrame = Time.frameCount;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    static void Release()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
