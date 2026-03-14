using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 점수와 게임 오버 여부를 관리하는 게임 매니저
public class GameManager : MonoBehaviour
{
    [Header("Wave Timer Settings")]
    public float baseWaveTime = 60f;  // 첫 웨이브 제한시간(초)
    public float timeIncreasePerWave = 15f; // 웨이브마다 추가되는 시간
    private float currentTimeLeft;    // 현재 남은 시간
    private bool timerRunning = false;
    private PlayerHealth playerHealth;

    //****스코어 갱신 부분 추가 
    public int currentScore = 0;
    public int BestScore = 0;

    // 싱글톤 접근용 프로퍼티
    public static GameManager instance
    {
        get
        {
            // 만약 싱글톤 변수에 아직 오브젝트가 할당되지 않았다면
            if (m_instance == null)
            {
                // 씬에서 GameManager 오브젝트를 찾아 할당
                m_instance = FindObjectOfType<GameManager>();
            }

            // 싱글톤 오브젝트를 반환
            return m_instance;
        }
    }
    // 타이머 추가부분
    private void Update()
    {
        if (!isGameover && timerRunning)
        {
            currentTimeLeft -= Time.unscaledDeltaTime;

            // UI 갱신 (남은 시간 실시간 표시)
            UIManager.instance.UpdateTimerText(currentTimeLeft);

            // 시간이 다 되면 게임오버
            if (currentTimeLeft <= 0f)
            {
                currentTimeLeft = 0f;
                EndGame();
            }
        }
    }

    public void StartWaveTimer(int wave)
    {
        float newTime = baseWaveTime + (wave - 1) * timeIncreasePerWave + currentTimeLeft * 0.2f; // 남은시간의 20% 이월
        currentTimeLeft = newTime;
        timerRunning = true;
        Debug.Log($"[GameManager] Wave {wave} 시작! 제한시간: {newTime}초");
    }

    private static GameManager m_instance; // 싱글톤이 할당될 static 변수

    private int score = 0; // 현재 게임 점수
    public bool isGameover { get; private set; } // 게임 오버 상태

    private void Awake()
    {
        // 씬에 싱글톤 오브젝트가 된 다른 GameManager 오브젝트가 있다면
        if (instance != this)
        {
            // 자신을 파괴
            Destroy(gameObject);

        }
        //★★★ 최고 점수 불러오기 추가 필요 ★★★
        BestScore = PlayerPrefs.GetInt("BestScore", 0);

          }

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        // 플레이어 캐릭터의 사망 이벤트 발생시 게임 오버
        playerHealth.onDeath += EndGame;
    }

    // 점수를 추가하고 UI 갱신
    public void AddScore(int newScore)
    {
        // 게임 오버가 아닌 상태에서만 점수 증가 가능
        if (!isGameover)
        {
            // 점수 추가
            score += newScore;
            //★★★ 현재 스코어 업데이트 ★★★
            currentScore = score;
            // 점수 UI 텍스트 갱신
            UIManager.instance.UpdateScoreText(score);
        }
    }

    // 게임 오버 처리
    public void EndGame()
    {
        if (isGameover) return; // 중복 방지
        // 게임 오버 상태를 참으로 변경
        isGameover = true;

        //최고점수 갱신확인
        bool isNewRecord = false;
        if (score > BestScore)
        {
            BestScore = score;
            PlayerPrefs.SetInt("BestScore", BestScore);
            PlayerPrefs.Save();
            isNewRecord = true;
        }

        // 게임 오버 UI를 활성화
        UIManager.instance.SetActiveGameoverUI(true);

        //★★★ 게임오버 UI에 점수 표시 ★★★
        UIManager.instance.ShowGameOverScore(currentScore, BestScore, isNewRecord);

        // 🔹 플레이어 강제 사망 처리 추가
        if (playerHealth != null && !playerHealth.dead)
        {
            playerHealth.Die();
            Debug.Log("[GameManager] 제한시간 만료! 플레이어 사망 처리됨");
        }
    }

    // --- XP / Level 관련 추가 ---
    [Header("Player XP / Level")]
    public int playerLevel = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100; // 레벨업 기준(기본 100)

    // baseXP 필드: 클래스 상단에 이미 없다면 추가
    public int baseXP = 100;

    // 레벨별 필요 XP 계산 (지수계: 배수 1.1)
    public int GetXPForNextLevel(int level)
    {
        // level: 현재 레벨 (예: 1 => next = baseXP * 1.1^(1-1) = baseXP)
        // Mathf.Pow 반환이 float이므로 RoundToInt으로 반올림
        float needed = baseXP * Mathf.Pow(1.1f, level - 1);
        return Mathf.Max(1, Mathf.RoundToInt(needed));
    }

    // 이벤트: UI나 다른 시스템이 구독 가능
    public event Action<int> OnLevelChanged; // 인자: new level
    public event Action<int, int> OnXPChanged; // 인자: currentXP, xpToNextLevel


    // ========================
    // XP / Level 시스템 메서드
    // ========================

    // XP 추가 (몬스터 처치 등에서 호출)
    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        currentXP += amount;
        int need = GetXPForNextLevel(playerLevel);
        Debug.Log($"[GameManager] AddXP {amount} => {currentXP}/{need}");
        OnXPChanged?.Invoke(currentXP, need);

        // 레벨업 처리 (초과 XP는 이월)
        while (currentXP >= GetXPForNextLevel(playerLevel))
        {
            currentXP -= GetXPForNextLevel(playerLevel);
            playerLevel++;

            Debug.Log($"[GameManager] Level Up! Now level {playerLevel}");

            OnLevelChanged?.Invoke(playerLevel);
            OnXPChanged?.Invoke(currentXP, GetXPForNextLevel(playerLevel));

            // 🔹 레벨업 카드 표시 (레벨업 매니저 호출)
            FindObjectOfType<LevelUpManager>()?.ShowCards();
        }
    }



    // 테스트/디버그용: XP와 레벨 직접 설정
    public void SetXPAndLevel(int xp, int level)
    {
        playerLevel = Mathf.Max(1, level);
        currentXP = Mathf.Clamp(xp, 0, xpToNextLevel - 1);
        OnLevelChanged?.Invoke(playerLevel);
        OnXPChanged?.Invoke(currentXP, xpToNextLevel);
    }

    // 디버그 출력
    public void PrintXPInfo()
    {
        Debug.Log($"[GameManager] Level:{playerLevel} XP:{currentXP}/{xpToNextLevel}");
    }


}