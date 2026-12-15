using UnityEngine;

public class Items : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private Color outlineColor = Color.white;
    [SerializeField, Min(0f)] private float outlineThickness = 0.04f;
    [SerializeField] private Material outlineMaterial;

    private static Material fallbackMaterial;

    private static readonly Vector2[] OutlineDirections =
    {
        Vector2.up, Vector2.down, Vector2.left, Vector2.right,
        new Vector2(1, 1).normalized, new Vector2(-1, 1).normalized,
        new Vector2(1, -1).normalized, new Vector2(-1, -1).normalized
    };

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer[] outlineRenderers;
    private PlayerPickup nearbyPickup;
    private bool isOutlined;

    public ItemData Data => itemData;

    public event System.Action<Items> Collected;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        CreateOutline();
        SetOutline(false);
    }

    private void CreateOutline()
    {
        if (spriteRenderer == null) return;
        Material mat = outlineMaterial != null ? outlineMaterial : GetFallbackMaterial();
        Vector3 s = transform.lossyScale;
        Vector2 inv = new Vector2(
            Mathf.Approximately(s.x, 0f) ? 0f : 1f / Mathf.Abs(s.x),
            Mathf.Approximately(s.y, 0f) ? 0f : 1f / Mathf.Abs(s.y));

        outlineRenderers = new SpriteRenderer[OutlineDirections.Length];
        for (int i = 0; i < OutlineDirections.Length; i++)
        {
            GameObject go = new GameObject("Outline_" + i);
            go.transform.SetParent(transform, false);
            Vector2 d = OutlineDirections[i] * outlineThickness;
            go.transform.localPosition = new Vector3(d.x * inv.x, d.y * inv.y, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (mat != null) sr.sharedMaterial = mat;
            sr.sortingLayerID = spriteRenderer.sortingLayerID;
            sr.sortingOrder = spriteRenderer.sortingOrder - 1;
            sr.color = outlineColor;
            outlineRenderers[i] = sr;
        }
    }

    private static Material GetFallbackMaterial()
    {
        if (fallbackMaterial != null) return fallbackMaterial;
        Shader shader = Shader.Find("GUI/Text Shader");
        if (shader == null)
        {
            return null;
        }
        fallbackMaterial = new Material(shader);
        return fallbackMaterial;
    }

    private void LateUpdate()
    {
        if (!isOutlined || spriteRenderer == null) return;
        foreach (SpriteRenderer sr in outlineRenderers)
        {
            sr.sprite = spriteRenderer.sprite;
            sr.flipX = spriteRenderer.flipX;
            sr.flipY = spriteRenderer.flipY;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerPickup pickup = other.GetComponentInParent<PlayerPickup>();
        if (pickup == null) return;

        nearbyPickup = pickup;
        pickup.Register(this);
        SetOutline(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (nearbyPickup == null) return;

        nearbyPickup.Unregister(this);
        nearbyPickup = null;
        SetOutline(false);
    }

    private void OnDestroy()
    {
        if (nearbyPickup != null) nearbyPickup.Unregister(this);
    }

    public void Collect()
    {
        Collected?.Invoke(this);
        Destroy(gameObject);
    }

    public void Dismiss()
    {
        if (nearbyPickup != null) nearbyPickup.Unregister(this);
        nearbyPickup = null;
        Destroy(gameObject);
    }

    private void SetOutline(bool on)
    {
        isOutlined = on;
        if (outlineRenderers == null) return;
        foreach (SpriteRenderer sr in outlineRenderers) sr.enabled = on;
    }
}
