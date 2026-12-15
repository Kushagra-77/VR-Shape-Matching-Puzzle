
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    [Header("Shape Snap Interactors")]
    public SnapInteractor cubeInteractor;
    public SnapInteractor sphereInteractor;
    public SnapInteractor cylinderInteractor;

    [Header("Socket Interactables")]
    public SnapInteractable cubeSocket;
    public SnapInteractable sphereSocket;
    public SnapInteractable cylinderSocket;

    [Header("Hand Grab Components")]
    public HandGrabInteractable cubeGrab;
    public HandGrabInteractable sphereGrab;
    public HandGrabInteractable cylinderGrab;

    [Header("Socket Renderers")]
    public Renderer cubeSocketRenderer;
    public Renderer sphereSocketRenderer;
    public Renderer cylinderSocketRenderer;

    [Header("Completion UI")]
    public GameObject completionText;
    public GameObject restartButton;

    [Header("Game Timer")]
    public TextMeshProUGUI timerText;

    [Header("Door")]
    public DoorController doorController;

    private bool cubePlaced;
    private bool spherePlaced;
    private bool cylinderPlaced;

    private float elapsedTime;
    private bool timerRunning;
    private Coroutine timerCoroutine;

    private Color originalCubeColor;
    private Color originalSphereColor;
    private Color originalCylinderColor;

    private void Start()
    {
        completionText.SetActive(false);
        restartButton.SetActive(false);

        if (cubeSocketRenderer != null)
            originalCubeColor = cubeSocketRenderer.material.color;

        if (sphereSocketRenderer != null)
            originalSphereColor = sphereSocketRenderer.material.color;

        if (cylinderSocketRenderer != null)
            originalCylinderColor = cylinderSocketRenderer.material.color;

        elapsedTime = 0f;
        timerRunning = true;
        timerCoroutine = StartCoroutine(UpdateTimer());
    }

    private IEnumerator UpdateTimer()
    {
        while (timerRunning)
        {
            elapsedTime += Time.deltaTime;

            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            if (timerText != null)
                timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void OnEnable()
    {
        if (cubeInteractor != null)
        {
            cubeInteractor.WhenInteractableSelected.Action += OnCubeSelected;
            cubeInteractor.WhenInteractableUnselected.Action += OnCubeUnselected;
        }

        if (sphereInteractor != null)
        {
            sphereInteractor.WhenInteractableSelected.Action += OnSphereSelected;
            sphereInteractor.WhenInteractableUnselected.Action += OnSphereUnselected;
        }

        if (cylinderInteractor != null)
        {
            cylinderInteractor.WhenInteractableSelected.Action += OnCylinderSelected;
            cylinderInteractor.WhenInteractableUnselected.Action += OnCylinderUnselected;
        }
    }

    private void OnDisable()
    {
        if (cubeInteractor != null)
        {
            cubeInteractor.WhenInteractableSelected.Action -= OnCubeSelected;
            cubeInteractor.WhenInteractableUnselected.Action -= OnCubeUnselected;
        }

        if (sphereInteractor != null)
        {
            sphereInteractor.WhenInteractableSelected.Action -= OnSphereSelected;
            sphereInteractor.WhenInteractableUnselected.Action -= OnSphereUnselected;
        }

        if (cylinderInteractor != null)
        {
            cylinderInteractor.WhenInteractableSelected.Action -= OnCylinderSelected;
            cylinderInteractor.WhenInteractableUnselected.Action -= OnCylinderUnselected;
        }
    }

    private void OnCubeSelected(SnapInteractable socket)
    {
        if (socket == cubeSocket)
        {
            cubePlaced = true;

            if (cubeSocketRenderer != null)
                cubeSocketRenderer.material.color = Color.green;

            if (cubeGrab != null)
                cubeGrab.enabled = false;
        }

        CheckCompletion();
    }

    private void OnSphereSelected(SnapInteractable socket)
    {
        if (socket == sphereSocket)
        {
            spherePlaced = true;

            if (sphereSocketRenderer != null)
                sphereSocketRenderer.material.color = Color.green;

            if (sphereGrab != null)
                sphereGrab.enabled = false;
        }

        CheckCompletion();
    }

    private void OnCylinderSelected(SnapInteractable socket)
    {
        if (socket == cylinderSocket)
        {
            cylinderPlaced = true;

            if (cylinderSocketRenderer != null)
                cylinderSocketRenderer.material.color = Color.green;

            if (cylinderGrab != null)
                cylinderGrab.enabled = false;
        }

        CheckCompletion();
    }

    private void OnCubeUnselected(SnapInteractable socket)
    {
        if (!cubePlaced)
            cubePlaced = false;

        CheckCompletion();
    }

    private void OnSphereUnselected(SnapInteractable socket)
    {
        if (!spherePlaced)
            spherePlaced = false;

        CheckCompletion();
    }

    private void OnCylinderUnselected(SnapInteractable socket)
    {
        if (!cylinderPlaced)
            cylinderPlaced = false;

        CheckCompletion();
    }

    private void CheckCompletion()
    {
        bool completed = cubePlaced && spherePlaced && cylinderPlaced;

        completionText.SetActive(completed);
        restartButton.SetActive(completed);

        if (completed)
        {
            timerRunning = false;

            if (doorController != null)
                doorController.OpenDoor();
        }
    }

    public void RestartPuzzle()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
