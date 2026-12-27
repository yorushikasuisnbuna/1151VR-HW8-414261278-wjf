using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClearDirector : MonoBehaviour
{
    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        bool tap = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);
#else
        bool tap = Input.GetMouseButtonDown(0);
#endif
        if (tap) SceneManager.LoadScene("SampleScene");   // 點一下回到遊戲場景
    }
}