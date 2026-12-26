using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed;
    public float CurSpeed;
    public int TrillDamage;
    public int MiniGunDamage;
    public PlayerWeaponToggle playerWeapon;
    // 데미지 팝업 프리팹
    [SerializeField] GameObject damagePopupPrefab;

    // 스나이퍼 전용 설정
    public bool IsSniper;                  // 스나이퍼 탄환 여부
    public int SniperDamage = 50;          // 스나이퍼 기본 데미지
    public int SniperPierceCount = 3;      // 관통 가능한 적 수

    Vector3 Dir;
    Vector3 StartPos;
    float MaxDistance;
    bool isFrozen = false;

    // 발사 시 고정되는 최종 데미지
    int _damage;

    void Awake()
    {
        CurSpeed = Speed;
    }

    public void Init(Vector3 target, bool startFrozen = false)
    {
        StartPos = transform.position;
        Dir = (target - StartPos).normalized;
        MaxDistance = Vector3.Distance(StartPos, target);
        isFrozen = startFrozen;

        
        if (_damage <= 0) _damage = ResolveDamageByWeapon();
    }

    
    public void InitSniper(Vector3 target, int damage, int pierceCount)
    {
        IsSniper = true;
        SniperDamage = Mathf.Max(1, damage);
        SniperPierceCount = Mathf.Max(0, pierceCount);
        Init(target, false);
        _damage = SniperDamage;
    }

  
    public void SetDamage(int value)
    {
        
        if (IsSniper)
        {
            _damage = Mathf.Max(1, SniperDamage);
            return;
        }
        _damage = Mathf.Max(1, value);
    }

    void Update()
    {
        if (isFrozen) return;

        transform.Translate(Dir * CurSpeed * Time.unscaledDeltaTime);

        if (Vector3.Distance(StartPos, transform.position) >= MaxDistance)
            Destroy(gameObject);
    }

    public void Freeze() { isFrozen = true; }
    public void Resume() { isFrozen = false; }

    void OnTriggerEnter2D(Collider2D collision)
    {
        var go = collision.gameObject;
        bool isEnemy = go.CompareTag("Enemy") || go.CompareTag("Boss");

        // Enemy/Boss에만 데미지 팝업 생성
        if (isEnemy && damagePopupPrefab != null)
        {
            Vector3 hitPos = collision.transform.position;
            int dmgToShow = _damage > 0 ? _damage : ResolveDamageByWeapon();

            var popupGo = Instantiate(damagePopupPrefab, hitPos, Quaternion.identity);
            var popup = popupGo.GetComponentInChildren<DamagePopup>();
            if (popup != null) popup.Show(dmgToShow);
        }

        // 스나이퍼 관통 처리: Enemy/Boss만 관통 카운트 소모, 다른 오브젝트는 즉시 파괴
        if (isEnemy && IsSniper && SniperPierceCount > 0)
        {
            SniperPierceCount--;
            if (SniperPierceCount <= 0)
                Destroy(gameObject);
        }
        else if (go.CompareTag("Boss") ||
                 go.CompareTag("Wall") ||
                 go.CompareTag("Enemy") ||
                 go.CompareTag("OBJ"))
        {
            Destroy(gameObject);
        }
    }


    int ResolveDamageByWeapon()
    {
        
        if (IsSniper) return Mathf.Max(1, SniperDamage);

        if (playerWeapon != null)
        {
            bool w1Active = playerWeapon.PlayerWeapon1 != null && playerWeapon.PlayerWeapon1.activeInHierarchy;
            bool w2Active = playerWeapon.PlayerWeapon2 != null && playerWeapon.PlayerWeapon2.activeInHierarchy;
            bool w3Active = playerWeapon.PlayerWeapon3 != null && playerWeapon.PlayerWeapon3.activeInHierarchy;

            if (w3Active) return Mathf.Max(1, SniperDamage);                        // 3번=스나이퍼
            if (w2Active) return MiniGunDamage > 0 ? MiniGunDamage : 1;             // 2번=미니건
            if (w1Active) return 1;                                                 // 1번=고정 1
        }

        // 폴백
        if (IsSniper) return Mathf.Max(1, SniperDamage);
        if (MiniGunDamage > 0) return MiniGunDamage;
        if (TrillDamage > 0) return TrillDamage;
        return 1;
    }
}

