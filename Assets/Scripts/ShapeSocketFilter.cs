
using UnityEngine;
using Oculus.Interaction;

public class ShapeSocketFilter : MonoBehaviour, IGameObjectFilter
{
    public SnapInteractable allowedSocket;

    public bool Filter(GameObject gameObject)
    {
        if (allowedSocket == null || gameObject == null)
            return false;

        SnapInteractable socket =
            gameObject.GetComponent<SnapInteractable>();

        if (socket == null)
            socket = gameObject.GetComponentInParent<SnapInteractable>();

        return socket == allowedSocket;
    }
}
