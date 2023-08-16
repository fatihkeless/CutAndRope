using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public enum GateState { add,multi}

public class Gates : MonoBehaviour
{
    public GateState gateState;
    public TextMeshProUGUI textCount;
    public int multiple;
    public bool firsTrigger;
    public Color newColor;
    public Material newmat;
    public GameManager gameManager;
    [Range(0f, 1f)] [SerializeField] private float distanceFactor, radius = 1f;
    public GameObject ballPrefab;

    private void Awake()
    {
        
    }

    private void Start()
    {
        newmat = transform.GetChild(2).GetComponent<MeshRenderer>().material;
        newColor = newmat.GetColor("_Color");
        newColor.a = 255f;
        textCount.color = newColor;
        firsTrigger = true;
        if(gateState == GateState.add)
        {
            textCount.text = "+" + multiple.ToString();
        }
        else
        {
            textCount.text = "X" + multiple.ToString();
        }

        
    }





    public void gateClose()
    {
        GetComponent<BoxCollider>().enabled = false;
        firsTrigger = false;
        
    }



    private IEnumerator spawnPlayer(int neededFellowNum)
    {
        for (int i = gameManager.ballSayi(); i < neededFellowNum; i++)
        {

            var newObj = Instantiate(ballPrefab, transform.position, Quaternion.identity);
            gameManager.ballList.Add(newObj);

            yield return new WaitForSeconds(0.01f);
        }

       
    }


   


    



    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {
            
            int x = gameManager.ballSayi();

            if(gateState == GateState.add)
            {
                StartCoroutine(spawnPlayer(multiple +1 ));
            }
            else
            {

                  
                StartCoroutine(spawnPlayer(multiple * x));
                


                
            }
            gateClose();
        }
        
    }


}
