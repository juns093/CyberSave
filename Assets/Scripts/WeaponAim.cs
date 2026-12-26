using UnityEngine;

public class WeaponAim : MonoBehaviour
{
    
    public SpriteRenderer GunSprite1;
    public SpriteRenderer GunSprite2;
    public SpriteRenderer GunSprite3;
    void Update()
    {
        if (!GameState.CanShoot) return;

        // 마우스 위치를 월드 좌표로 변환
        Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        MousePos.z = 0f;

        Vector2 Dir = MousePos - transform.position;

        // 각도 계산
        float angle = Mathf.Atan2(Dir.y, Dir.x) * Mathf.Rad2Deg;

        // 회전 적용
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // 스프라이트 뒤집기
        if (angle > 90f || angle < -90f)
        {
            GunSprite1.flipY = true;
            GunSprite2.flipY = true;
            GunSprite3.flipY = true;
        }
        else
        {
            GunSprite1.flipY = false;
            GunSprite2.flipY = false;
            GunSprite3.flipY = false;
        }
            
    }
}