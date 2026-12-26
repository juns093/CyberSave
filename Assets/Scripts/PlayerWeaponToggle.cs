using UnityEngine;

public class PlayerWeaponToggle : MonoBehaviour
{
    [Header("Weapons")]
    public GameObject PlayerWeapon1;
    public GameObject PlayerWeapon2;
    public GameObject PlayerWeapon3; // 스나이퍼

    [Header("Ownership")]
    public bool HasWeapon1 = false;
    public bool HasWeapon2 = false;
    public bool HasWeapon3 = false;

    int _currentIndex = 1;

    void Start()
    {
        
        SelectWeapon(_currentIndex);
    }

    void Update()
    {
        // 숫자키로 무기 전환
        if (Input.GetKeyDown(KeyCode.Alpha1) && HasWeapon1) { _currentIndex = 1; SelectWeapon(_currentIndex); }
        if (Input.GetKeyDown(KeyCode.Alpha2) && HasWeapon2) { _currentIndex = 2; SelectWeapon(_currentIndex); }
        if (Input.GetKeyDown(KeyCode.Alpha3) && HasWeapon3) { _currentIndex = 3; SelectWeapon(_currentIndex); }
    }

    
    public void AcquireWeapon(int index)
    {
        bool changed = false;
        if (index == 1 && !HasWeapon1)
        {
            HasWeapon1 = true;
            changed = true;
        }
        if (index == 2 && !HasWeapon2)
        {
            HasWeapon2 = true;
            changed = true;
        }
        else if (index == 3 && !HasWeapon3)
        {
            HasWeapon3 = true;
            changed = true;
        }

        if (changed)
        {
            SelectWeapon(_currentIndex);
        }
    }


    void SelectWeapon(int weaponIndex)
    {
        bool w1 = weaponIndex == 1 && HasWeapon1;
        bool w2 = weaponIndex == 2 && HasWeapon2;
        bool w3 = weaponIndex == 3 && HasWeapon3;

        if (PlayerWeapon1) PlayerWeapon1.SetActive(w1);
        if (PlayerWeapon2) PlayerWeapon2.SetActive(w2);
        if (PlayerWeapon3) PlayerWeapon3.SetActive(w3);
    }
}