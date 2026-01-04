using UnityEngine;
using UnityEngine.InputSystem;

public class TankMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody tankRigidbody;
    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private float rotationSpeed = 120;

    [Header("Wheel Settings")] 
    [SerializeField] private GameObject[] leftWheels;
    [SerializeField] private GameObject[] rightWheels;
    [SerializeField] private float wheelRotationSpeed = 200;
    
    [Header("TankHead Settings")]
    [SerializeField] private bool tankHeadRotationEnabled = true;
    [SerializeField] private Transform tankHead;
    [SerializeField] private float tankHeadRotationSpeed = 90;
    
    [Header("Input Settings")]
    [SerializeField] private InputActionReference tankMoveInput;
    [SerializeField] private InputActionReference tankRotateInput;
    [SerializeField] private InputActionReference tankHeadRotationInput;

    private float _moveInput;
    private float _rotationInput;
    private float _headRotationInput;
    private float _rotation;
    private float _wheelRotation;

    private Vector3 _moveDirection;
    private Quaternion _turnDirection;

    private void Update()
    {
        GetInputs();
        RotateWheels();
        if(tankHeadRotationEnabled)
        {
            RotateTankHead();
        }
    }

    private void FixedUpdate()
    {
        Move();
        RotateTankBody();
    }

    private void GetInputs()
    {
        _moveInput = tankMoveInput.action.ReadValue<float>();
        _rotationInput = tankRotateInput.action.ReadValue<float>();
        _headRotationInput = tankHeadRotationInput.action.ReadValue<float>();
    }

    private void Move()
    {
        _moveDirection = transform.forward * (_moveInput * moveSpeed * Time.fixedDeltaTime);
        tankRigidbody.MovePosition(tankRigidbody.position + _moveDirection);
    }

    private void RotateTankBody()
    {
        _rotation = _rotationInput * rotationSpeed * Time.fixedDeltaTime;
        _turnDirection = Quaternion.Euler(0, _rotation, 0);
        tankRigidbody.MoveRotation(tankRigidbody.rotation * _turnDirection);
    }

    private void RotateWheels()
    {
        _wheelRotation = _moveInput * wheelRotationSpeed * Time.deltaTime;

        RotateWheels(leftWheels);
        RotateWheels(rightWheels, true);
    }

    private void RotateWheels(GameObject[] wheels, bool inverseRotation = false)
    {
        foreach (var wheel in wheels)
        {
            if (wheel)
            {
                wheel.transform.Rotate(
                    _wheelRotation - ((inverseRotation) ? -1 : 1) * _rotationInput * wheelRotationSpeed *
                    Time.deltaTime, 0, 0f);
            }
        }
    }

    private void RotateTankHead()
    {
        tankHead.transform.Rotate(Vector3.up, _headRotationInput * wheelRotationSpeed * Time.deltaTime);
    }
}