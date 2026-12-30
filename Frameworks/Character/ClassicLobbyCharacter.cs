
using UnityEngine;

public class ClassicLobbyCharacter : MonoBehaviour
{
    [Header("Character Settings")]
    public Transform characterModel;
    public float rotationSpeed = 180f;
    public float zoomSpeed = 2f;

    [Header("Camera")]
    public Camera lobbyCamera;
    public float minZoom = 2f;
    public float maxZoom = 7f;
    public float defaultZoom = 4f;

    private float currentZoom;
    private Vector2 previousTouch;
    private bool dragging;

    private void Start()
    {
        if (lobbyCamera == null)
            lobbyCamera = Camera.main;

        currentZoom = defaultZoom;
        UpdateCameraZoom();
    }

    private void Update()
    {
        HandleTouchInput();
        HandleMouseInput();
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                previousTouch = touch.position;
                dragging = true;
            }
            else if (touch.phase == TouchPhase.Moved && dragging)
            {
                float delta = touch.position.x - previousTouch.x;
                RotateCharacter(delta);
                previousTouch = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended ||
                     touch.phase == TouchPhase.Canceled)
            {
                dragging = false;
            }
        }

        if (Input.touchCount == 2)
        {
            Touch first = Input.GetTouch(0);
            Touch second = Input.GetTouch(1);

            Vector2 firstPrevious =
                first.position - first.deltaPosition;
            Vector2 secondPrevious =
                second.position - second.deltaPosition;

            float previousDistance =
                Vector2.Distance(firstPrevious, secondPrevious);

            float currentDistance =
                Vector2.Distance(first.position, second.position);

            float difference = currentDistance - previousDistance;

            currentZoom -= difference * zoomSpeed * 0.01f;
            UpdateCameraZoom();
        }
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            previousTouch = Input.mousePosition;
            dragging = true;
        }

        if (Input.GetMouseButton(0) && dragging)
        {
            Vector2 currentPosition = Input.mousePosition;
            float delta = currentPosition.x - previousTouch.x;

            RotateCharacter(delta);
            previousTouch = currentPosition;
        }

        if (Input.GetMouseButtonUp(0))
            dragging = false;

        float scroll = Input.mouseScrollDelta.y;

        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            UpdateCameraZoom();
        }
    }

    private void RotateCharacter(float amount)
    {
        if (characterModel == null)
            return;

        characterModel.Rotate(
            Vector3.up,
            -amount * rotationSpeed * Time.deltaTime,
            Space.World
        );
    }

    private void UpdateCameraZoom()
    {
        currentZoom = Mathf.Clamp(
            currentZoom,
            minZoom,
            maxZoom
        );

        if (lobbyCamera != null)
        {
            lobbyCamera.transform.localPosition =
                new Vector3(0f, 1.5f, -currentZoom);

            lobbyCamera.transform.LookAt(
                transform.position + Vector3.up * 1.2f
            );
        }
    }

    public void ResetCharacterRotation()
    {
        if (characterModel != null)
            characterModel.localRotation = Quaternion.identity;
    }

    public void ResetCameraZoom()
    {
        currentZoom = defaultZoom;
        UpdateCameraZoom();
    }
}
