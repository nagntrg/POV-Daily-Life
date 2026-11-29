
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    // Chuyển sang màn hình đăng ký
    public void OpenRegisterScene()
    {
        SceneManager.LoadScene("RegisterScene");
    }

    // Quay về màn hình đăng nhập
    public void OpenLoginScene()
    {
        SceneManager.LoadScene("LoginScene");
    }
}
