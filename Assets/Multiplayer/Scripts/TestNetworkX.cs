using System;
using PurrNet;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Unity.Cinemachine;

public class TestNetworkX : NetworkIdentity
{
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private SyncVar<int> _health = new(100);
    [SerializeField] private GameObject _controlsPopup;
    [SerializeField] private CanvasGroup Popup_group;


    protected override void OnSpawned()
    {
        base.OnSpawned();
        _health.onChanged += OnChanged;
        OnChanged(_health.value);


        if (isOwner)
        {
            enabled = isOwner;

            GameObject LoadingCanvas = GameObject.FindWithTag("LoadingCanvas");
            if (LoadingCanvas != null)
            {
                LoadingCanvas.SetActive(false);
            }

            GameObject popup = GameObject.FindWithTag("Controls");
            if (popup != null)
            {
                Popup_group = popup.GetComponent<CanvasGroup>();
                if (Popup_group != null)
                {
                    Popup_group.alpha = 1f;
                    Popup_group.interactable = true;
                    Popup_group.blocksRaycasts = true;
                }

            }

            CinemachineCamera PlayerCamera = FindFirstObjectByType<CinemachineCamera>();
            if (PlayerCamera != null)
            {
                PlayerCamera.Follow = transform;
            }

            Cursor.lockState = CursorLockMode.Locked;

        }


        }
    

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
    }

    private void OnChanged(int newValue)
    {
        if (_healthText != null)
            _healthText.text = newValue.ToString();
    }


    [ServerRpc(requireOwnership: false)]

    public void TakeDamage(int damage)
    {
        _health.value -= damage;

        if (_health.value <= 0)
        {
            Destroy(gameObject);
        }
    }

}
