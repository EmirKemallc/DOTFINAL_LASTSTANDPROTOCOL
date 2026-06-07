using UnityEngine;

public class DashMovement : MonoBehaviour
{
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("FOV")]
    [SerializeField] private float normalFov = 60f;
    [SerializeField] private float dashFov = 75f;
    [SerializeField] private float fovSpeed = 8f;
    
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip dashSound;

    private CharacterController _cc;
    private Camera _cam;
    private float _lastDashTime;
    private bool _isDashing;
    private Vector3 _dashDirection;
    private float _dashTimer;
    private int _maxDashes = 1;
    private int _currentDashes;
    private float _rechargeTime;

    public void ReduceCooldown(float amount) => dashCooldown = Mathf.Max(0.1f, dashCooldown - amount);

    public void AddExtraDash()
    {
        _maxDashes++;
        _currentDashes++;
    }

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _cam = Camera.main;
        _currentDashes = _maxDashes;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && CanDash())
        {
            Debug.Log("Current: " + _currentDashes + " Max: " + _maxDashes);
            StartDash();
        }

        if (_isDashing)
            PerformDash();

        if (_currentDashes < _maxDashes && Time.time >= _rechargeTime + dashCooldown)
        {
            _currentDashes++;
            _rechargeTime = Time.time;
        }

        UpdateFov();
    }

    private bool CanDash()
    {
        return _currentDashes > 0;
    }

    private void StartDash()
    {
        _lastDashTime = Time.time;
        _rechargeTime = Time.time;
        _currentDashes--;
        _isDashing = true;
        _dashTimer = dashDuration;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(x, 0f, z).normalized;
        _dashDirection = input.magnitude > 0 ? transform.TransformDirection(input) : transform.forward;
    }

    private void PerformDash()
    {
        if (dashSound != null)
        {
            audioSource.Stop();
            audioSource.clip = dashSound;
            audioSource.Play();
        }
        _dashTimer -= Time.deltaTime;
        _cc.Move(_dashDirection * dashSpeed * Time.deltaTime);

        if (_dashTimer <= 0f)
            _isDashing = false;
    }

    private void UpdateFov()
    {
        float targetFov = _isDashing ? dashFov : normalFov;
        _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFov, fovSpeed * Time.deltaTime);
    }
}