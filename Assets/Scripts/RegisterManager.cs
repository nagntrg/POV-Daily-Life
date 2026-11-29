
using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RegisterManager : MonoBehaviour
{
    [Header("Register UI")]
    public TMP_InputField usernameInput;
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public Button registerButton;
    public TMP_Text messageText;

    [Header("API Settings")]
    public string apiUrl = "http://localhost:5000";

    [Header("Scene Settings")]
    public string loginSceneName = "LoginScene";

    private bool isRegistering = false;

    [Serializable]
    private class RegisterRequest
    {
        public string username;
        public string email;
        public string password;
    }

    private void Start()
    {
        // Kiểm tra các thành phần giao diện
        if (usernameInput == null ||
            emailInput == null ||
            passwordInput == null ||
            registerButton == null ||
            messageText == null)
        {
            Debug.LogError(
                "RegisterManager: Chưa gán đầy đủ UI trong Inspector!"
            );

            enabled = false;
            return;
        }

        messageText.text = "";

        // Cấu hình ô Email
        emailInput.contentType =
            TMP_InputField.ContentType.EmailAddress;

        emailInput.ForceLabelUpdate();

        // Ẩn mật khẩu
        passwordInput.contentType =
            TMP_InputField.ContentType.Password;

        passwordInput.ForceLabelUpdate();

        // Gắn sự kiện tạo tài khoản
        registerButton.onClick.AddListener(OnRegisterClicked);

        Debug.Log("RegisterManager đã khởi tạo.");
    }

    public void OnRegisterClicked()
    {
        if (isRegistering)
            return;

        string username = usernameInput.text.Trim();
        string email = emailInput.text.Trim();
        string password = passwordInput.text;

        // Kiểm tra tên người chơi
        if (string.IsNullOrWhiteSpace(username))
        {
            ShowMessage("Vui lòng nhập tên người chơi!");
            return;
        }

        if (username.Length < 3)
        {
            ShowMessage(
                "Tên người chơi phải có ít nhất 3 ký tự!"
            );
            return;
        }

        // Kiểm tra Email
        if (string.IsNullOrWhiteSpace(email))
        {
            ShowMessage("Vui lòng nhập Email!");
            return;
        }

        if (!Regex.IsMatch(
            email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ShowMessage("Địa chỉ Email không hợp lệ!");
            return;
        }

        // Kiểm tra mật khẩu
        if (string.IsNullOrWhiteSpace(password))
        {
            ShowMessage("Vui lòng nhập mật khẩu!");
            return;
        }

        if (password.Length < 6)
        {
            ShowMessage(
                "Mật khẩu phải có ít nhất 6 ký tự!"
            );
            return;
        }

        // Gửi yêu cầu đăng ký
        StartCoroutine(
            RegisterCoroutine(username, email, password)
        );
    }

    private IEnumerator RegisterCoroutine(
        string username,
        string email,
        string password)
    {
        isRegistering = true;
        registerButton.interactable = false;

        ShowMessage("Đang tạo tài khoản...");

        string url =
            apiUrl.Trim().TrimEnd('/') +
            "/api/auth/register";

        // Tạo dữ liệu gửi đến API
        RegisterRequest data = new RegisterRequest
        {
            username = username,
            email = email,
            password = password
        };

        string json = JsonUtility.ToJson(data);

        using (UnityWebRequest request =
            new UnityWebRequest(url, "POST"))
        {
            byte[] body = Encoding.UTF8.GetBytes(json);

            request.uploadHandler =
                new UploadHandlerRaw(body);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            request.timeout = 15;

            Debug.Log("Đang gửi đăng ký đến: " + url);

            // Không ghi mật khẩu vào Console
            Debug.Log("Username: " + username);
            Debug.Log("Email: " + email);

            yield return request.SendWebRequest();

            Debug.Log(
                "Register HTTP Status: " +
                request.responseCode
            );

            // Xử lý lỗi
            if (request.result !=
                UnityWebRequest.Result.Success)
            {
                HandleRegisterError(request);
                FinishRegister();
                yield break;
            }

            // Đăng ký thành công
            Debug.Log(
                "Đăng ký thành công: " + username
            );

            ShowMessage("Tạo tài khoản thành công!");

            FinishRegister();

            // Chuyển về màn hình đăng nhập
            if (Application.CanStreamedLevelBeLoaded(
                loginSceneName))
            {
                SceneManager.LoadScene(loginSceneName);
            }
            else
            {
                ShowMessage(
                    "Đăng ký thành công nhưng không tìm thấy LoginScene."
                );

                Debug.LogError(
                    "Hãy thêm LoginScene vào Build Profiles."
                );
            }
        }
    }

    private void HandleRegisterError(
        UnityWebRequest request)
    {
        long status = request.responseCode;

        string responseText =
            request.downloadHandler != null
            ? request.downloadHandler.text
            : "";

        Debug.LogError(
            "Register Error | HTTP: " + status +
            " | Error: " + request.error +
            " | Response: " + responseText
        );

        if (request.result ==
            UnityWebRequest.Result.ConnectionError)
        {
            ShowMessage(
                "Không kết nối được máy chủ. Kiểm tra API!"
            );
        }
        else if (status == 400)
        {
            if (responseText.Contains("DuplicateUserName"))
            {
                ShowMessage("Tên người chơi đã tồn tại!");
            }
            else if (responseText.Contains("DuplicateEmail"))
            {
                ShowMessage("Email đã được sử dụng!");
            }
            else if (responseText.Contains("Password"))
            {
                ShowMessage(
                    "Mật khẩu không đạt yêu cầu của hệ thống!"
                );
            }
            else if (responseText.Contains("Email"))
            {
                ShowMessage("Email không hợp lệ!");
            }
            else
            {
                ShowMessage(
                    "Thông tin đăng ký không hợp lệ. Kiểm tra Console!"
                );
            }
        }
        else if (status == 409)
        {
            ShowMessage(
                "Tên người chơi hoặc Email đã tồn tại!"
            );
        }
        else if (status == 404)
        {
            ShowMessage(
                "Không tìm thấy API đăng ký!"
            );
        }
        else if (status >= 500)
        {
            ShowMessage(
                "Máy chủ đang gặp lỗi. Vui lòng thử lại!"
            );
        }
        else
        {
            ShowMessage(
                "Đăng ký thất bại. HTTP: " + status
            );
        }
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }
    }

    private void FinishRegister()
    {
        isRegistering = false;

        if (registerButton != null)
        {
            registerButton.interactable = true;
        }
    }

    private void OnDestroy()
    {
        if (registerButton != null)
        {
            registerButton.onClick.RemoveListener(
                OnRegisterClicked
            );
        }
    }
}
