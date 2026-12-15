
using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpen = false;

    public void OpenDoor()
    {
        if (!isOpen)
        {
            isOpen = true;
            StartCoroutine(OpenAnimation());
        }
    }

    private IEnumerator OpenAnimation()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation *
            Quaternion.Euler(0f, openAngle, 0f);

        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime * openSpeed;

            transform.rotation = Quaternion.Slerp(
                startRotation,
                endRotation,
                time
            );

            yield return null;
        }

        transform.rotation = endRotation;
    }
}
