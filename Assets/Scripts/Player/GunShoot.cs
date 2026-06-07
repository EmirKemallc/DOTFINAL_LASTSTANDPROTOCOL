using UnityEngine;

public class GunShoot : MonoBehaviour
{
    [Header("Sekme")]
    [SerializeField] private float recoilAmount = 5f;
    [SerializeField] private float recoilSpeed = 10f;

    [Header("Mermi")]
    [SerializeField] private int magazineSize = 12;
    [SerializeField] private int totalAmmo = 12; 
    [SerializeField] private float reloadTime = 1.5f;
    [SerializeField] private float fireRate = 0.3f;
    

    [Header("Hasar")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float range = 50f;
    
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip reloadSound;

    private int _currentAmmo;
    private int _currentTotalAmmo;
    private bool _isReloading;
    private Camera _cam;
    private float _lastFireTime;
    private Quaternion _originalRotation;
    private bool _isRecoiling;
    private int _magazineCount = 1;



    public int CurrentAmmo => _currentAmmo;
    public int TotalAmmo => _currentTotalAmmo;
    public bool IsReloading => _isReloading;
    private bool _killAmmo;
    private int _killAmmoAmount;

    public void AddDamage(float amount) => damage += amount;
    public void SetKillAmmo(bool active, int amount)
    {
        _killAmmo = active;
        _killAmmoAmount = amount;
    }
    
    public void OnEnemyKilled()
    {
        if (_killAmmo)
            _currentTotalAmmo += _killAmmoAmount;
    }

    private void Awake()
    {
        _cam = Camera.main;
        _currentAmmo = magazineSize;
        _currentTotalAmmo = totalAmmo;
    }
    private void Start()
    {
        _originalRotation = transform.localRotation;
    }


    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && CanFire())
            Shoot();

        if (Input.GetKeyDown(KeyCode.R) && CanReload())
            StartCoroutine(Reload());
        if (_isRecoiling)
        {
            transform.localRotation = Quaternion.Lerp(
                transform.localRotation,
                _originalRotation,
                recoilSpeed * Time.deltaTime
            );

            if (Quaternion.Angle(transform.localRotation, _originalRotation) < 0.1f)
                _isRecoiling = false;
        }
    }

    private bool CanFire()
    {
        return !_isReloading && _currentAmmo > 0 && Time.time >= _lastFireTime + fireRate;
    }

    private bool CanReload()
    {
        return !_isReloading && _currentAmmo < magazineSize && _currentTotalAmmo > 0;
    }

    private void Shoot()
    {
        if (shootSound != null)
            audioSource.PlayOneShot(shootSound);
        _lastFireTime = Time.time;
        _currentAmmo--;
        Debug.Log($"Ateş etti! Mermi: {_currentAmmo}/{_currentTotalAmmo}");

        Ray ray = _cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        int layerMask = ~LayerMask.GetMask("Player", "EnemyAttack");

        if (Physics.Raycast(ray, out RaycastHit hit, range, layerMask))
        {
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }

        if (_currentAmmo <= 0 && _currentTotalAmmo > 0)
            StartCoroutine(Reload());
       
        transform.localRotation = Quaternion.Euler(-recoilAmount, 0f, 0f);
        _isRecoiling = true;
    }

    private System.Collections.IEnumerator Reload()
    {
        if (reloadSound != null)
            audioSource.PlayOneShot(reloadSound);   
        _isReloading = true;
        Debug.Log("Şarjör dolduruluyor...");
        yield return new WaitForSeconds(reloadTime);

        int needed = magazineSize - _currentAmmo;
        int take = Mathf.Min(needed, _currentTotalAmmo);
        _currentAmmo += take;
        _currentTotalAmmo -= take;
        _isReloading = false;
        Debug.Log("Şarjör dolu: {_currentAmmo}/{_currentTotalAmmo}");
    }

    public void AddAmmo(int amount)
    {
        _currentTotalAmmo += amount;
    }

    public void UpgradeMagazineSize(int amount)
    {
        _magazineCount += amount;
        _currentTotalAmmo += magazineSize * amount;
    }
    public void RefillAmmo()
    {
        _currentTotalAmmo = _currentTotalAmmo + magazineSize - _currentAmmo;
        _currentAmmo = magazineSize;
    }
}