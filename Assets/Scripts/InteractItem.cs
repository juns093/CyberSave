using UnityEngine;

public class InteractItem : MonoBehaviour
{
    PlayerWeaponToggle isWeapon;
    public Player Player;
    public int WeaponIndex = 1;

    bool isPlayerNear = false;

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (isWeapon == null) return;

          
            if (WeaponIndex == 1 && !isWeapon.HasWeapon1)
            {
                Debug.Log("총(1) 획득");
                isWeapon.AcquireWeapon(1);
                Destroy(gameObject);
            }
            else if (WeaponIndex == 2 && !isWeapon.HasWeapon2)
            {
                Debug.Log("총(2) 획득");
                isWeapon.AcquireWeapon(2);
                Destroy(gameObject);
            }
            else if (WeaponIndex == 3&& !isWeapon.HasWeapon3)
            {
                Debug.Log("총(3) 획득");
                isWeapon.AcquireWeapon(3);
                Destroy(gameObject);
            }
            else if (WeaponIndex == 4)
            {
                Debug.Log("카드키 획득");
                Player.IsGetkey = true;
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("이미 해당 무기를 가지고 있습니다.");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = true;
            isWeapon = collision.GetComponent<PlayerWeaponToggle>(); 
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = false;
            isWeapon = null;
        }
    }
}
