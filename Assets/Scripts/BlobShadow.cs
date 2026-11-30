using UnityEngine;

// ============================================================
// BlobShadow — เงาวงกลมใต้ตัวละคร ช่วยกะระยะตอนกระโดด
// ฉากมืดและไฟหลักไม่มีเงา เลยวาดเงาเองด้วยแผ่นวงกลมดำจางๆ
// ใส่ที่ตัว Marisa แล้วลาก Material เงาใส่ช่อง shadowMaterial
// ============================================================
public class BlobShadow : MonoBehaviour
{
    // --- 1. SETTINGS (ปรับได้) ---
    [Tooltip("🚨 Material เงา (วงกลมดำโปร่งใส)")] public Material shadowMaterial;
    [Tooltip("ขนาดเงาตอนยืนบนพื้น (เมตร)")] public float size = 0.75f;
    [Tooltip("ความเข้มตอนยืนบนพื้น (0-1)")] [Range(0f, 1f)] public float opacity = 0.75f;
    [Tooltip("สูงจากพื้นเกินนี้ (เมตร) เงาจะหายไป")] public float maxHeight = 4f;
    [Tooltip("💡 ผิวน้ำ (ไม่มี Collider) ถ้าลอยอยู่เหนือน้ำ เงาจะไปอยู่บนผิวน้ำแทนก้นราง")] public Renderer[] waterSurfaces;
    [Tooltip("Layer ที่เงาตกลงได้")] public LayerMask groundMask = ~0;

    // --- 2. ภายใน ---
    Transform quad;
    Material mat;
    Collider[] ownColliders;
    static readonly RaycastHit[] hits = new RaycastHit[8];

    // --- 3. สร้างแผ่นเงา ---
    void Start()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = "BlobShadow";
        Destroy(go.GetComponent<Collider>());
        quad = go.transform;
        var r = go.GetComponent<MeshRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        if (shadowMaterial != null) { mat = new Material(shadowMaterial); r.sharedMaterial = mat; }
        ownColliders = GetComponentsInChildren<Collider>(true);
    }

    // --- 4. ทุกเฟรม: ยิงลงไปหาพื้นใต้เท้า แล้ววางเงา ---
    void LateUpdate()
    {
        if (quad == null) return;
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        int n = Physics.RaycastNonAlloc(origin, Vector3.down, hits, maxHeight + 0.5f, groundMask, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue; int bi = -1;
        for (int i = 0; i < n; i++)
        {
            if (System.Array.IndexOf(ownColliders, hits[i].collider) >= 0) continue; // ไม่นับตัวเอง
            if (hits[i].distance < best) { best = hits[i].distance; bi = i; }
        }
        // ไม่มีพื้นใต้ตัวเลย = ซ่อนเงา
        Vector3 point; Vector3 normal = Vector3.up;
        if (bi >= 0) { point = hits[bi].point; normal = hits[bi].normal; }
        else { quad.gameObject.SetActive(false); return; }

        // อยู่เหนือน้ำ = วางเงาบนผิวน้ำ (มองเห็นได้ และบอกตำแหน่งหน้า-หลังได้)
        if (waterSurfaces != null)
            foreach (var w in waterSurfaces)
            {
                if (w == null) continue;
                Bounds b = w.bounds;
                float surface = b.max.y;
                if (point.y < surface && transform.position.y > surface
                    && transform.position.x > b.min.x && transform.position.x < b.max.x
                    && transform.position.z > b.min.z && transform.position.z < b.max.z)
                { point = new Vector3(transform.position.x, surface, transform.position.z); normal = Vector3.up; break; }
            }

        float height = Mathf.Max(0f, transform.position.y - point.y);
        float t = Mathf.Clamp01(height / maxHeight);
        quad.gameObject.SetActive(t < 1f);
        quad.position = point + normal * 0.015f;
        quad.rotation = Quaternion.LookRotation(-normal);
        float s = size * Mathf.Lerp(1f, 0.45f, t);
        quad.localScale = new Vector3(s, s, 1f);
        if (mat != null) { Color c = mat.color; c.a = opacity * (1f - t); mat.color = c; }
    }

    void OnDestroy() { if (quad != null) Destroy(quad.gameObject); }
}
