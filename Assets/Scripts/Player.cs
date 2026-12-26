using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    Rigidbody2D Rb;
    SpriteRenderer Sr;
    Animator Anim;

    [Header("Player Stats")]
    public float unscaledMoveSpeed;
    public float scaledMoveSpeed;
    public int Health;
    public int MaxHealth;
    public bool IsDead = false;
    public bool IsGetkey = false;
    Vector2 MoveInput;

    public int Stmina;
    public int MaxStmina;

    [Header("Camera Settings & SkillEffects")]
    public CinemachineCamera Cam;
    public float ShakePower;
    public float Frequency;
    public Bullet Bullets;
    public Light2D GlobalLight;
   
    CinemachineBasicMultiChannelPerlin noise;

    [Header("Collision")]
    [SerializeField] LayerMask WallLayer;
    [SerializeField] float SkinWidth = 0.05f;

    SpriteRenderer[] allRenderers;

    ContactFilter2D MoveFilter;

    [Header("Damage")]
    [SerializeField] string EnemyBulletTag = "EnemyBullet";
    [SerializeField] string EnemyBulletLayerName = "EnemyBullet";
    [SerializeField] int DamagePerHit = 1;

    [Header("Death Settings")]
    [Tooltip("사망 후 이동할 씬 이름(비우면 현재 씬 재시작)")]
    [SerializeField] string DeathSceneName = "";
    [Tooltip("사망 후 씬 이동까지 대기 시간(초)")]
    [SerializeField] float DeathDelay = 0.3f;
    bool DeathSequenceStarted = false;

    [Header("UI")]
    [SerializeField] PlayerUI UI; 

    void Start()
    {
        // ★ 씬 전환 후 GameState 잔존 값 초기화
        GameState.Reset();

        // ★ 씬 전환 후 GameState 잔존 값 초기화
        GameState.Reset();

        Rb = GetComponent<Rigidbody2D>();
        Sr = GetComponent<SpriteRenderer>();
        Anim = GetComponent<Animator>();

        IsGetkey = false;
        GlobalLight.color = new Color32(87, 87, 87, 225);
        GlobalLight.intensity = 0.465f;

        allRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        if (Cam != null)
            noise = Cam.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>();
        

        MoveFilter.useTriggers = false;
        MoveFilter.useLayerMask = true;
        MoveFilter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));

        if (UI == null) UI = GetComponent<PlayerUI>();
        if (UI != null)
        {
            UI.ValidateUIRefs(); 
            UI.UpdateHealthUI(Health, MaxHealth);
            UI.UpdateStaminaUI(Stmina, MaxStmina);
        }
        else
        {
            Debug.LogWarning("[Player] PlayerUI 컴포넌트가 없습니다. UI 갱신이 비활성화됩니다.");
        }
    }
    
    void Update()
    {
        if (IsDead) return;

        MoveInput.x = Input.GetAxisRaw("Horizontal");
        MoveInput.y = Input.GetAxisRaw("Vertical");

        Vector2 movement = MoveInput;
        if (movement.sqrMagnitude > 1f) movement = movement.normalized;

        bool isWalking = movement.sqrMagnitude > 0.0001f;
        if (Anim != null) Anim.SetBool("IsWalk", isWalking);

        if (Sr != null)
        {
            if (MoveInput.x > 0f) Sr.flipX = false;
            else if (MoveInput.x < 0f) Sr.flipX = true;
        }

        if (Rb != null)
        {
            if (GameState.IsTimeStopped)
            {
                // unscaledMoveSpeed가 0이면 scaledMoveSpeed로 폴백
                float speed = unscaledMoveSpeed > 0f ? unscaledMoveSpeed : scaledMoveSpeed;

                // Dynamic Rigidbody2D는 Kinematic으로 전환 후 직접 이동
                Rb.bodyType = RigidbodyType2D.Kinematic;
                Rb.linearVelocity = Vector2.zero;
                MoveWithRaycast(movement, speed * Time.unscaledDeltaTime);
            }
            else
            {
                Rb.linearVelocity = movement * scaledMoveSpeed;
            }
        }

        // 스킬 사용
        if (Input.GetMouseButtonDown(1) && (Stmina > 0 || (Stmina <= 0 && Health > 3)))
        {
            if (Stmina > 0)
            {
                Stmina--;
                if (UI != null) UI.UpdateStaminaUI(Stmina, MaxStmina);
            }
            else
            {
                Health--;
                if (UI != null) UI.UpdateHealthUI(Health, MaxHealth);
            }

            if (noise != null)
            {
                noise.AmplitudeGain = ShakePower;
                noise.FrequencyGain = Frequency;
                GameState.IsTimeStopped = true;
                GlobalLight.color = new Color32(95, 156, 52, 225);
                Time.timeScale = 0.0001f;
            }

            StartCoroutine(ResetCamNoiseRoutine(0.5f));
            StartCoroutine(FinishSkillEffects(2.0f));
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;
        if (IsEnemyBullet(other.gameObject))
        {
            TakeDamage(DamagePerHit);
            Destroy(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null || collision.collider == null) return;
        var go = collision.collider.gameObject;
        if (IsEnemyBullet(go))
        {
            TakeDamage(DamagePerHit);
            Destroy(go);
        }
    }

    void OnTriggerExit2D(Collider2D other) { }

    IEnumerator ResetCamNoiseRoutine(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if (noise != null) noise.AmplitudeGain = 0f;
    }

    IEnumerator FinishSkillEffects(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        GameState.IsTimeStopped = false;
        Time.timeScale = 1f;
        GlobalLight.color = new Color32(87, 87, 87, 225);

        // ★ 핵심: 타임스톱 동안 Rb 위치와 transform 불일치 해소
        if (Rb != null)
        {
            Rb.position = transform.position;
            Rb.linearVelocity = Vector2.zero;
        }

        foreach (var b in GameState.FrozenBullets)
        {
            if (b != null) b.Resume();
        }
        GameState.FrozenBullets.Clear();
    }

    bool IsEnemyBullet(GameObject go)
    {
        if (go == null) return false;
        if (!string.IsNullOrEmpty(EnemyBulletTag) && go.CompareTag(EnemyBulletTag)) return true;
        string layerName = LayerMask.LayerToName(go.layer);
        if (!string.IsNullOrEmpty(EnemyBulletLayerName) && layerName == EnemyBulletLayerName) return true;
        return false;
    }

    void TakeDamage(int amount)
    {
        if (IsDead) return;
        Health = Mathf.Clamp(Health - Mathf.Max(0, amount), 0, MaxHealth);
        if (UI != null) UI.UpdateHealthUI(Health, MaxHealth);

        if (Health <= 0)
        {
            IsDead = true;
            if (Rb != null) Rb.linearVelocity = Vector2.zero;
            if (!DeathSequenceStarted) StartCoroutine(DeathSequence());
        }
    }

    void MoveWithRaycast(Vector2 direction, float distance)
    {
        if (direction == Vector2.zero || Rb == null) return;

        Vector2 origin = Rb.position;
        RaycastHit2D hit = Physics2D.Raycast(origin, direction.normalized, distance + SkinWidth, WallLayer);
        Debug.DrawRay(origin, direction.normalized * (distance + SkinWidth), Color.red);

        if (hit.collider == null)
        {
            // 벽 없으면 Rb.position으로 이동(transform.Translate 대신 사용)
            Rb.position = origin + direction.normalized * distance;
        }
        else
        {
            float safeDist = hit.distance - SkinWidth;
            if (safeDist > 0f)
                Rb.position = origin + direction.normalized * safeDist;
        }
    }

    IEnumerator DeathSequence()
    {
        DeathSequenceStarted = true;
        if (Rb != null) Rb.linearVelocity = Vector2.zero;
        yield return new WaitForSecondsRealtime(DeathDelay);

        if (string.IsNullOrEmpty(DeathSceneName))
        {
            var active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.name);
        }
        else
        {
            transform.Rotate(0, 0, 90f);
            SceneManager.LoadScene(DeathSceneName);
        }
    }
}
