using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Curve : MonoBehaviour
{

    public Transform[] controlPoints;

    public Vector3 gizmosPosition;


    private void OnDrawGizmos()
    {
        if(controlPoints != null)
        {

            for(float t = 0; t< 1; t+= 0.05f)
            {


                gizmosPosition = Mathf.Pow(1 - t, 3) * controlPoints[0].position +
                    3 * Mathf.Pow(1 - t, 2) * t * controlPoints[1].position +
                    3 * Mathf.Pow(1 - t, 2) * controlPoints[2].position +
                    Mathf.Pow(t,3) * controlPoints[3].position;
                Gizmos.DrawSphere(gizmosPosition, 0.25f);
            }
            Gizmos.color = Color.red;
            Gizmos.DrawLine(controlPoints[0].position, controlPoints[1].position);
            Gizmos.DrawLine(controlPoints[2].position, controlPoints[3].position);

        }
    }


    void bezier()
    {
        for (float t = 0; t < 1; t += 0.05f)
        {


            transform.position = Mathf.Pow(1 - t, 3) * controlPoints[0].position +
                3 * Mathf.Pow(1 - t, 2) * t * controlPoints[1].position +
                3 * Mathf.Pow(1 - t, 2) * controlPoints[2].position +
                Mathf.Pow(t, 3) * controlPoints[3].position;
           
        }
    }

    private void Update()
    {
        bezier();
    }

}
