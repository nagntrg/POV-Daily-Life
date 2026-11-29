
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CatSound : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Cat Audio")]
    public AudioClip meowSound;
    public AudioSource audioSource;

    [Header("Distance Settings")]
    public float soundDistance = 3f;
    public float resetDistance = 4.5f;

    private bool playerWasNear = false;
    private bool wasPaused = false;
    private bool resumeAudio = false;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = 1f;
            audioSource.Stop();
        }

        if (player == null || meowSound == null)
        {
            Debug.LogWarning(
                "CatSound: Chua gan Player hoac MeowSound!"
            );
        }
    }

    void Update()
    {
        if (player == null ||
            audioSource == null ||
            meowSound == null)
            return;

        // Tam dung tieng meo khi Pause Menu mo
        if (PauseMenu.IsPaused)
        {
            if (!wasPaused)
            {
                resumeAudio = audioSource.isPlaying;

                if (resumeAudio)
                    audioSource.Pause();

                wasPaused = true;
            }

            return;
        }

        // Tiep tuc am thanh khi dong Pause Menu
        if (wasPaused)
        {
            if (resumeAudio)
                audioSource.UnPause();

            resumeAudio = false;
            wasPaused = false;
        }

        // Tinh khoang cach theo mat phang
        Vector3 catPosition = transform.position;
        Vector3 playerPosition = player.position;

        catPosition.y = 0f;
        playerPosition.y = 0f;

        float distance = Vector3.Distance(
            catPosition,
            playerPosition
        );

        // Nguoi choi lan dau den gan meo
        if (!playerWasNear && distance <= soundDistance)
        {
            playerWasNear = true;

            audioSource.clip = meowSound;
            audioSource.Play();

            Debug.Log("Meo Muop: Meow!");
        }

        // Di ra xa de cho phep meo keu lan sau
        if (playerWasNear && distance >= resetDistance)
        {
            playerWasNear = false;
        }
    }
}
