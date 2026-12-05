using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textCount;

    [FormerlySerializedAs("maxCounnt")]
    [SerializeField] private int maxCount;

    [FormerlySerializedAs("flip")]
    [SerializeField] private GameObject flashObject;
    [SerializeField] private float flashDuration = 0.1f;

    [Tooltip("Where a collected ball is parked (Phase 2 replaces this with pooling).")]
    [SerializeField] private Vector3 collectedOffset = new Vector3(0f, -5f, 0f);

    private Coroutine flashRoutine;

    public int Count { get; private set; }
    public int MaxCount => maxCount;

    /// <summary>True after the first ball reached the cup. Never goes back to false.</summary>
    public bool HasFirstBall { get; private set; }

    private void LateUpdate()
    {
        // Phase 2: only update when Count changes.
        if (textCount != null) textCount.text = Count + "/" + maxCount;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        // Untag first so the same ball can never be counted twice.
        other.gameObject.tag = "Untagged";

        Count++;
        HasFirstBall = true;

        if (other.TryGetComponent(out SphereCollider sphere)) sphere.enabled = false;
        if (other.TryGetComponent(out Rigidbody body)) body.isKinematic = true;
        other.transform.position = transform.position + collectedOffset;

        Flash();
    }

    private void Flash()
    {
        if (flashObject == null) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        flashObject.SetActive(true);
        yield return new WaitForSeconds(flashDuration);
        flashObject.SetActive(false);
        flashRoutine = null;
    }
}
