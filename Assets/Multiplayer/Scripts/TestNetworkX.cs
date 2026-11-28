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
    [SerializeField] private CinemachineCamera CameraObject;

    private void Awake()
    {
        _health.onChanged += OnChanged;
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();

        if (isOwner)
        {
            CameraObject.transform.SetParent(null); // detach so it doesn't ride on the cube
            CameraObject.gameObject.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            CameraObject.gameObject.SetActive(false);
        }

        enabled = isOwner;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _health.onChanged -= OnChanged;

        // the detached camera won't be destroyed with the cube, so clean it up
        if (CameraObject != null) Destroy(CameraObject.gameObject);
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
