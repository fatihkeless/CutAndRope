using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Counter : MonoBehaviour
{
    public TextMeshProUGUI textCount;
    public int maxCounnt;
    public int Count;
    public bool firsCountTrigger;
    public Animator animCup;
    public GameObject flip;
    private void Start()
    {
        firsCountTrigger = false;
        animCup = GetComponentInParent<Animator>();
    }

    private void LateUpdate()
    {

        textCount.text = Count.ToString() + "/" + maxCounnt.ToString();


    }

    private void OnTriggerExit(Collider other)
    {
        firsCountTrigger = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {

            StartCoroutine(flisCor());
            firsCountTrigger = true;
            other.gameObject.transform.tag = "Untagged";
            Count++;
            other.gameObject.GetComponent<SphereCollider>().enabled = false;
            other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            other.gameObject.transform.position = transform.position + new Vector3(0, -5, 0);
        }
    }

    IEnumerator flisCor()
    {
        flip.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        flip.SetActive(false);
    }

}
