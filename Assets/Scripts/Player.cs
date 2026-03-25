using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    
    [Header("Move Parametrs")]

    [SerializeField] private float moveSpeed = 6f;

    [SerializeField] private float zoomStep = 5f;
    [SerializeField] private float zoomSpeed = 10f;

    private float maxZoom = 30f;
    private float minZoom = 10f;

    private float currentOrthosize;
    private float targetZoom;

    private Vector3 moveDir;

    private void Awake()
    {
        currentOrthosize = virtualCamera.m_Lens.OrthographicSize;
        targetZoom = currentOrthosize;
    }

    private void Start()
    {
        GameInput.Instance.OnActiveScroll += Player_OnActiveScroll;
    }


    private void OnDisable()
    {
        if (GameInput.Instance != null)
            GameInput.Instance.OnActiveScroll -= Player_OnActiveScroll;
    }

    private void Player_OnActiveScroll(object sender, float e)
    {
        float scroll = Mathf.Sign(e);
        targetZoom -= scroll * zoomStep;
        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
    }

    private void Update()
    {
        MoveCamera();
            
        currentOrthosize = Mathf.Lerp(currentOrthosize, targetZoom, Time.deltaTime * zoomSpeed);
        virtualCamera.m_Lens.OrthographicSize = currentOrthosize;
    }

    private void MoveCamera()
    {
        moveDir = GameInput.Instance.GetMoveVectorNormalized() * moveSpeed * Time.deltaTime;
        transform.position += moveDir;
    }
}
