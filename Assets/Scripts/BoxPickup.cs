
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class BoxPickup : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public float pickupDistance = 2.5f;

    [Header("Vi tri tra hop cho ong Hai")]
    public Transform boxReturnPoint;

    [Header("UI")]
    public TMP_Text hintText;

    public bool HasBox { get; private set; }
    public bool IsDelivered { get; private set; }

    private Renderer[] boxRenderers;
    private Collider[] boxColliders;
    private bool[] originalRendererStates;

    void Start()
    {
        HasBox = false;
        IsDelivered = false;

        boxRenderers = GetComponentsInChildren<Renderer>(true);
        boxColliders = GetComponentsInChildren<Collider>(true);

        originalRendererStates = new bool[boxRenderers.Length];

        for (int i = 0; i < boxRenderers.Length; i++)
        {
            originalRendererStates[i] = boxRenderers[i].enabled;
        }

        if (hintText != null)
            hintText.text = "";
    }

    void Update()
    {
        if (HasBox || IsDelivered || player == null)
            return;

        float distance = FlatDistance(
            player.position,
            transform.position
        );

        bool isNear = distance <= pickupDistance;

        if (hintText != null)
        {
            hintText.text = isNear
                ? "Nhấn E để nhặt hộp gỗ"
                : "";
        }

        if (isNear &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            PickUpBox();
        }
    }

    // NHAN E DE NHAT HOP
    void PickUpBox()
    {
        HasBox = true;

        // An hop go khoi bai bien
        foreach (Renderer r in boxRenderers)
        {
            if (r != null)
                r.enabled = false;
        }

        // Tat Collider khi mang hop
        foreach (Collider c in boxColliders)
        {
            if (c != null)
                c.enabled = false;
        }

        if (hintText != null)
            hintText.text = "";

        Debug.Log("Da nhat hop go! Hay mang ve ong Hai.");
    }

    // DUOC GOI KHI NHAN R GAN ONG HAI
    public void DeliverToOngHai()
    {
        if (!HasBox || IsDelivered)
            return;

        if (boxReturnPoint == null)
        {
            Debug.LogError(
                "Chua gan BoxReturnPoint cho HopGoOngHai!"
            );
            return;
        }

        // Chuyen hop ve vi tri canh ong Hai
        transform.position = boxReturnPoint.position;

        // Hien lai mo hinh hop go
        for (int i = 0; i < boxRenderers.Length; i++)
        {
            if (boxRenderers[i] != null)
            {
                boxRenderers[i].enabled =
                    originalRendererStates[i];
            }
        }

        // Can chinh day hop nam tren mat cat
        float lowestY = float.PositiveInfinity;

        foreach (Renderer r in boxRenderers)
        {
            if (r != null && r.enabled &&
                r.gameObject.activeInHierarchy)
            {
                lowestY = Mathf.Min(
                    lowestY, r.bounds.min.y
                );
            }
        }

        if (!float.IsPositiveInfinity(lowestY))
        {
            float adjustment =
                boxReturnPoint.position.y - lowestY;

            transform.position +=
                Vector3.up * adjustment;
        }

        // Giu Collider tat de hop khong chan duong
        HasBox = false;
        IsDelivered = true;

        if (hintText != null)
            hintText.text = "";

        Debug.Log(
            "Da tra hop go! Hop da xuat hien duoi chan ong Hai."
        );
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;

        return Vector3.Distance(a, b);
    }
}
