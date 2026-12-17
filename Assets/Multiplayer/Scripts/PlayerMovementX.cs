using UnityEngine;
using PurrNet;
using Unity.Cinemachine;

public class PlayerMovementX : NetworkIdentity
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _turnSpeed = 10f;
    [SerializeField] private bool _capFps = true;
    [SerializeField] private int _targetFps = 60;
    [SerializeField] private int _jumps = 2;
    [SerializeField] private CanvasGroup PopupGroup;

    private Rigidbody _rb;
    private Transform _cam;
    private bool _jumpPressed;

    private void Awake()
    {
        
        _rb = GetComponent<Rigidbody>();

        if (_capFps)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = _targetFps;
        }
        print(_jumps);
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();



        enabled = isOwner;

        if (_rb != null)
            _rb.isKinematic = !isOwner;

        if (!isOwner) return;

        if (Camera.main != null)
            _cam = Camera.main.transform;

        CinemachineCamera cineCam = FindFirstObjectByType<CinemachineCamera>();
        if (cineCam != null)
        {
            cineCam.GetComponent<CinemachineInputAxisController>().enabled = false;

        }
    }

    private void Update()
    {
        if (!isOwner) return;

        if (Input.GetKeyDown(KeyCode.Space) && _jumps > 0)
        {
            _jumpPressed = true;
            _jumps -= 1;
            print(_jumps);
        }

    }

    private void FixedUpdate()
    {
        if (!isOwner || _rb == null || _rb.isKinematic || Cursor.lockState != CursorLockMode.Locked) return;

        if (_cam == null && Camera.main != null)
            _cam = Camera.main.transform;

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        if (_cam != null)
        {
            forward = _cam.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude > 0.0001f)
                forward.Normalize();

            right = _cam.right;
            right.y = 0f;
            if (right.sqrMagnitude > 0.0001f)
                right.Normalize();
        }

        float moveZ = Input.GetAxisRaw("Vertical");
        float moveX = Input.GetAxisRaw("Horizontal");

        Vector3 dir = forward * moveZ + right * moveX;
        if (dir.sqrMagnitude > 1f)
            dir.Normalize();

        _rb.linearVelocity = new Vector3(dir.x * _speed, _rb.linearVelocity.y, dir.z * _speed);

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            Quaternion nextRot = Quaternion.Slerp(_rb.rotation, targetRot, _turnSpeed * Time.fixedDeltaTime);
            _rb.MoveRotation(nextRot);
        }

        if (_jumpPressed)
        {
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            _jumpPressed = false;
        
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            _jumps = 2;
            print(_jumps);
        }



    }
}