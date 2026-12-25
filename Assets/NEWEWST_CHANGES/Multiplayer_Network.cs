using PurrNet;
using TMPro;
using UnityEngine;
using KeyMouse.MoHide;

public class MultiplayerNetwork : NetworkIdentity
{
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private HidingCharacter hidingCharacter;
    [SerializeField] private Hunter hunterScript;
    [SerializeField] private Player playerScript;
    [SerializeField] private CameraHandler cameraHandler;
    [SerializeField] private GameObject cameraHolder;
    [SerializeField] private GameObject Playerbody;

    [SerializeField] private SyncVar<bool> _isDead = new(false);
    [SerializeField] private SyncVar<int> _health = new(100);
    [SerializeField] private GameObject _controlsPopup;
    [SerializeField] private CanvasGroup Popup_group;
    [SerializeField] private SyncVar<bool> _isHunter = new(false);





    protected override void OnSpawned()
    {
        base.OnSpawned();

        if (isServer && isOwner)
        {
            _isHunter.value = true;
        }

        _health.onChanged += OnChanged;
        OnChanged(_health.value);

        _isDead.onChanged += OnDeadChanged;
        OnDeadChanged(_isDead.value);

        if (hidingCharacter != null)
            hidingCharacter.enabled = isOwner && !_isDead.value;

        if (hunterScript != null)
            hunterScript.enabled = isOwner && !_isDead.value;

        if (playerScript != null)
            playerScript.enabled = isOwner && !_isDead.value;

        if (cameraHandler != null)
            cameraHandler.enabled = isOwner;

        if (cameraHolder != null)
            cameraHolder.SetActive(isOwner);

        if (isOwner)
        {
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

            if (cameraHandler != null)
                cameraHandler.Target = transform;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        _health.onChanged -= OnChanged;
        _isDead.onChanged -= OnDeadChanged;
    }

    private void OnChanged(int newValue)
    {
        if (_healthText != null)
            _healthText.text = newValue.ToString();
    }

    private void OnDeadChanged(bool dead)
    {
        if (!dead) return;

        Debug.Log("Player died. Disabling player and disguise.");

        if (hidingCharacter != null)
            hidingCharacter.HideOnDeathObserversRpc();

        if (Playerbody != null)
            Playerbody.SetActive(false);

        if (hidingCharacter != null)
            hidingCharacter.enabled = false;

        if (hunterScript != null)
            hunterScript.enabled = false;

        if (playerScript != null)
            playerScript.enabled = false;
    }

    [ServerRpc(requireOwnership: false)]
    public void TakeDamage(int damage = 25)
    {
        if (_isDead.value)
            return;

        _health.value -= damage;

        if (_health.value <= 0)
        {
            _isDead.value = true;
        }
    }
}