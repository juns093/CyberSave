using Unity.VisualScripting;
using UnityEngine;

public class Bullet_Enemy : MonoBehaviour
{
    public float Speed;
    public float CurSpeed;
    public int Damage;

    Vector3 Dir;
    Vector3 StartPos;
    float MaxDistance;
    bool initialized; // Init 호출 여부

    void Awake()
    {
        CurSpeed = Speed;
    }

    // 플레이어 위치를 향해 초기화
    public void Init(Vector3 target, bool startFrozen = false)
    {
        StartPos = transform.position;
        Dir = (target - StartPos).normalized;
        MaxDistance = Vector3.Distance(StartPos, target);

        // 총알 방향으로 회전(Z축)
        float angle = Mathf.Atan2(Dir.y, Dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        transform.position += Dir * CurSpeed * Time.deltaTime;

        if (MaxDistance > 0f && Vector3.Distance(StartPos, transform.position) >= MaxDistance)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Wall")   ||
            collision.gameObject.CompareTag("OBJ"))
        {
            Destroy(gameObject);
        }
    }
}

