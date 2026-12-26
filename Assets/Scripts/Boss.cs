using System.Collections;
using UnityEngine;
using System; // 추가

public class Boss : MonoBehaviour
{
    [Header("Boss Stats")]
    [SerializeField] int MaxHealth;
    public int CurrentHealth;
    Animator Anim;

    // HP 변경 이벤트 추가
    public event Action<int, int> OnHealthChanged;

    [Header("Animation")]
    [SerializeField] string HitTriggerName = "Hit";      
    [SerializeField] string DieTriggerName = "IsDie";    
    [SerializeField] float DeathDestroyDelay = 3f;       // 사망 애니 재생 후 파괴 딜레이

    [Header("Refs")]
    public Player p;                           
    [SerializeField] GameObject EnemyBullet;   // Bullet_Enemy 프리팹
    [SerializeField] Transform FirePoint;      // 총구

    [Header("Barrage Settings")]
    [SerializeField] int BulletsPerBurst;      
    [SerializeField] float SpreadDeg;          // 퍼짐 각도
    [SerializeField] float BulletSpeed;
    [SerializeField] float AimDistance;        // Init에 전달할 목표 거리
    [SerializeField] float BurstInterval;      // 버스트 사이 딜레이

    [Header("Flip")]
    [SerializeField] bool FlipWithScale = true;                 
    [SerializeField] bool DisableFlipWhenPlayerSkill = true;   
    bool FacingLeft;
    Coroutine BarrageCo;

    void Start()
    {
        Anim = GetComponent<Animator>(); // Animator 캐시

        CurrentHealth = Mathf.Clamp(CurrentHealth <= 0 ? MaxHealth : CurrentHealth, 0, MaxHealth);

        if (EnemyBullet == null)
            Debug.LogWarning("Boss: enemyBullet 프리팹이 비어 있습니다.");

        // 초기 HP 브로드캐스트
        RaiseHealthChanged();

        if (BarrageCo != null) return;
        BarrageCo = StartCoroutine(BarrageLoop());
    }

    void Update()
    {
        UpdateFlip();
        //UpdateFirePointActive(); // 총구 활성/비활성만 처리 시 사용
    }

    void UpdateFlip()//플립 처리
    {
        if (p == null) return;
        if (DisableFlipWhenPlayerSkill && IsPlayerUsingSkill()) return;

        bool wantLeft = p.transform.position.x < transform.position.x;
        if (FacingLeft == wantLeft) return;

        FacingLeft = wantLeft;

        if (FlipWithScale)
        {
            var S = transform.localScale;
            S.x = Mathf.Abs(S.x) * (FacingLeft ? -1f : 1f);
            transform.localScale = S;
        }
        else
        {
            var Sr = GetComponent<SpriteRenderer>();
            if (Sr) Sr.flipX = FacingLeft;
        }
    }

    IEnumerator BarrageLoop()
    {
        yield return new WaitForSeconds(0.3f);
        while (true)
        {
            FireBurst();                          
            yield return new WaitForSeconds(BurstInterval); // 버스트 간 딜레이
        }
    }

    void FireBurst() // 탄환 발사
    {
        if (EnemyBullet == null || p == null) return;

        //무조건 이 총구에서만 발사
        Vector3 StartPos = FirePoint != null
            ? FirePoint.position
            : transform.position;

        //플레이어 향하는 기본 방향
        Vector2 BaseDir = (p.transform.position - StartPos).normalized;

        for (int i = 0; i < BulletsPerBurst; i++)
        {
            float half = SpreadDeg * 0.5f;
            float offset = UnityEngine.Random.Range(-half, half);

            Vector2 ShootDir =
                (Quaternion.AngleAxis(offset, Vector3.forward) * BaseDir).normalized;

            Vector3 targetPos = StartPos + (Vector3)(ShootDir * AimDistance);

            var go = Instantiate(EnemyBullet, StartPos, Quaternion.identity);

            var be = go.GetComponent<Bullet_Enemy>();
            if (be != null)
            {
                be.CurSpeed = BulletSpeed;
                be.Init(targetPos);
            }
            else
            {
                var Rb = go.GetComponent<Rigidbody2D>();
                if (Rb != null)
                    Rb.linearVelocity = ShootDir * BulletSpeed;
            }
        }
    }

    // --------- 플레이어 총알 히트 처리 ---------
    void OnTriggerEnter2D(Collider2D other)
    {
        var playerBullet = other.GetComponent<Bullet>();
        if (playerBullet == null) return;

        int dmg = 0;
        if (playerBullet.MiniGunDamage > 0) dmg = playerBullet.MiniGunDamage;
        else if (playerBullet.TrillDamage > 0) dmg = playerBullet.TrillDamage;
        if (dmg <= 0) dmg = 1;

        TakeDamage(dmg);

        // 총알 1회 히트 처리
        Destroy(other.gameObject);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

        // HP 변경 브로드캐스트
        RaiseHealthChanged();

        // 피격 트리거
        if (Anim != null && !string.IsNullOrWhiteSpace(HitTriggerName) && HasTrigger(Anim, HitTriggerName))
            Anim.SetTrigger(HitTriggerName);

        if (CurrentHealth == 0)
        {
            // 사망 처리
            if (BarrageCo != null) StopCoroutine(BarrageCo);

            if (Anim != null && !string.IsNullOrWhiteSpace(DieTriggerName) && HasTrigger(Anim, DieTriggerName))
                Anim.SetTrigger(DieTriggerName);

            
            StartCoroutine(WaitDeathAnimThenDestroy());
        }
    }

    IEnumerator WaitDeathAnimThenDestroy()
    {
        
        yield return null;

        float waited = 0f;
        
        if (Anim != null)
        {
            
            while (Anim.IsInTransition(0)) yield return null;

            
            var state = Anim.GetCurrentAnimatorStateInfo(0);
            
            while (state.normalizedTime < 1f && waited < DeathDestroyDelay)
            {
                yield return null;
                waited += Time.deltaTime;
                state = Anim.GetCurrentAnimatorStateInfo(0);
            }
        }

        if (DeathDestroyDelay > 0f)
            yield return new WaitForSeconds(Mathf.Max(0f, DeathDestroyDelay - waited));

        Destroy(gameObject);
    }

    IEnumerator DestroyAfterDelay(float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    bool HasTrigger(Animator animator, string triggerName)
    {
        if (animator == null || string.IsNullOrEmpty(triggerName)) return false;
        foreach (var p in animator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger && p.name == triggerName)
                return true;
        }
        return false;
    }

    void UpdateFirePointActive()
    {
        if (p == null || FirePoint == null) return;

        bool playerIsLeft = p.transform.position.x < transform.position.x;
        FirePoint.gameObject.SetActive(true); // 단일 총구만 사용 중
    }

    bool IsPlayerUsingSkill()
    {
        
        return false;
    }
    void RaiseHealthChanged()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}