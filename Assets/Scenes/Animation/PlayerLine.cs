using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLine : MonoBehaviour
{

    public LineRenderer lineRenderer;
    public Transform character;
    public float speed = 5f;

    private Vector3 targetPosition;

    private void Start()
    {
        lineRenderer.positionCount = 0;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            targetPosition.y = character.position.y;
            targetPosition.z = character.position.z;
            lineRenderer.positionCount++;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, targetPosition);
        }

        if (Input.GetMouseButton(0))
        {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            targetPosition.y = character.position.y;
            targetPosition.z = character.position.z;
            lineRenderer.positionCount++;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, targetPosition);
        }

        if (Input.GetMouseButtonUp(0))
        {
            MoveCharacter();
        }
    }

    private void MoveCharacter()
    {
        Vector3[] positions = new Vector3[lineRenderer.positionCount];
        lineRenderer.GetPositions(positions);
        StartCoroutine(MoveCharacterCoroutine(positions));
    }

    private IEnumerator MoveCharacterCoroutine(Vector3[] positions)
    {
        foreach (Vector3 position in positions)
        {
            while (character.position != position)
            {
                Vector3 targetPosition = new Vector3(position.x, character.position.y, position.z);
                character.position = Vector3.MoveTowards(character.position, targetPosition, speed * Time.deltaTime);
                yield return null;
            }
        }
    }



}
