using UnityEngine;

public class CameraHandlerHunter : MonoBehaviour
{
    public Transform Target;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform pivot;

    [Header("CameraProperties")]
    public CameraProperties CameraProperties;

    [Header("Camera parameters")]
    private float _delta;
    private float _mouseX;
    private float _mouseY;
    private float _smoothX;
    private float _smoothY;
    private float _smoothXVelocity;
    private float _smoothYVelocity;
    private float _lookAngle;
    private float _titleAngle;

    #region Assigning
    public void SetPositionAgainstPlayer(float distanceToSide, float height, float distance)
    {
        CameraProperties.normalX = distanceToSide;
        CameraProperties.normalY = height;
        CameraProperties.normalZ = -distance;
    }
    #endregion

    #region Camera movement
    void Update()
    {
        if (Target != null)
            CameraUpdate();
    }

    private void CameraUpdate()
    {
        _delta = Time.deltaTime;
        HandlePosition();
        HandleRotation();
    }

    private void HandlePosition()
    {
        transform.position = Target.position;
    }

    private void HandleRotation()
    {
        _mouseX = Input.GetAxis("Mouse X");
        _mouseY = Input.GetAxis("Mouse Y");
        if (CameraProperties.turnSmooth > 0)
        {
            _smoothX = Mathf.SmoothDamp(_smoothX, _mouseX, ref _smoothXVelocity, CameraProperties.turnSmooth);
            _smoothY = Mathf.SmoothDamp(_smoothY, _mouseY, ref _smoothYVelocity, CameraProperties.turnSmooth);
        }
        else
        {
            _smoothX = _mouseX;
            _smoothY = _mouseY;
        }

        _lookAngle += _smoothX * CameraProperties.X_rot_speed;
        Quaternion targetRot = Quaternion.Euler(0, _lookAngle, 0);
        transform.rotation = targetRot;

        _titleAngle -= _smoothY * CameraProperties.Y_rot_speed;
        _titleAngle = Mathf.Clamp(_titleAngle, CameraProperties.minAngle, CameraProperties.maxAngle);
        pivot.localRotation = Quaternion.Euler(_titleAngle, 0, 0);
    }

    #endregion

}