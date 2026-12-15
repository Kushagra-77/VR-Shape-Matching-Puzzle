
using UnityEngine;
using System.Collections;

public class ObjectReturn : MonoBehaviour
{
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Rigidbody rb;

    public float returnDelay = 2f;
    public float returnHeight = 0.5f;

    private bool returning;

    private void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (returning)
            return;

        // Return object if it falls below the table.
        if (transform.position.y < returnHeight)
        {
            StartCoroutine(ReturnToOriginalPosition());
        }
    }

    private IEnumerator ReturnToOriginalPosition()
    {
        returning = true;

        yield return new WaitForSeconds(returnDelay);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        transform.position = originalPosition;
        transform.rotation = originalRotation;

        yield return null;

        if (rb != null)
            rb.isKinematic = false;

        returning = false;
    }
}
