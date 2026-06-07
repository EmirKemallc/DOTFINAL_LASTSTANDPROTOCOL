using UnityEngine;
using System.Collections;

public class BossAttack : MonoBehaviour
{
    [Header("Zıplama")]
    [SerializeField] private float jumpInterval = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Shockwave")]
    [SerializeField] private GameObject shockwavePrefab;
    [SerializeField] private float shockwaveDuration = 2f;
    
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip shockwaveSound;

    private Rigidbody _rb;
    private UnityEngine.AI.NavMeshAgent _agent;
    private bool _isGrounded = true;
    private bool _hasLanded = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    private void Start()
    {
        StartCoroutine(JumpRoutine());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !_isGrounded)
        {
            _isGrounded = true;
            SpawnShockwave();

            if (!_hasLanded)
            {
                _hasLanded = true;
                CameraShake.Instance.Shake(0.4f, 0.3f);
            }
        }
    }

    private IEnumerator JumpRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(jumpInterval);
            _agent.enabled = false;
            _isGrounded = false;
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
            yield return new WaitForSeconds(3f);
            _agent.enabled = true;
        }
    }

    private void SpawnShockwave()
    {
        if (shockwaveSound != null)
            audioSource.PlayOneShot(shockwaveSound);
        Ray ray = new Ray(transform.position, Vector3.down);
        float groundY = 0.5f;

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, LayerMask.GetMask("Ground")))
            groundY = hit.point.y + 0.5f;

        Vector3 pos = new Vector3(transform.position.x, groundY, transform.position.z);
        GameObject wave = Instantiate(shockwavePrefab, pos, Quaternion.identity);
        Destroy(wave, shockwaveDuration);
    }
}