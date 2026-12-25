using PurrNet;
using UnityEngine;
using UnityEngine.Events;

namespace KeyMouse.MoHide
{
    public class HidingCharacter : NetworkBehaviour
    {
        [Header("Current object")]
        public Transform currentObject;
        private Transform _hoveredObject;
        private GameObject disguiseObject;

        [Header("Main character")]
        [SerializeField] private GameObject Character;

        [Header("Camera")]
        [SerializeField] private CameraHandler cameraHandler;
        [SerializeField] private Transform CameraTransform;

        [Header("Character camera offset")]
        [SerializeField] private float CameraDistance = 2.4f;
        [SerializeField] private float CameraHeight = 0.75f;
        [SerializeField] private float CameraSideDistance = 0.75f;

        [Header("Transformation parameters")]
        [SerializeField] private KeyCode TransformationKey = KeyCode.Mouse0;
        [SerializeField] private KeyCode TransformationIntoPlayerKey = KeyCode.Q;
        [SerializeField] private KeyCode freezeRotationKey = KeyCode.F;
        [Space]
        [Min(0), SerializeField] private float TransformationDistance = 20;
        public bool BlockTransformation { private get; set; }

        [Header("Effects")]
        [SerializeField] private GameObject TransformationEffect;
        [SerializeField] private Vector3 transformationOffset;
        [SerializeField] private float transformationDuration;
        [Space]
        [SerializeField] private Material selectionEffectMaterial;

        [Header("Events")]
        [SerializeField] private UnityEvent OnTransform;

        private float _syncTimer;
        private const float SyncInterval = 0.05f;

        private void Start()
        {
            if (isOwner && currentObject != null)
                SetCameraParameters(currentObject.gameObject);
        }

        private void Update()
        {
            if (!isOwner) return;

            TransformationRay();

            if (Input.GetKeyDown(TransformationIntoPlayerKey))
                RequestTurnBackServerRpc();

            if (currentObject != null && Character != null && currentObject != Character.transform)
            {
                _syncTimer += Time.deltaTime;
                if (_syncTimer >= SyncInterval)
                {
                    _syncTimer = 0f;
                    SyncPropTransformServerRpc(currentObject.position, currentObject.rotation);
                }
            }
        }

        private void SetCharacterVisualsVisible(bool visible)
        {
            if (Character == null) return;

            Renderer[] renderers = Character.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].enabled = visible;
        }

        private void ClearSelectionEffectsOnObject(GameObject obj)
        {
            if (obj == null) return;

            HideObject hideComp = obj.GetComponent<HideObject>();
            if (hideComp != null)
                hideComp.DestroySelectEffect();

            for (int i = obj.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = obj.transform.GetChild(i);
                if (child != null && child.name == "Selection effect")
                    Destroy(child.gameObject);
            }
        }

        #region Ray
        private void TransformationRay()
        {
            if (BlockTransformation || CameraTransform == null) return;

            if (Physics.Raycast(CameraTransform.position, CameraTransform.forward, out RaycastHit hit, TransformationDistance))
            {
                HideObject hoveredHideObject = hit.transform.GetComponentInParent<HideObject>();
                bool isOtherPlayerProp = hoveredHideObject != null &&
                    (hoveredHideObject.IsPlayerDisguise || hoveredHideObject.GetComponentInParent<HidingCharacter>() != null);

                if (hoveredHideObject != null && !isOtherPlayerProp && hoveredHideObject.transform != currentObject)
                {
                    if (_hoveredObject != hoveredHideObject.transform)
                    {
                        if (_hoveredObject != null)
                        {
                            HideObject prevHovered = _hoveredObject.GetComponent<HideObject>();
                            if (prevHovered != null)
                                prevHovered.DestroySelectEffect();
                        }

                        hoveredHideObject.SpawnSelectEffect(selectionEffectMaterial);
                        _hoveredObject = hoveredHideObject.transform;
                    }

                    if (Input.GetKeyDown(TransformationKey))
                    {
                        Vector3 spawnPos = currentObject != null ? currentObject.position : transform.position;
                        Quaternion spawnRot = currentObject != null ? currentObject.rotation : transform.rotation;
                        RequestTransformServerRpc(hoveredHideObject.gameObject.name, spawnPos, spawnRot);
                    }
                }
                else
                {
                    ResetHoverObject();
                }
            }
            else
            {
                ResetHoverObject();
            }
        }

        private void ResetHoverObject()
        {
            if (_hoveredObject != null)
            {
                HideObject prevHovered = _hoveredObject.GetComponent<HideObject>();
                if (prevHovered != null)
                    prevHovered.DestroySelectEffect();

                _hoveredObject = null;
            }
        }
        #endregion

        #region Networked Transformation & Position Sync
        [ServerRpc(requireOwnership: true)]
        private void SyncPropTransformServerRpc(Vector3 pos, Quaternion rot)
        {
            SyncPropTransformObserversRpc(pos, rot);
        }

        [ObserversRpc]
        private void SyncPropTransformObserversRpc(Vector3 pos, Quaternion rot)
        {
            if (isOwner) return;

            if (currentObject != null && Character != null && currentObject != Character.transform)
            {
                currentObject.position = pos;
                currentObject.rotation = rot;
            }
        }

        [ServerRpc(requireOwnership: true)]
        private void RequestTransformServerRpc(string propName, Vector3 spawnPos, Quaternion spawnRot)
        {
            ApplyTransformObserversRpc(propName, spawnPos, spawnRot);
        }

        [ObserversRpc]
        private void ApplyTransformObserversRpc(string propName, Vector3 spawnPos, Quaternion spawnRot)
        {
            GameObject targetObject = GameObject.Find(propName);
            if (targetObject == null)
            {
                Debug.LogWarning($"Could not find prop named '{propName}' on this client.");
                return;
            }

            ClearSelectionEffectsOnObject(targetObject);

            if (_hoveredObject != null && _hoveredObject.gameObject == targetObject)
                _hoveredObject = null;

            Transform previousObject = currentObject;
            Vector3 velocity = Vector3.zero;

            if (previousObject != null)
            {
                ClearSelectionEffectsOnObject(previousObject.gameObject);

                Rigidbody prevRb = previousObject.GetComponent<Rigidbody>();
                if (prevRb != null)
                    velocity = prevRb.linearVelocity;

                if (previousObject.gameObject != Character)
                    previousObject.gameObject.SetActive(false);
            }

            GameObject clonedObject = Instantiate(targetObject, spawnPos, spawnRot);
            clonedObject.transform.SetParent(transform);
            disguiseObject = clonedObject;

            ClearSelectionEffectsOnObject(clonedObject);

            HideObject hideObject = clonedObject.GetComponent<HideObject>();
            if (hideObject != null)
            {
                hideObject.IsPlayerDisguise = true;
                hideObject.enabled = false;
            }

            Rigidbody newRb = clonedObject.GetComponent<Rigidbody>();

            if (isOwner)
            {
                SetCameraParameters(clonedObject, hideObject);
                if (hideObject != null)
                {
                    hideObject.enabled = true;
                    hideObject.InitializeHideObject(CameraTransform, freezeRotationKey, true);
                }

                if (newRb != null)
                    newRb.linearVelocity = velocity;
            }
            else
            {
                if (newRb != null)
                    newRb.isKinematic = true;
            }

            currentObject = clonedObject.transform;

            SetCharacterVisualsVisible(false);

            InstantiateTransformationEffect(clonedObject.transform.position);
            OnTransform?.Invoke();
        }

        [ServerRpc(requireOwnership: true)]
        private void RequestTurnBackServerRpc()
        {
            Vector3 lastPos = currentObject != null ? currentObject.position : transform.position;
            ApplyTurnBackObserversRpc(lastPos);
        }

        [ObserversRpc]
        private void ApplyTurnBackObserversRpc(Vector3 lastPos)
        {
            if (Character == null || currentObject == Character.transform)
                return;

            Transform previousObject = currentObject;

            if (previousObject != null)
            {
                lastPos = previousObject.position;
                ClearSelectionEffectsOnObject(previousObject.gameObject);
                Destroy(previousObject.gameObject);
                disguiseObject = null;
            }

            CharacterController cc = Character.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            Rigidbody rb = Character.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.position = lastPos;
                rb.linearVelocity = Vector3.zero;
            }

            Character.transform.position = lastPos;

            if (cc != null) cc.enabled = true;

            SetCharacterVisualsVisible(true);

            if (isOwner)
                SetCameraParameters(Character);

            currentObject = Character.transform;

            InstantiateTransformationEffect(Character.transform.position);
            OnTransform?.Invoke();
        }
        #endregion

        [ServerRpc(requireOwnership: true)]
        public void ClearPropServerRpc()
        {
            ClearPropObserversRpc();
        }

        [ObserversRpc]
        private void ClearPropObserversRpc()
        {
            if (Character != null && currentObject != null &&
                currentObject != Character.transform)
            {
                Destroy(currentObject.gameObject);
                disguiseObject = null;

                currentObject = Character.transform;
            }
        }

        [ServerRpc(requireOwnership: true)]
        public void HideOnDeathServerRpc()
        {
            HideOnDeathObserversRpc();
        }

        [ObserversRpc]
        public void HideOnDeathObserversRpc()
        {
            Debug.Log("HideOnDeathObserversRpc received.");

            if (disguiseObject != null)
                disguiseObject.SetActive(false);

            if (Character != null)
                Character.SetActive(false);
        }

        #region Camera
        private void SetCameraParameters(GameObject targetObject, HideObject hideObject = null)
        {
            if (cameraHandler == null || targetObject == null) return;

            cameraHandler.Target = targetObject.transform;

            Vector3 camOffset = hideObject != null
                ? new Vector3(hideObject.CameraSideDistance, hideObject.CameraHeight, hideObject.CameraDistance)
                : new Vector3(CameraSideDistance, CameraHeight, CameraDistance);

            cameraHandler.SetPositionAgainstPlayer(camOffset.x, camOffset.y, camOffset.z);
        }
        #endregion

        #region Transformation effect
        private void InstantiateTransformationEffect(Vector3 effectPosition)
        {
            if (TransformationEffect != null)
                Destroy(Instantiate(TransformationEffect, effectPosition + transformationOffset, Quaternion.identity), transformationDuration);
        }
        #endregion
    }
}