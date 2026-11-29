using UnityEngine;
using UnityEngine.UI;

// ============================================================
// DarkFadeZone — เดินเข้าไปในท่อตัน ยิ่งลึกจอยิ่งมืด (เดินกลับออกมาก็สว่างขึ้น)
// วัดความลึกจากจุดปากทาง (entrance) ไปทางทิศ direction
// ============================================================
public class DarkFadeZone : MonoBehaviour
{
    [Tooltip("ปากทางเข้า (เริ่มมืดจากตรงนี้)")] public Vector3 entrance = new Vector3(-0.5f, 0f, 2f);
    [Tooltip("ลึกกี่เมตรถึงมืดสุด")] public float fullDarkDepth = 8f;
    [Tooltip("มืดสุดแค่ไหน (1 = ดำสนิท)")] [Range(0f, 1f)] public float maxDark = 0.92f;

    Transform player;
    Image overlay;

    void Start()
    {
        var pc = FindFirstObjectByType<PlayerController25D>();
        if (pc != null) player = pc.transform;
        var canvas = UIKit.CreateCanvas("DarkFadeCanvas", 50);
        overlay = UIKit.Panel(canvas.transform, new Color(0f, 0f, 0f, 0f));
        overlay.raycastTarget = false;
    }

    void Update()
    {
        if (player == null || overlay == null) return;
        Vector3 p = player.position;
        // ความลึก = เดินเลยปากทางไปทางซ้าย + เดินลึกเข้าไปด้านหลังของข้องอ
        float depth = Mathf.Max(0f, entrance.x - p.x) + Mathf.Max(0f, p.z - (entrance.z + 1.5f)) * (p.x < entrance.x - 1f ? 1f : 0f);
        float t = Mathf.Clamp01(depth / fullDarkDepth);
        t = t * t * (3f - 2f * t);
        overlay.color = new Color(0f, 0f, 0f, t * maxDark);
    }
}
