using UnityEngine;
using UnityEngine.AI;

public class KickAttack : MonoBehaviour
{
    [Header("Kick")]
    [SerializeField] private float kickForce = 15f;
    [SerializeField] private float kickUpForce = 5f;
    [SerializeField] private float kickRange = 2f;
    [SerializeField] private float kickCooldown = 0.5f;
    [SerializeField] private float agentDisableDuration = 3f;
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip kickSound;

    private Camera _cam;
    private float _lastKickTime;
    public void AddKickForce(float amount) => kickForce += amount;
    private void Awake()
    {
        _cam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && CanKick())
            PerformKick();
    }

    private bool CanKick()
    {
        return Time.time >= _lastKickTime + kickCooldown;
    }

    private void PerformKick()
    {
        _lastKickTime = Time.time;

        Ray ray = new Ray(transform.position, transform.forward);
        int layerMask = ~LayerMask.GetMask("EnemyAttack");

        if (!Physics.Raycast(ray, out RaycastHit hit, kickRange, layerMask)) return;

        Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
        EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
        NavMeshAgent agent = hit.collider.GetComponent<NavMeshAgent>();

        if (rb == null) return;
        
        if (hit.collider.GetComponent<BossAttack>() != null) return;
        
        if (agent != null) 
            StartCoroutine(DisableAgentTemporarily(agent, rb));

        if (kickSound != null)
            audioSource.PlayOneShot(kickSound);
        Vector3 kickDirection = (hit.collider.transform.position - transform.position).normalized;
        Vector3 kickVelocity = kickDirection * kickForce + Vector3.up * kickUpForce;
        rb.AddForce(kickVelocity, ForceMode.Impulse);

        if (enemy != null)
            enemy.IsKicked = true;
    }

    private System.Collections.IEnumerator DisableAgentTemporarily(NavMeshAgent agent, Rigidbody rb)
    {
        //burda amaç tekme attığımızda navmeshten kaynaklı düşman çıkıntılardan aşağı düşemiyor o yüzden tekme sırasında navmeshi kapatıyoruz
        agent.enabled = false;
        yield return new WaitForSeconds(agentDisableDuration);
    
        while (rb != null && !rb.IsSleeping() && rb.linearVelocity.magnitude > 2f)
            yield return null;

        if (agent != null) agent.enabled = true;
    }
}