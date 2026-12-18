using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Shooterobstacles : Obstacle, IMimicable
{
    [Header("Aggro Settings")]
    public float aggroSpeed = 7f;
    public float minRange = 0.5f;
    public float buffer = 0.5f;

    public Transform target;
    private PlayerController playerController;
    private bool inRange;
    public bool tryShoot = true;

    private GameObject activeProjectile;

    [SerializeField] private GameObject Halo;

    [Header("Shooter Settings")]
    [SerializeField] private GameObject projectilePrefab;
    private float nextFireTime;
    [SerializeField] private float shootingRate;

    void Awake()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            playerController = player.GetComponent<PlayerController>();
        }
        else
        {
            CustomDebug.LogMessage("Shooterobstacles: No GameObject with tag 'Player' found!");
        }
    }

    // Runs every frame no matter what state the obstacle is in
    void LateUpdate()
    {
        UpdateHalo();
    }

    private void UpdateHalo()
    {
        if (Halo == null) return;

        // Unity's == returns true for destroyed objects too
        bool shotInScene = activeProjectile != null;
        bool shouldShow = !shotInScene;

        if (Halo.activeSelf != shouldShow)
            Halo.SetActive(shouldShow);
    }

    protected override void HandleMovement()
    {
        if (inRange && target != null)
        {
            Vector2 currentPosition = transform.position;
            Vector2 toTarget = (Vector2)target.position - currentPosition;
            float distance = toTarget.magnitude;

            if (distance > minRange + buffer)
            {
                Vector2 direction = toTarget.normalized;
                rb.MovePosition(currentPosition + (direction * aggroSpeed * Time.deltaTime));
                ShootingStance();
            }
            else if (distance < minRange - buffer && distance > 0)
            {
                Vector2 direction = -toTarget.normalized;
                rb.MovePosition(currentPosition + (direction * aggroSpeed * Time.deltaTime));
                ShootingStance();
            }
            else
            {
                ShootingStance();
            }
        }
        else if (!inRange)
        {
            Halt(false);
            base.HandleMovement();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            inRange = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            inRange = false;
            tryShoot = true;
            CustomDebug.LogMessage("Not inrange");
        }
    }

    private void ShootingStance()
    {
        Halt(true);
        if (CanFire())
            Fire();
    }

    void Halt(bool halt)
    {
        if (halt)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    public void CopyStateFrom(IMimicable other)
    {
    }

    private bool CanFire()
    {
        return Time.time >= nextFireTime && activeProjectile == null;
    }

    private void Fire()
    {
        if (projectilePrefab == null)
        {
            CustomDebug.LogMessage("Shooterobstacles: No projectile prefab assigned!");
            return;
        }

        nextFireTime = Time.time + shootingRate;
        activeProjectile = Instantiate(projectilePrefab, transform.position, transform.rotation);
        activeProjectile.GetComponent<IMimicable>()?.CopyStateFrom(this);
        UpdateHalo(); // hide immediately on fire
    }
}