
using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginManager : MonoBehaviour
{
    [Header("Login UI")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public Button loginButton;
    public TMP_Text messageText;

    [Header("API Settings")]
    public string apiUrl = "http://localhost:5000";

    [Header("Scene Settings")]
    public string gameSceneName = "GameScene";

    private bool isLoggingIn = false;

    [Serializable]
    private class LoginRequest
    {
        public string username;
        public string password;
    }

    [Serializable]
    private class LoginResponse
    {
        public string tokenType;
        public string accessToken;
        public string refreshToken;
        public int expiresIn;
    }

    [Serializable]
    private class UserResponse
    {
        public string username;
    }

    private void Start()
    {
        if (usernameInput == null ||
            passwordInput == null ||
            loginButton == null ||
            messageText == null)
        {
            Debug.LogError(
                "LoginManager: Chưa gán đầy đủ UI trong Inspector."
            );
            enabled = false;
            return;
        }

        messageText.text = "";

        passwordInput.contentType =
            TMP_InputField.ContentType.Password;

        passwordInput.ForceLabelUpdate();

        loginButton.onClick.AddListener(OnLoginClicked);

        Debug.Log(
            "LoginManager đã khởi tạo. API: " + apiUrl
        );
    }

    private void OnLoginClicked()
    {
        if (isLoggingIn)
            return;

        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrWhiteSpace(username))
        {
            ShowMessage("Vui lòng nhập tên người chơi!");
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowMessage("Vui lòng nhập mật khẩu!");
            return;
        }

        StartCoroutine(LoginCoroutine(username, password));
    }

    private IEnumerator LoginCoroutine(
        string username,
        string password)
    {
        isLoggingIn = true;
        loginButton.interactable = false;

        ShowMessage("Đang đăng nhập...");

        string baseUrl = apiUrl.Trim().TrimEnd('/');
        string loginUrl = baseUrl + "/api/auth/login";

        LoginRequest loginData = new LoginRequest
        {
            username = username,
            password = password
        };

        string json = JsonUtility.ToJson(loginData);

        using (UnityWebRequest request =
            new UnityWebRequest(loginUrl, "POST"))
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

            Debug.Log("Đang gửi yêu cầu đến: " + loginUrl);

            yield return request.SendWebRequest();

            Debug.Log(
                "Login HTTP Status: " + request.responseCode
            );

            if (request.result !=
                UnityWebRequest.Result.Success)
            {
                HandleLoginError(request);
                FinishLogin();
                yield break;
            }

            LoginResponse response;

            try
            {
                response =
                    JsonUtility.FromJson<LoginResponse>(
                        request.downloadHandler.text
                    );
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "Lỗi đọc phản hồi đăng nhập: " + ex.Message
                );

                ShowMessage("Dữ liệu trả về không hợp lệ.");
                FinishLogin();
                yield break;
            }

            if (response == null ||
                string.IsNullOrWhiteSpace(response.accessToken))
            {
                ShowMessage("API không trả về Access Token.");

                Debug.LogError(
                    "Phản hồi đăng nhập thiếu accessToken."
                );

                FinishLogin();
                yield break;
            }

            ShowMessage("Đang xác thực tài khoản...");

            yield return StartCoroutine(
                VerifyUserCoroutine(
                    baseUrl,
                    username,
                    response.accessToken
                )
            );
        }
    }

    private IEnumerator VerifyUserCoroutine(
        string baseUrl,
        string username,
        string token)
    {
        string verifyUrl = baseUrl + "/api/auth/me";

        using (UnityWebRequest verify =
            UnityWebRequest.Get(verifyUrl))
        {
            verify.SetRequestHeader(
                "Authorization",
                "Bearer " + token
            );

            verify.timeout = 15;

            yield return verify.SendWebRequest();

            Debug.Log(
                "Verify HTTP Status: " + verify.responseCode
            );

            if (verify.result !=
                UnityWebRequest.Result.Success)
            {
                if (verify.responseCode == 401)
                {
                    ShowMessage(
                        "Phiên đăng nhập không hợp lệ."
                    );
                }
                else if (verify.responseCode == 404)
                {
                    ShowMessage(
                        "Không tìm thấy API /api/auth/me."
                    );
                }
                else
                {
                    ShowMessage(
                        "Không thể xác thực tài khoản."
                    );
                }

                Debug.LogError(
                    "Verify Error: " + verify.error
                );

                FinishLogin();
                yield break;
            }

            UserResponse user;

            try
            {
                user = JsonUtility.FromJson<UserResponse>(
                    verify.downloadHandler.text
                );
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "Lỗi đọc thông tin user: " + ex.Message
                );

                ShowMessage(
                    "Không đọc được thông tin người chơi."
                );

                FinishLogin();
                yield break;
            }

            if (user == null ||
                string.IsNullOrWhiteSpace(user.username))
            {
                ShowMessage(
                    "API chưa trả về tên người chơi."
                );

                FinishLogin();
                yield break;
            }

            if (!string.Equals(
                user.username,
                username,
                StringComparison.OrdinalIgnoreCase))
            {
                ShowMessage(
                    "Thông tin tài khoản không khớp."
                );

                FinishLogin();
                yield break;
            }

            // Đăng nhập thành công
            GameSession.AccessToken = token;
            GameSession.Username = user.username;

            Debug.Log(
                "Đăng nhập thành công: " + user.username
            );

            ShowMessage("Đăng nhập thành công!");

            FinishLogin();

            // Kiểm tra Scene trước khi chuyển
            if (Application.CanStreamedLevelBeLoaded(
                gameSceneName))
            {
                SceneManager.LoadScene(gameSceneName);
            }
            else
            {
                ShowMessage(
                    "Không tìm thấy Scene: " + gameSceneName
                );

                Debug.LogError(
                    "Hãy thêm " + gameSceneName +
                    " vào Build Profiles > Scene List."
                );
            }
        }
    }

    private void HandleLoginError(
        UnityWebRequest request)
    {
        long status = request.responseCode;

        Debug.LogError(
            "Login Error | HTTP: " + status +
            " | Error: " + request.error
        );

        if (request.result ==
            UnityWebRequest.Result.ConnectionError)
        {
            ShowMessage(
                "Không kết nối được máy chủ. " +
                "Hãy kiểm tra API."
            );
        }
        else if (status == 400 || status == 401)
        {
            ShowMessage(
                "Sai tài khoản hoặc mật khẩu!"
            );
        }
        else if (status == 404)
        {
            ShowMessage(
                "Không tìm thấy API đăng nhập."
            );
        }
        else if (status == 403)
        {
            ShowMessage(
                "Tài khoản không có quyền truy cập."
            );
        }
        else if (status >= 500)
        {
            ShowMessage(
                "Máy chủ đang gặp lỗi."
            );
        }
        else
        {
            ShowMessage(
                "Đăng nhập thất bại. HTTP: " + status
            );
        }
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }

    private void FinishLogin()
    {
        isLoggingIn = false;

        if (loginButton != null)
            loginButton.interactable = true;
    }

    private void OnDestroy()
    {
        if (loginButton != null)
        {
            loginButton.onClick.RemoveListener(
                OnLoginClicked
            );
        }
    }
}
