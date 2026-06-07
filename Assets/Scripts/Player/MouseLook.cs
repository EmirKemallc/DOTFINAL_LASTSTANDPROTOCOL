using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Fare Hassasiyeti")]
    [SerializeField] private float sensitivity = 2f;
    [SerializeField] private float clampAngle = 85f;
    [SerializeField] private Transform cameraHolder;

    private float _xRotation;
    private bool _isDead;

    public void SetDead()
    {
        _isDead = true;
    }

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    { 
        if (_isDead) return;
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -clampAngle, clampAngle);

        cameraHolder.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}