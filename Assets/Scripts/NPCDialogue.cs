
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("Player")]
    public Camera playerCamera;
    public float interactionDistance = 3f;
    public Transform interactionPoint;

    [Header("NPC Animation")]
    public Animator npcAnimator;

    [Header("UI")]
    public TMP_Text hintText;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Items To Return")]
    public BoxPickup boxPickup;
    public CatRescue catRescue;
    public float catDeliveryDistance = 4.5f;

    [Header("Quest System")]
    public QuestManager questManager;

    [Header("NPC Information")]
    public string npcName = "Ông Hải";

    [TextArea(2, 5)]
    public string message =
        "Chào cháu! Sáng nay ông làm mất " +
        "một chiếc hộp gỗ và bé mèo Mướp. " +
        "Cháu có thể giúp ông tìm lại không?";

    [TextArea(2, 5)]
    public string thankYouMessage =
        "Chiếc hộp gỗ này rất quan trọng với ông, " +
        "Mướp là người bạn thân của ông, " +
        "cảm ơn cháu nhiều lắm.";

    private bool isTalking = false;

    // ==============================
    // KHOI TAO
    // ==============================

    void Start()
    {
        if (npcAnimator == null)
            npcAnimator = GetComponent<Animator>();

        if (playerCamera == null ||
            hintText == null ||
            dialoguePanel == null ||
            dialogueText == null)
        {
            Debug.LogError(
                "NPCDialogue: Chua gan du Camera hoac UI!"
            );

            enabled = false;
            return;
        }

        hintText.text = "";
        dialoguePanel.SetActive(false);

        SetTalkingAnimation(false);
    }

    // ==============================
    // DIEU KHIEN NPC
    // ==============================

    void Update()
    {
        if (Keyboard.current == null)
            return;

        bool pressedE =
            Keyboard.current.eKey.wasPressedThisFrame;

        bool pressedR =
            Keyboard.current.rKey.wasPressedThisFrame;

        Vector3 npcPosition = interactionPoint != null
            ? interactionPoint.position
            : transform.position;

        float distance = FlatDistance(
            playerCamera.transform.position,
            npcPosition
        );

        bool nearNPC = distance <= interactionDistance;

        bool hasBox =
            boxPickup != null && boxPickup.HasBox;

        bool hasCat =
            catRescue != null && catRescue.IsFollowing;

        // Nhan R de tra do cho ong Hai
        if (nearNPC && pressedR && (hasBox || hasCat))
        {
            DeliverItems(npcPosition);
            return;
        }

        // Dang mo hoi thoai
        if (isTalking)
        {
            hintText.text = "Nhấn E để đóng hội thoại";

            if (pressedE)
                CloseDialogue();

            return;
        }

        // Nguoi choi o xa ong Hai
        if (!nearNPC)
        {
            hintText.text = "";
            return;
        }

        // Hien huong dan tuong tac
        if (hasBox || hasCat)
        {
            hintText.text =
                "Nhấn R để trả đồ | E để trò chuyện";
        }
        else
        {
            hintText.text = "Nhấn E để trò chuyện";
        }

        // Nhan E de noi chuyen
        if (pressedE)
        {
            if (BothDelivered())
                ShowDialogue(thankYouMessage);
            else
                ShowDialogue(message);
        }
    }

    // ==============================
    // TRA HOP GO VA MEO
    // ==============================

    void DeliverItems(Vector3 npcPosition)
    {
        bool returnedSomething = false;
        bool returnedBox = false;
        bool returnedCat = false;
        bool catTooFar = false;

        // Tra hop go
        if (boxPickup != null && boxPickup.HasBox)
        {
            boxPickup.DeliverToOngHai();

            if (boxPickup.IsDelivered)
            {
                returnedSomething = true;
                returnedBox = true;

                if (questManager != null)
                    questManager.MarkBoxDelivered();

                Debug.Log(
                    "Nhiem vu 1: Da tra hop go cho ong Hai!"
                );
            }
        }

        // Tra meo Muop
        if (catRescue != null && catRescue.IsFollowing)
        {
            float catDistance = FlatDistance(
                catRescue.transform.position,
                npcPosition
            );

            if (catDistance <= catDeliveryDistance)
            {
                catRescue.DeliverToOngHai();

                if (catRescue.IsDelivered)
                {
                    returnedSomething = true;
                    returnedCat = true;

                    if (questManager != null)
                        questManager.MarkCatDelivered();

                    Debug.Log(
                        "Nhiem vu 2: Da tra Muop cho ong Hai!"
                    );
                }
            }
            else
            {
                catTooFar = true;

                Debug.Log(
                    "Meo Muop chua den gan ong Hai!"
                );
            }
        }

        // Khong tra duoc mon do nao
        if (!returnedSomething)
        {
            if (catTooFar)
            {
                Debug.Log(
                    "Hay cho Muop den gan ong Hai roi nhan R!"
                );
            }

            return;
        }

        // Da hoan thanh ca hai nhiem vu
        if (BothDelivered())
        {
            ShowDialogue(thankYouMessage);
            return;
        }

        // Moi tra hop go
        if (returnedBox)
        {
            ShowDialogue(
                "Cảm ơn cháu đã tìm lại chiếc hộp gỗ! " +
                "Nó rất quan trọng với ông. " +
                "Cháu hãy tìm bé Mướp giúp ông nhé."
            );
            return;
        }

        // Moi tra meo Muop
        if (returnedCat)
        {
            ShowDialogue(
                "Mướp đã trở về rồi! Cảm ơn cháu nhiều lắm. " +
                "Ông vẫn còn đang tìm chiếc hộp gỗ."
            );
        }
    }

    // ==============================
    // KIEM TRA NHIEM VU
    // ==============================

    bool BothDelivered()
    {
        return boxPickup != null &&
               boxPickup.IsDelivered &&
               catRescue != null &&
               catRescue.IsDelivered;
    }

    // ==============================
    // MO HOI THOAI
    // ==============================

    void ShowDialogue(string content)
    {
        isTalking = true;

        dialoguePanel.SetActive(true);

        dialogueText.text =
            npcName + ": " + content;

        hintText.text =
            "Nhấn E để đóng hội thoại";

        SetTalkingAnimation(true);
    }

    // ==============================
    // DONG HOI THOAI
    // ==============================

    void CloseDialogue()
    {
        isTalking = false;

        dialoguePanel.SetActive(false);
        hintText.text = "";

        SetTalkingAnimation(false);

        // Kiem tra da hoan thanh 2 nhiem vu chua
        if (BothDelivered())
        {
            Debug.Log(
                "Da hoan thanh ca 2 nhiem vu!"
            );

            if (questManager != null)
            {
                questManager.ShowFinishIfComplete();
            }
            else
            {
                Debug.LogWarning(
                    "Chua gan QuestManager vao ong Hai!"
                );
            }
        }
    }

    // ==============================
    // ANIMATION NOI CHUYEN
    // ==============================

    void SetTalkingAnimation(bool talking)
    {
        if (npcAnimator != null &&
            npcAnimator.runtimeAnimatorController != null)
        {
            npcAnimator.SetBool("Talking", talking);
        }
    }

    // ==============================
    // TINH KHOANG CACH
    // ==============================

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;

        return Vector3.Distance(a, b);
    }

    // ==============================
    // KHI NPC BI TAT
    // ==============================

    void OnDisable()
    {
        isTalking = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (hintText != null)
            hintText.text = "";

        SetTalkingAnimation(false);
    }
}
