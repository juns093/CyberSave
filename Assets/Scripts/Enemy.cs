using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    // ===== 기본 스탯 =====
    [Header("Stats")]
    public float MoveSpeed;
    public int Health;

    // ===== AI 범위 =====
    [Header("AI Ranges")]
    public float DetectRange;
    public float StopChaseRange;
    public float AttackRange;
    public float AttackCooldown;

    [Header("Target")]
    public Transform player;

    [Header("Shoot & Move Phases")]
    public float MovePhaseDuration = 0.8f;   // 움직이는 시간
    public float AttackPhaseDuration = 0.35f; // 쏘는 시간

    [Header("Attack (Projectile)")]
    public GameObject bulletPrefab;          // 발사체 프리팹
    public Transform firePoint;          // 총구 위치(없으면 본체에서 발사)

    [Header("Knockback")]
    public float BaseKnockbackForce = 2f;    // 기본 넉백 세기 (데미지에 곱함)
    public float KnockbackDuration = 0.12f;  // 넉백 지속시간(초)

    // ===== 내부 =====
    Rigidbody2D Rb;
    Animator Anim;
    SpriteRenderer Sr;

    float LastAttackTime;

    enum EnemyState { Idle, Chase, Attack }
    EnemyState state = EnemyState.Idle;

    Vector2 MoveDir;

    // 페이즈 전환 제어
    bool InMovePhase = true;
    float PhaseTimer = 0f;

    // 죽음 상태 플래그
    bool IsDead = false;

    // 넉백 상태
    bool IsKnocked = false;
    Vector2 KnockbackVelocity = Vector2.zero;
    float KnockbackTimer = 0f;

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();
        Sr = GetComponent<SpriteRenderer>();

        Rb.gravityScale = 0f;
        Rb.freezeRotation = true;

        if (Anim != null)
            Anim.SetBool("IsWalk", false);
    }

    void Update()
    {
        if (player == null) return;
        if (IsDead) return; // 죽었으면 동작 중지

        float dist = Vector2.Distance(Rb.position, player.position);

        switch (state)
        {
            // 대기 상태
            case EnemyState.Idle:
                MoveDir = Vector2.zero;
                if (Anim != null) Anim.SetBool("IsWalk", false);

                if (dist <= DetectRange)
                    state = EnemyState.Chase;
                break;
            // 추적 상태
            case EnemyState.Chase:
                if (dist > StopChaseRange)
                {
                    state = EnemyState.Idle;
                    break;
                }
                // 공격 범위 내로 진입 시 공격 상태로 전환
                if (dist <= AttackRange)
                {
                    // 쏘는 페이즈부터 시작
                    InMovePhase = false;
                    PhaseTimer = 0f;
                    state = EnemyState.Attack;
                    break;
                }

                MoveDir = (player.position - transform.position).normalized;

                if (Anim != null) Anim.SetBool("IsWalk", true);
                break;
            // 공격 상태
            case EnemyState.Attack:
                if (dist > AttackRange)
                {
                    state = EnemyState.Chase;
                    MoveDir = (player.position - transform.position).normalized;
                    if (Anim != null) Anim.SetBool("IsWalk", true);
                    break;
                }

                // 쏘고-움직이고 반복
                PhaseTimer += Time.deltaTime;

                if (InMovePhase)
                {
                    MoveDir = (player.position - transform.position).normalized;
                    if (Anim != null) Anim.SetBool("IsWalk", true);

                    if (PhaseTimer >= MovePhaseDuration)
                    {
                        InMovePhase = false;
                        PhaseTimer = 0f;
                    }
                }
                else
                {
                    MoveDir = Vector2.zero; // 사격 중에는 정지
                    if (Anim != null) Anim.SetBool("IsWalk", false);

                    TryAttack();

                    if (PhaseTimer >= AttackPhaseDuration)
                    {
                        InMovePhase = true;
                        PhaseTimer = 0f;
                    }
                }
                break;
        }
        UpdateFacing();

    }

    void FixedUpdate()
    {
        if (IsDead) return; 

        //넉백 처리
        if (IsKnocked)
        {
            Rb.MovePosition(Rb.position + KnockbackVelocity * Time.fixedDeltaTime);
            KnockbackTimer -= Time.fixedDeltaTime;
            if (KnockbackTimer <= 0f)
            {
                IsKnocked = false;
                KnockbackVelocity = Vector2.zero;
            }
            return;
        }

        if (MoveDir != Vector2.zero)
        {
            Rb.MovePosition(
                Rb.position + MoveDir * MoveSpeed * Time.fixedDeltaTime
            );
        }
    }

    void TryAttack()
    {
        if (Time.time - LastAttackTime < AttackCooldown)
            return;

        LastAttackTime = Time.time;

        if (Anim != null)
        {
            Anim.SetTrigger("IsAttack");
        }

        // 발사체 생성
        if (bulletPrefab != null && player != null)
        {
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            // 자기 콜라이더 즉시 충돌 방지용으로 약간 전방으로 보정
            Vector3 dir = (player.position - spawnPos).normalized;
            spawnPos += dir * 0.1f;

            GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

            // Enemy 탄환 스크립트 우선 호출
            var eb = bulletObj.GetComponent<Bullet_Enemy>();
            if (eb != null)
            {
                eb.Init(player.position);
            }
            else
            {
                var b = bulletObj.GetComponent<Bullet>();
                if (b != null) b.Init(player.position);
                else Debug.LogError("bulletPrefab에 Bullet_Enemy/Bullet 컴포넌트가 없습니다.", bulletObj);
            }

            // 스폰 직후 발사자와 충돌 무시
            var bulletCol = bulletObj.GetComponent<Collider2D>();
            var myCol = GetComponent<Collider2D>();
            if (bulletCol != null && myCol != null)
                Physics2D.IgnoreCollision(bulletCol, myCol, true);
        }

        // 실제 데미지는 Animation Event에서 처리 추천
    }

    void UpdateFacing()
    {
        float x =
            (MoveDir.sqrMagnitude > 0.0001f) ? MoveDir.x :
            (player != null ? (player.position.x - transform.position.x) : 0f);

        if (Sr != null)
        {
            Sr.flipX = x < 0f;
        }
        else
        {
            Vector3 s = transform.localScale;
            float sign = x < 0f ? -1f : 1f;
            s.x = Mathf.Abs(s.x) * sign;
            transform.localScale = s;
        }
    }

    // 충돌로 데미지 적용 (Trigger / Collision 둘 다 처리)
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        HandleBulletHit(collision.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null || collision.collider == null) return;
        HandleBulletHit(collision.gameObject);
    }

    // 총알에 대해 컴포넌트 기반으로 판정하고 데미지 적용
    void HandleBulletHit(GameObject other)
    {
        if (other == null) return;
        if (IsDead) return; 

        
        var bullet = other.GetComponent<Bullet>() ?? other.GetComponentInParent<Bullet>();
        if (bullet == null)
        {
            
            if (!other.CompareTag("Bullet")) return;
        }

        int dmg = 1;
        if (bullet != null)
        {
            
            if (bullet.TrillDamage > 0 && bullet.MiniGunDamage > 0)
                dmg = Mathf.Max(bullet.TrillDamage, bullet.MiniGunDamage);
            else if (bullet.TrillDamage > 0)
                dmg = bullet.TrillDamage;
            else if (bullet.MiniGunDamage > 0)
                dmg = bullet.MiniGunDamage;
        }

        
        Vector2 kbDir = Vector2.zero;
        if (other != null)
            kbDir = (transform.position - other.transform.position).normalized;

        float force = BaseKnockbackForce * Mathf.Max(1, dmg);
        ApplyKnockback(kbDir, force, KnockbackDuration);

        TakeDamage(dmg);

    
        Destroy(other);
    }

    // 넉백 적용 함수
    public void ApplyKnockback(Vector2 direction, float force, float duration)
    {
        if (IsDead) return;
        if (direction.sqrMagnitude <= 0.0001f) direction = Vector2.up * 0.5f; // 안전값

        IsKnocked = true;
        KnockbackVelocity = direction.normalized * force;
        KnockbackTimer = Mathf.Max(0.01f, duration);

        // 넉백 중 기본 이동 중지
        MoveDir = Vector2.zero;
        if (Anim != null) Anim.SetBool("IsWalk", false);
    }

    public void TakeDamage(int dmg)
    {
        if (IsDead) return;

        Health -= dmg;
        if (Anim != null)
        {
            // 피격 애니메이션 재생(없어서 못씀...)
        }

        if (Health <= 0)
        {
            // 죽음 처리 시작
            StartCoroutine(DieRoutine());
        }
    }

    IEnumerator DieRoutine()
    {
        if (IsDead) yield break;
        IsDead = true;

        
        MoveDir = Vector2.zero;
        if (Anim != null) Anim.SetBool("IsWalk", false);

        
        if (Rb != null)
        {
            Rb.linearVelocity = Vector2.zero;
            Rb.angularVelocity = 0f;
        }

        var cols = GetComponents<Collider2D>();
        foreach (var c in cols)
            c.enabled = false;

        // 죽음 애니메이션 재생
        if (Anim != null) Anim.SetTrigger("IsDie");

        yield return new WaitForSeconds(1.83f);

        Destroy(gameObject);
    }

    // 디버그용 범위 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, DetectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}
