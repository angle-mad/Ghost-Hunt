using UnityEngine;

public class CameraHandlerHunter : CameraHandler
{
    [SerializeField] private Transform hunterpivot;

    [Header("CameraProperties")]
    public CameraProperties hunterCameraProperties;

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
    public new void SetPositionAgainstPlayer(float distanceToSide, float height, float distance)
    {
        hunterCameraProperties.normalX = distanceToSide;
        hunterCameraProperties.normalY = height;
        hunterCameraProperties.normalZ = -distance;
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
        float mouseScale = 1f;
#if UNITY_WEBGL && !UNITY_EDITOR
        mouseScale = 0.35f;
#endif

        _mouseX = Mathf.Clamp(Input.GetAxis("Mouse X"), -4f, 4f) * mouseScale;
        _mouseY = Mathf.Clamp(Input.GetAxis("Mouse Y"), -4f, 4f) * mouseScale;

        if (hunterCameraProperties.turnSmooth > 0)
        {
            _smoothX = Mathf.SmoothDamp(_smoothX, _mouseX, ref _smoothXVelocity, hunterCameraProperties.turnSmooth);
            _smoothY = Mathf.SmoothDamp(_smoothY, _mouseY, ref _smoothYVelocity, hunterCameraProperties.turnSmooth);
        }
        else
        {
            _smoothX = _mouseX;
            _smoothY = _mouseY;
        }

        _lookAngle += _smoothX * hunterCameraProperties.X_rot_speed;
        Quaternion targetRot = Quaternion.Euler(0, _lookAngle, 0);
        transform.rotation = targetRot;

        _titleAngle -= _smoothY * hunterCameraProperties.Y_rot_speed;
        _titleAngle = Mathf.Clamp(_titleAngle, hunterCameraProperties.minAngle, hunterCameraProperties.maxAngle);
        hunterpivot.localRotation = Quaternion.Euler(_titleAngle, 0, 0);
    }

    #endregion
}