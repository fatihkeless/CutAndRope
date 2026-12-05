using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Ball : MonoBehaviour
{
    public GameObject ballPrefab;
    public AudioSource audioSource;
    public AudioClip boing;
    public AudioClip water;
    public GameManager gameManager;

    private void Awake()
    {
        ballPrefab = this.gameObject;
        // Phase 2: replace with a single AudioManager.
        audioSource = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<AudioSource>();
    }

    // --- Phase 1: every ball (initial or gate-spawned) registers itself ---
    private void OnEnable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterBall(gameObject);
    }

    private void OnDisable()
    {
        // Instance can already be gone while the scene is unloading.
        if (GameManager.Instance != null)
            GameManager.Instance.UnregisterBall(gameObject);
    }
    // ---------------------------------------------------------------------

    void addPrefabs(GameObject obj, int multiple, Vector3 forceObj, GameObject other)
    {
        int circle = multiple / 8;
        if (circle == 0)
        {
            circle = 1;
        }
        for (int j = 1; j <= circle; j++)
        {
            for (int i = 1; i < (multiple / circle + 1) + (multiple % 8); i++)
            {
                Debug.Log(j);
                float angle = i * Mathf.PI * 2 / multiple * j;
                float x = Mathf.Cos(angle) * 0.6f * j;
                float y = Mathf.Sin(angle) * 0.6f * j;
                Vector3 pos = other.transform.position + new Vector3(x, y, 0);

                GameObject newPrefabs = Instantiate(obj, pos, Quaternion.identity);
                newPrefabs.transform.tag = "Ball";
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            audioSource.PlayOneShot(water);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            audioSource.PlayOneShot(boing);
        }
    }

    IEnumerator vibrationPhone()
    {
        long[] x = { 10, 10, 10 };
        Vibration.Vibrate(x, 1);
        yield return new WaitForSecondsRealtime(0.2f);
        Vibration.Cancel();
    }
}
