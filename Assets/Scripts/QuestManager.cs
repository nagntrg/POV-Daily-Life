
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class QuestManager : MonoBehaviour
{
    [Header("Quest UI")]
    public TMP_Text questText;
    public GameObject finishPanel;

    [Header("Player Controls")]
    public FPSMovement fpsMovement;
    public FirstPersonLook firstPersonLook;

    [Header("Finish Buttons")]
    public Button restartButton;
    public Button quitButton;

    private bool boxDelivered = false;
    private bool catDelivered = false;
    private bool gameFinished = false;

    // =====================================
    // KHOI TAO GAME
    // =====================================

    void Start()
    {
        // Khoi phuc thoi gian
        Time.timeScale = 1f;

        // Khoi phuc dieu khien
        if (fpsMovement != null)
            fpsMovement.enabled = true;

        if (firstPersonLook != null)
            firstPersonLook.enabled = true;

        // Reset trang thai nhiem vu
        boxDelivered = false;
        catDelivered = false;
        gameFinished = false;

        // An man hinh ket thuc
        if (finishPanel != null)
            finishPanel.SetActive(false);

        // Khoa chuot de choi game
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Tu dong tim nut trong FinishPanel
        if (finishPanel != null)
        {
            if (restartButton == null)
            {
                Transform restart = finishPanel.transform
                    .Find("RestartButton");

                if (restart != null)
                    restartButton =
                        restart.GetComponent<Button>();
            }

            if (quitButton == null)
            {
                Transform quit = finishPanel.transform
                    .Find("QuitButton");

                if (quit != null)
                    quitButton =
                        quit.GetComponent<Button>();
            }
        }

        // Tu dong gan su kien cho cac nut
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        UpdateQuestUI();

        Debug.Log("Game POV da khoi tao!");
    }

    // =====================================
    // NHIEM VU 1: TRA HOP GO
    // =====================================

    public void MarkBoxDelivered()
    {
        if (boxDelivered || gameFinished)
            return;

        boxDelivered = true;

        UpdateQuestUI();

        Debug.Log(
            "Hoan thanh nhiem vu 1: Tra hop go!"
        );
    }

    // =====================================
    // NHIEM VU 2: TRA MEO MUOP
    // =====================================

    public void MarkCatDelivered()
    {
        if (catDelivered || gameFinished)
            return;

        catDelivered = true;

        UpdateQuestUI();

        Debug.Log(
            "Hoan thanh nhiem vu 2: Tra meo Muop!"
        );
    }

    // =====================================
    // CAP NHAT BANG NHIEM VU
    // =====================================

    void UpdateQuestUI()
    {
        if (questText == null)
            return;

        string boxStatus = boxDelivered
            ? "<color=#67E89B>[X]</color>"
            : "[ ]";

        string catStatus = catDelivered
            ? "<color=#67E89B>[X]</color>"
            : "[ ]";

        int completed =
            (boxDelivered ? 1 : 0) +
            (catDelivered ? 1 : 0);

        questText.text =
            "<b>NHIỆM VỤ CHÍNH</b>\n\n" +
            boxStatus + " Tìm hộp gỗ trả ông Hải\n" +
            catStatus + " Tìm mèo Mướp trả ông Hải\n\n" +
            "Hoàn thành: " + completed + "/2";
    }

    // =====================================
    // HIEN MAN HINH HOAN THANH GAME
    // =====================================

    public void ShowFinishIfComplete()
    {
        if (gameFinished)
            return;

        // Phai hoan thanh du hai nhiem vu
        if (!boxDelivered || !catDelivered)
            return;

        gameFinished = true;

        // Khoa dieu khien nhan vat
        if (fpsMovement != null)
            fpsMovement.enabled = false;

        if (firstPersonLook != null)
            firstPersonLook.enabled = false;

        // Hien man hinh ket thuc
        if (finishPanel != null)
            finishPanel.SetActive(true);

        // Mo khoa chuot de bam nut
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log(
            "CHUC MUNG! BAN DA HOAN THANH GAME!"
        );
    }

    // =====================================
    // CHOI LAI GAME TU DAU
    // =====================================

    public void RestartGame()
    {
        Debug.Log("Dang khoi dong lai GameScene...");

        // Khoi phuc thoi gian game
        Time.timeScale = 1f;

        // An man hinh ket thuc
        if (finishPanel != null)
            finishPanel.SetActive(false);

        // Lay Scene hien tai
        Scene currentScene =
            SceneManager.GetActiveScene();

        // Tai lai Scene tu ban da luu
        SceneManager.LoadScene(
            currentScene.buildIndex
        );
    }

    // =====================================
    // THOAT GAME
    // =====================================

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Debug.Log("Dang thoat game POV...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // =====================================
    // DON DEP
    // =====================================

    void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);
    }
}
