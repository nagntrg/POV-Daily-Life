
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Pause UI")]
    public GameObject pausePanel;
    public Button pauseButton;
    public Button resumeButton;
    public Button quitButton;

    [Header("Player Controls")]
    public FPSMovement fpsMovement;
    public FirstPersonLook firstPersonLook;

    [Header("Finish Screen")]
    public GameObject finishPanel;

    [Header("Pause Audio")]
    public AudioSource pauseAudioSource;
    public AudioClip pauseSound;

    // Bat neu muon nhac Pause lap lai lien tuc
    public bool loopPauseSound = true;

    [Header("Background Audio")]
    public AudioSource backgroundAudio;

    private bool isPaused = false;
    private bool backgroundWasPlaying = false;

    public static bool IsPaused { get; private set; }

    // ===================================
    // KHOI TAO
    // ===================================

    void Start()
    {
        isPaused = false;
        IsPaused = false;

        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseAudioSource != null)
        {
            pauseAudioSource.Stop();
            pauseAudioSource.playOnAwake = false;
            pauseAudioSource.spatialBlend = 0f;
            pauseAudioSource.ignoreListenerPause = true;
        }

        // Tu dong gan su kien cho cac nut
        if (pauseButton != null)
            pauseButton.onClick.AddListener(TogglePause);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    // ===================================
    // NHAN PHIM ESC
    // ===================================

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    // ===================================
    // BAT / TAT PAUSE
    // ===================================

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
            return;
        }

        // Khong mo Pause khi game da ket thuc
        if (finishPanel != null &&
            finishPanel.activeInHierarchy)
        {
            return;
        }

        PauseGame();
    }

    // ===================================
    // TAM DUNG GAME
    // ===================================

    public void PauseGame()
    {
        if (isPaused)
            return;

        if (finishPanel != null &&
            finishPanel.activeInHierarchy)
            return;

        if (pausePanel == null)
        {
            Debug.LogWarning(
                "PauseMenu: Chua gan PausePanel!"
            );
            return;
        }

        isPaused = true;
        IsPaused = true;

        // Hien giao dien Pause
        pausePanel.SetActive(true);

        // Tam dung thoi gian game
        Time.timeScale = 0f;

        // Tat dieu khien nhan vat
        if (fpsMovement != null)
            fpsMovement.enabled = false;

        if (firstPersonLook != null)
            firstPersonLook.enabled = false;

        // Mo khoa chuot
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pauseButton != null)
            pauseButton.interactable = false;

        // Dung nhac nen game
        backgroundWasPlaying = false;

        if (backgroundAudio != null &&
            backgroundAudio != pauseAudioSource)
        {
            backgroundWasPlaying = backgroundAudio.isPlaying;

            if (backgroundWasPlaying)
                backgroundAudio.Pause();
        }

        // Phat nhac Pause
        PlayPauseSound();

        Debug.Log("GAME DA TAM DUNG!");
    }

    // ===================================
    // PHAT AM THANH PAUSE
    // ===================================

    void PlayPauseSound()
    {
        if (pauseAudioSource == null ||
            pauseSound == null)
            return;

        // Dung am thanh cu neu co
        pauseAudioSource.Stop();

        // Gan file am thanh Pause
        pauseAudioSource.clip = pauseSound;

        // Lap lai neu duoc bat
        pauseAudioSource.loop = loopPauseSound;

        pauseAudioSource.volume = 1f;

        // Phat am thanh
        pauseAudioSource.Play();
    }

    // ===================================
    // DUNG AM THANH PAUSE
    // ===================================

    void StopPauseSound()
    {
        if (pauseAudioSource == null)
            return;

        // Dung nhac ngay lap tuc
        pauseAudioSource.Stop();

        pauseAudioSource.loop = false;
    }

    // ===================================
    // TIEP TUC CHOI
    // ===================================

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        // Tat nhac Pause truoc
        StopPauseSound();

        isPaused = false;
        IsPaused = false;

        // Dong PausePanel
        if (pausePanel != null)
            pausePanel.SetActive(false);

        // Tiep tuc thoi gian game
        Time.timeScale = 1f;

        // Bat lai dieu khien nhan vat
        if (fpsMovement != null)
            fpsMovement.enabled = true;

        if (firstPersonLook != null)
            firstPersonLook.enabled = true;

        // Khoa va an chuot
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (pauseButton != null)
            pauseButton.interactable = true;

        // Tiep tuc nhac nen game
        if (backgroundAudio != null &&
            backgroundWasPlaying)
        {
            backgroundAudio.UnPause();
        }

        backgroundWasPlaying = false;

        Debug.Log("DA TIEP TUC CHOI GAME!");
    }

    // ===================================
    // THOAT GAME
    // ===================================

    public void QuitGame()
    {
        // Dung nhac Pause
        StopPauseSound();

        isPaused = false;
        IsPaused = false;

        // Khoi phuc thoi gian
        Time.timeScale = 1f;

        Debug.Log("DANG THOAT GAME...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ===================================
    // DON DEP KHI THOAT
    // ===================================

    void OnDestroy()
    {
        // Go su kien Button
        if (pauseButton != null)
            pauseButton.onClick.RemoveListener(TogglePause);

        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(ResumeGame);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);

        // Dung nhac
        StopPauseSound();

        // Khoi phuc thoi gian neu dang Pause
        if (isPaused)
        {
            Time.timeScale = 1f;

            if (backgroundAudio != null &&
                backgroundWasPlaying)
                backgroundAudio.UnPause();
        }

        isPaused = false;
        IsPaused = false;
    }
}
