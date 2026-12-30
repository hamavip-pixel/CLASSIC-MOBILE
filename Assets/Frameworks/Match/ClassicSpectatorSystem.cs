
using System;
using System.Collections.Generic;
using UnityEngine;

public class ClassicSpectatorSystem : MonoBehaviour
{
    public static ClassicSpectatorSystem Instance;

    [Header("Spectator Settings")]
    public bool spectatorEnabled = true;
    public float cameraMoveSpeed = 5f;
    public float cameraRotateSpeed = 3f;
    public float cameraZoomSpeed = 5f;
    public float minimumZoom = 2f;
    public float maximumZoom = 15f;

    [Header("Camera")]
    public Camera spectatorCamera;
    public Transform cameraPivot;

    [Header("Targets")]
    public List<Transform> targets = new List<Transform>();

    [Header("Current Target")]
    public int currentTargetIndex = -1;

    [Header("Status")]
    public bool isSpectating;

    public Transform CurrentTarget
    {
        get
        {
            if (currentTargetIndex < 0 ||
                currentTargetIndex >= targets.Count)
                return null;

            return targets[currentTargetIndex];
        }
    }

    public event Action<Transform> OnTargetChanged;
    public event Action OnSpectatorStarted;
    public event Action OnSpectatorStopped;

    private float currentZoom = 6f;
    private Vector3 freeCameraPosition;
    private Quaternion freeCameraRotation;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (spectatorCamera == null)
            spectatorCamera = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        if (!isSpectating || !spectatorEnabled)
            return;

        RemoveInvalidTargets();

        if (CurrentTarget != null)
            FollowTarget();
        else
            FreeCameraMovement();

        HandleZoom();
    }

    public void StartSpectating()
    {
        if (!spectatorEnabled)
            return;

        RefreshTargets();

        if (spectatorCamera == null)
        {
            Debug.LogWarning("Spectator camera is missing.");
            return;
        }

        isSpectating = true;

        if (cameraPivot != null)
        {
            freeCameraPosition = cameraPivot.position;
            freeCameraRotation = cameraPivot.rotation;
        }

        if (targets.Count > 0)
            SetTarget(0);

        spectatorCamera.enabled = true;

        OnSpectatorStarted?.Invoke();
    }

    public void StopSpectating()
    {
        isSpectating = false;

        if (spectatorCamera != null)
            spectatorCamera.enabled = false;

        OnSpectatorStopped?.Invoke();
    }

    public void RefreshTargets()
    {
        targets.Clear();

        GameObject[] players;

        try
        {
            players = GameObject.FindGameObjectsWithTag("Player");
        }
        catch (UnityException)
        {
            Debug.LogWarning("Player tag is not configured.");
            return;
        }

        foreach (GameObject player in players)
        {
            if (player == null)
                continue;

            targets.Add(player.transform);
        }

        if (currentTargetIndex >= targets.Count)
            currentTargetIndex = -1;
    }

    public void SetTarget(int index)
    {
        RemoveInvalidTargets();

        if (index < 0 || index >= targets.Count)
            return;

        currentTargetIndex = index;

        OnTargetChanged?.Invoke(CurrentTarget);
    }

    public void NextTarget()
    {
        RemoveInvalidTargets();

        if (targets.Count == 0)
        {
            currentTargetIndex = -1;
            return;
        }

        int next = currentTargetIndex + 1;

        if (next >= targets.Count)
            next = 0;

        SetTarget(next);
    }

    public void PreviousTarget()
    {
        RemoveInvalidTargets();

        if (targets.Count == 0)
        {
            currentTargetIndex = -1;
            return;
        }

        int previous = currentTargetIndex - 1;

        if (previous < 0)
            previous = targets.Count - 1;

        SetTarget(previous);
    }

    private void FollowTarget()
    {
        if (spectatorCamera == null || CurrentTarget == null)
            return;

        Vector3 targetPosition =
            CurrentTarget.position + Vector3.up * 1.5f;

        Vector3 backward =
            -CurrentTarget.forward * currentZoom;

        Vector3 desiredPosition =
            targetPosition + backward + Vector3.up * 2f;

        spectatorCamera.transform.position =
            Vector3.Lerp(
                spectatorCamera.transform.position,
                desiredPosition,
                Time.deltaTime * cameraMoveSpeed
            );

        Quaternion desiredRotation =
            Quaternion.LookRotation(
                targetPosition - spectatorCamera.transform.position
            );

        spectatorCamera.transform.rotation =
            Quaternion.Slerp(
                spectatorCamera.transform.rotation,
                desiredRotation,
                Time.deltaTime * cameraRotateSpeed
            );
    }

    private void FreeCameraMovement()
    {
        if (spectatorCamera == null)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement =
            spectatorCamera.transform.right * horizontal +
            spectatorCamera.transform.forward * vertical;

        spectatorCamera.transform.position +=
            movement * cameraMoveSpeed * Time.deltaTime;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        spectatorCamera.transform.Rotate(
            -mouseY * cameraRotateSpeed,
            mouseX * cameraRotateSpeed,
            0f,
            Space.Self
        );
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scroll) > 0.001f)
        {
            currentZoom -= scroll * cameraZoomSpeed;

            currentZoom = Mathf.Clamp(
                currentZoom,
                minimumZoom,
                maximumZoom
            );
        }
    }

    private void RemoveInvalidTargets()
    {
        targets.RemoveAll(x => x == null);

        if (currentTargetIndex >= targets.Count)
            currentTargetIndex = -1;
    }

    public string GetCurrentPlayerName()
    {
        if (CurrentTarget == null)
            return "No Player";

        return CurrentTarget.name;
    }

    public int GetRemainingTargets()
    {
        RemoveInvalidTargets();
        return targets.Count;
    }

    public void SetSpectatorEnabled(bool enabled)
    {
        spectatorEnabled = enabled;

        if (!enabled && isSpectating)
            StopSpectating();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
