using System;
using PurrNet;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Unity.Cinemachine;

public class TestNetworkX : NetworkIdentity
{
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private SyncVar<int> _health = new(100, ownerAuth: true);
 
    private void Awake()
    {
        _health.onChanged += OnChanged;
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();

        if (isOwner)
        {
            GameObject LoadingCanvas = GameObject.FindWithTag("LoadingCanvas");
            if (LoadingCanvas != null)
            {
                LoadingCanvas.SetActive(false);
            }

            CinemachineCamera PlayerCamera = FindFirstObjectByType<CinemachineCamera>();
            if (PlayerCamera != null)
            {
                PlayerCamera.Follow = transform;
            }

            Cursor.lockState = CursorLockMode.Locked;
        }

        enabled = isOwner;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _health.onChanged -= OnChanged;
    }

    private void OnChanged(int newValue)
    {
        _healthText.text = newValue.ToString();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            TakeDamage(10);
        }
    }

    private void TakeDamage(int damage)
    {
        _health.value -= damage;

        if (_health.value <= 0)
        {
            _health.value = 0;
            Destroy(gameObject);
        }
    }

}
