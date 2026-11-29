
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TabNavigation : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;

    private void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.tabKey.wasPressedThisFrame)
            return;

        if (usernameInput.isFocused)
        {
            passwordInput.Select();
            passwordInput.ActivateInputField();
        }
        else if (passwordInput.isFocused)
        {
            usernameInput.Select();
            usernameInput.ActivateInputField();
        }
    }
}
