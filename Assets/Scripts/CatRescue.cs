
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CatRescue : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Cat Wandering")]
    public Transform[] waypoints;
    public float wanderSpeed = 0.8f;

    [Header("Cat Following")]
    public float followSpeed = 1.5f;
    public float runSpeed = 2.5f;
    public float followDistance = 1.5f;
    public float runDistance = 5f;

    [Header("Interaction")]
    public float catchDistance = 3f;

    [Header("Return Location")]
    public Transform returnPoint;

    [Header("Animation")]
    public Animator catAnimator;

    [Header("UI")]
    public TMP_Text hintText;
    public TMP_Text questText;

    private enum CatState
    {
        Wandering,
        Following,
        Returning,
        Delivered
    }

    private CatState state = CatState.Wandering;
    private int currentPoint = 0;

    public bool IsFollowing =>
        state == CatState.Following;

    public bool IsDelivered =>
        state == CatState.Returning ||
        state == CatState.Delivered;

    void Start()
    {
        if (catAnimator == null)
            catAnimator = GetComponentInChildren<Animator>();

        if (player == null || returnPoint == null ||
            catAnimator == null)
        {
            Debug.LogError(
                "CatRescue: Thiếu Player, ReturnPoint hoặc Animator!"
            );

            enabled = false;
            return;
        }

        catAnimator.applyRootMotion = false;
        catAnimator.SetBool("IsRunning", false);

        if (hintText != null)
            hintText.text = "";

        if (questText != null)
            questText.text = "Tìm mèo Mướp trên bãi biển";
    }

    void Update()
    {
        switch (state)
        {
            case CatState.Wandering:
                Wander();
                CheckCatch();
                break;

            case CatState.Following:
                FollowPlayer();
                break;

            case CatState.Returning:
                ReturnToOwner();
                break;

            case CatState.Delivered:
                SetAnimation(false, false);
                break;
        }
    }

    void Wander()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            SetAnimation(false, false);
            return;
        }

        Transform target = waypoints[currentPoint];

        if (target == null)
        {
            NextWaypoint();
            return;
        }

        if (FlatDistance(transform.position,
                         target.position) <= 0.3f)
        {
            NextWaypoint();
            return;
        }

        MoveTo(target.position, wanderSpeed);
        SetAnimation(true, false);
    }

    void NextWaypoint()
    {
        currentPoint =
            (currentPoint + 1) % waypoints.Length;
    }

    void CheckCatch()
    {
        float distance = FlatDistance(
            transform.position,
            player.position
        );

        bool isNear = distance <= catchDistance;

        if (hintText != null)
        {
            hintText.text = isNear
                ? "Nhấn E để bắt mèo Mướp"
                : "";
        }

        if (isNear &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            state = CatState.Following;

            if (hintText != null)
                hintText.text = "";

            if (questText != null)
                questText.text =
                    "Đưa mèo Mướp về cho ông Hải";

            Debug.Log("Đã bắt được Mướp!");
        }
    }

    void FollowPlayer()
    {
        float distance = FlatDistance(
            transform.position,
            player.position
        );

        if (distance <= followDistance)
        {
            SetAnimation(false, false);
            return;
        }

        bool running = distance > runDistance;

        float speed = running
            ? runSpeed
            : followSpeed;

        MoveTo(player.position, speed);
        SetAnimation(true, running);
    }

    // Gọi khi nhấn R để giao mèo cho ông Hải
    public void DeliverToOngHai()
    {
        if (state != CatState.Following)
            return;

        state = CatState.Returning;

        if (hintText != null)
            hintText.text = "";

        if (questText != null)
            questText.text = "Đã đưa Mướp về cho ông Hải";

        Debug.Log("Đã giao Mướp cho ông Hải!");
    }

    // Mèo tự đi đến điểm đứng cạnh ông Hải
    void ReturnToOwner()
    {
        float distance = FlatDistance(
            transform.position,
            returnPoint.position
        );

        if (distance <= 0.3f)
        {
            state = CatState.Delivered;
            SetAnimation(false, false);
            return;
        }

        MoveTo(returnPoint.position, followSpeed);
        SetAnimation(true, false);
    }

    void MoveTo(Vector3 destination, float speed)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion rotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            rotation,
            240f * Time.deltaTime
        );

        float step = Mathf.Min(
            speed * Time.deltaTime,
            direction.magnitude
        );

        transform.position += direction.normalized * step;
    }

    void SetAnimation(bool moving, bool running)
    {
        if (catAnimator == null)
            return;

        catAnimator.SetBool("IsRunning", running);
        catAnimator.speed = moving ? 1f : 0f;
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
