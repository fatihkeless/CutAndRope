using UnityEngine;

public class Curve : MonoBehaviour
{
    [Tooltip("Exactly 4 points: start, handle 1, handle 2, end.")]
    [SerializeField] private Transform[] controlPoints;

    [Tooltip("If off, the object is placed at 'position' on the curve and does not move.")]
    [SerializeField] private bool animate = true;

    [Tooltip("Curve units per second (1 = full curve in one second).")]
    [SerializeField] private float speed = 0.5f;

    [SerializeField] private bool loop;

    [Tooltip("Use FixedUpdate when this object drives a Rigidbody or an Obi attachment.")]
    [SerializeField] private bool moveInFixedUpdate;

    [Range(0f, 1f)]
    [SerializeField] private float position;

    private bool HasValidPoints()
    {
        if (controlPoints == null || controlPoints.Length < 4) return false;
        for (int i = 0; i < 4; i++)
            if (controlPoints[i] == null) return false;
        return true;
    }

    // Cubic Bezier: (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t) t^2 P2 + t^3 P3
    private Vector3 Evaluate(float t)
    {
        float u = 1f - t;
        return u * u * u * controlPoints[0].position
             + 3f * u * u * t * controlPoints[1].position
             + 3f * u * t * t * controlPoints[2].position
             + t * t * t * controlPoints[3].position;
    }

    private void Step(float deltaTime)
    {
        if (!HasValidPoints()) return;

        if (animate)
        {
            position += speed * deltaTime;
            position = loop ? Mathf.Repeat(position, 1f) : Mathf.Clamp01(position);
        }

        transform.position = Evaluate(position);
    }

    private void Update()
    {
        if (!moveInFixedUpdate) Step(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (moveInFixedUpdate) Step(Time.fixedDeltaTime);
    }

    private void OnDrawGizmos()
    {
        if (!HasValidPoints()) return;

        Gizmos.color = Color.white;
        for (float t = 0f; t <= 1f; t += 0.05f)
            Gizmos.DrawSphere(Evaluate(t), 0.25f);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(controlPoints[0].position, controlPoints[1].position);
        Gizmos.DrawLine(controlPoints[2].position, controlPoints[3].position);
    }
}
