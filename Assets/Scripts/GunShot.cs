using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class GunShot : MonoBehaviour
{
    public Transform FirePoint;
    public GameObject BulletPrefab;
    public Light2D GunShotLight;
    public PlayerWeaponToggle isWeapon;
    public SpriteRenderer GunSprite;

    [Header("Sorting")]
    public string WeaponSortingLayer = "Weapons";
    public int WeaponSortingOrder = 11;

    [Header("Shoot Delay")]
    public float ShootDelay;
    bool CanShoot = true;

    [Header("Muzzle Flash")]
    public float FlashIntensity = 2f;
    public float FlashDuration = 0.07f;

    
    int _enabledFrame = -1;

    void OnEnable()
    {
        StopAllCoroutines();
        CanShoot = true;
        _enabledFrame = Time.frameCount; 
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    void Start()
    {
        GunShotLight.intensity = 0f;

        if (GunSprite != null)
        {
            if (!string.IsNullOrEmpty(WeaponSortingLayer))
                GunSprite.sortingLayerName = WeaponSortingLayer;
            GunSprite.sortingOrder = WeaponSortingOrder;
        }
    }

    void Update()
    {
        if (GunSprite != null) GunSprite.sortingOrder = WeaponSortingOrder;
        if (!GameState.CanShoot) return;

        
        if (_enabledFrame == Time.frameCount) return;

        if (Input.GetMouseButtonDown(0) && CanShoot)
        {
            Shoot();
        }
    }

    void LateUpdate()
    {
        if (GunSprite != null)
        {
            if (!string.IsNullOrEmpty(WeaponSortingLayer) && GunSprite.sortingLayerName != WeaponSortingLayer)
                GunSprite.sortingLayerName = WeaponSortingLayer;
            if (GunSprite.sortingOrder != WeaponSortingOrder)
                GunSprite.sortingOrder = WeaponSortingOrder;
        }
    }

    void Shoot()
    {
       
        CanShoot = GameState.IsTimeStopped;

        if (FirePoint == null || BulletPrefab == null) return;

        Vector3 mouse = Input.mousePosition;
        mouse.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 targetPos = Camera.main.ScreenToWorldPoint(mouse);

        var bulletObj = Instantiate(BulletPrefab, FirePoint.position, Quaternion.identity);
        var bullet = bulletObj.GetComponent<Bullet>();
        if (bullet != null) bullet.Init(targetPos, GameState.IsTimeStopped);

        if (GameState.IsTimeStopped && bullet != null)
        {
            GameState.FrozenBullets.Add(bullet);
        }

        bool w1Active = isWeapon != null && isWeapon.PlayerWeapon1 != null && isWeapon.PlayerWeapon1.activeInHierarchy;
        bool w2Active = isWeapon != null && isWeapon.PlayerWeapon2 != null && isWeapon.PlayerWeapon2.activeInHierarchy;
        bool w3Active = isWeapon != null && isWeapon.PlayerWeapon3 != null && isWeapon.PlayerWeapon3.activeInHierarchy;
        
        
        if (bullet != null)
        {
            bullet.playerWeapon = isWeapon;

            int fixedDamage = 1;
            if (w2Active) fixedDamage = Mathf.Max(1, bullet.MiniGunDamage); // 미니건
            else if (w1Active) fixedDamage = 1;                              // 1번 무기
            else if (bullet.TrillDamage > 0) fixedDamage = bullet.TrillDamage;

            bullet.SetDamage(fixedDamage);
        }

        StartCoroutine(MuzzleFlash());

        if (w1Active)
        {
            StartCoroutine(ShootCooldown1());
        }
        else if (w2Active)
        {
            StartCoroutine(ShootCooldown2());
        }
        else if (w3Active)
        {
            StartCoroutine(ShootCooldown3());
        }
        else
        {
            CanShoot = true;
        }
    }

    IEnumerator MuzzleFlash()
    {
        GunShotLight.intensity = FlashIntensity;
        yield return new WaitForSeconds(FlashDuration);
        GunShotLight.intensity = 0f;
    }

    IEnumerator ShootCooldown1()
    {
        yield return new WaitForSeconds(ShootDelay);
        CanShoot = true;
    }

    IEnumerator ShootCooldown2()
    {
        yield return null; 
        CanShoot = true;
    }
    IEnumerator ShootCooldown3()
    {
        yield return new WaitForSeconds(ShootDelay);
        CanShoot = true;
    }
}