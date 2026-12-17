using UnityEngine;
using UnityEngine.Events;

namespace KeyMouse.MoHide
{

    public class Hunter : MonoBehaviour
    {
        [Header("Current object")]
        public Transform currentObject;
        private Transform _hoveredObject;

        [Header("Main character")]
        [SerializeField] private GameObject Character;

        [Header("Camera")]
        [SerializeField] private CameraHandler cameraHandler;
        [SerializeField] private Transform CameraTransform;

        [Header("Charcter camera offset")]
        [SerializeField] private float CameraDistance = 2.4f;
        [SerializeField] private float CameraHeight = 0.75f;
        [SerializeField] private float CameraSideDistance = 0.75f;


        #region Initializing
        private void Start()
        {
            SetCameraParameters(currentObject.gameObject);
        }
        #endregion

        #region Camera
        private void SetCameraParameters(GameObject targetObject, HideObject hideObject = null)
        {
            // Set camera target
            cameraHandler.Target = targetObject.transform;

            // Set camera offsets
            Vector3 camOffset = Vector3.zero;
            if (hideObject != null)
                camOffset = new Vector3(hideObject.CameraSideDistance, hideObject.CameraHeight, hideObject.CameraDistance);
            else
                camOffset = new Vector3(CameraSideDistance, CameraHeight, CameraDistance);

            cameraHandler.SetPositionAgainstPlayer(camOffset.x, camOffset.y, camOffset.z);
        }
        #endregion

    }

}