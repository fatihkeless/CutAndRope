using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

// Member names changed (add/multi -> Add/Multiply) but order is the same,
// so existing serialized values in scenes/prefabs stay valid.
public enum GateState { Add, Multiply }

public class Gates : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP Lit
    private static readonly int ColorId = Shader.PropertyToID("_Color");         // Built-in / custom shaders

    [SerializeField] private GateState gateState;
    [SerializeField] private TextMeshProUGUI textCount;

    [Tooltip("Add: balls added on top of the current count. Multiply: current count is multiplied by this.")]
    [FormerlySerializedAs("multiple")]
    [SerializeField] private int amount = 2;

    [Tooltip("Renderer whose material color tints the label. If empty, child #2 is used (legacy fallback).")]
    [SerializeField] private MeshRenderer tintRenderer;

    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float spawnInterval = 0.01f;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnRadius = 0.35f;
    [SerializeField] private float maxDepenetrationSpeed = 2f;
    [SerializeField] private Vector3 spawnVelocity = new Vector3(0f, -1f, 0f);

    private BoxCollider gateCollider;
    private WaitForSeconds spawnWait;
    private bool isOpen = true;

    private void Awake()
    {
        gateCollider = GetComponent<BoxCollider>();
        spawnWait = new WaitForSeconds(spawnInterval);
        spawnPoint = spawnPoint != null ? spawnPoint : transform;
    }

    private void Start()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        ApplyTint();
        UpdateLabel();
    }

    private void ApplyTint()
    {
        if (tintRenderer == null && transform.childCount > 2)
            tintRenderer = transform.GetChild(2).GetComponent<MeshRenderer>(); // legacy fallback

        if (tintRenderer == null || textCount == null) return;

        // sharedMaterial: reading must not create a new material instance per gate.
        Material mat = tintRenderer.sharedMaterial;
        Color color = Color.white;
        if (mat != null)
        {
            if (mat.HasProperty(BaseColorId)) color = mat.GetColor(BaseColorId);
            else if (mat.HasProperty(ColorId)) color = mat.GetColor(ColorId);
        }

        color.a = 1f; // alpha is 0..1, not 0..255
        textCount.color = color;
    }

    private void UpdateLabel()
    {
        if (textCount == null) return;
        textCount.text = (gateState == GateState.Add ? "+" : "X") + amount;
    }

    private void OnTriggerEnter(Collider other)
    {
        // isOpen: several balls can enter in the same physics step, only the first one counts.
        if (!isOpen || !other.CompareTag("Ball")) return;
        if (gameManager == null) return;

        int current = gameManager.BallCount;
        int target = gateState == GateState.Add ? current + amount : current * amount;
        int toSpawn = Mathf.Max(0, target - current);

        CloseGate();
        StartCoroutine(SpawnRoutine(toSpawn));
    }

    private void CloseGate()
    {
        isOpen = false;
        if (gateCollider != null) gateCollider.enabled = false;
    }

    private IEnumerator SpawnRoutine(int count)
{
    const float GoldenAngle = 137.5f * Mathf.Deg2Rad;
    Vector3 origin = spawnPoint != null ? spawnPoint.position : transform.position;

    for (int i = 0; i < count; i++)
    {
        // Her top farklı noktaya düşsün (spiral dağılım), üst üste binmesin
        float angle = i * GoldenAngle;
        float radius = spawnRadius * Mathf.Sqrt(((i % 12) + 1) / 12f);
        Vector3 pos = origin + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;

        GameObject ball = Instantiate(ballPrefab, pos, Quaternion.identity);

        if (ball.TryGetComponent(out Rigidbody body))
        {
            // Üst üste binme olsa bile sert fırlamasın
            body.maxDepenetrationVelocity = maxDepenetrationSpeed;
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = spawnVelocity;
#else
            body.velocity = spawnVelocity;
#endif
        }

        yield return spawnWait;
    }
}
}
