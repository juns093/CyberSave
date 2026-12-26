using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    // Inspector에 할당: 메뉴 UI 루트 (Canvas 또는 메뉴 패널)
    public GameObject MenuUI;

    // Inspector에 할당: 조준점으로 사용할 Texture2D (작은 십자 등)
    public Texture2D Crosshair;
    public Vector2 CrosshairHotspot = Vector2.zero;
    public CursorMode cursorMode = CursorMode.Auto;

    void Start()
    {
        if (MenuUI != null)
        {
            GameState.IsMenuOpen = MenuUI.activeSelf;
            ApplyCursor();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (MenuUI == null) return;

        bool opening = !MenuUI.activeSelf;
        MenuUI.SetActive(opening);
        Time.timeScale = 0f; // 메뉴 열릴 때 게임 일시정지
        GameState.IsMenuOpen = opening;
        ApplyCursor();
    }

    void ApplyCursor()
    {
        if (GameState.IsMenuOpen)
        {
            
            Cursor.SetCursor(null, Vector2.zero, cursorMode);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            
            //조준점 커서 설정
            if (Crosshair != null )
                Cursor.SetCursor(Crosshair, CrosshairHotspot, cursorMode);
            else
                Cursor.SetCursor(null, Vector2.zero, cursorMode);

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 1f;
        }
    }
}