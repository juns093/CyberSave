using System.Collections.Generic;
using UnityEngine;

public static class GameState
{
    // 메뉴 열림 여부 (PauseMenu에서 설정)
    public static bool CanShoot => !IsMenuOpen;
    public static bool IsTimeStopped = false; // 시간정지 스킬 사용중

    public static List<Bullet> FrozenBullets = new List<Bullet>();
    public static bool IsMenuOpen { get; internal set; }

    // 씬 전환 시 호출해 모든 상태를 초기화
    public static void Reset()
    {
        IsTimeStopped = false;
        IsMenuOpen = false;
        FrozenBullets.Clear();
        Time.timeScale = 1f;
    }
}