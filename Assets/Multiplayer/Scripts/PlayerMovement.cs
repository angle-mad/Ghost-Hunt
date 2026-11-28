using PurrNet;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : NetworkIdentity
{

    private InputSystem_Actions controls;

    [SerializeField] private float _speed = 3f;

    protected override void OnSpawned()
    {
        base.OnSpawned();

        enabled = isOwner;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardinput = moveInput.y;
        transform.Translate(Vector3.forward * forwardinput * _speed * Time.deltaTime);

    }
}
