using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // 싱글톤
    public static UIManager instance
    {
        get
        {
            if (m_instance == null) m_instance = FindObjectOfType<UIManager>();
            return m_instance;
        }
    }
    private static UIManager m_instance;

    // 기존 UI
    public Text ammoText;
    public Text scoreText;
    public Text waveText;
    public GameObject gameoverUI;

       // XP UI (레거시 Text)
    public Image xpFillImage;    // XP_Fill (Type = Filled)
    public Text xpLabelText; // 레벨 표시 ("Level 1")
    public Text timerText;

    // 애니 옵션
    public bool smoothFill = true;
    public float smoothDuration = 0.22f;
    private Coroutine xpCoroutine = null;

    public Text yourScoreText;   // Your Score : 0
    public Text bestScoreText;   // Best Score : 0
    public Text newRecordText;   // New Record : 0


    // UIManager 내부에 추가할 필드들 사운드 관련 필드추가
    public AudioClip levelUpClip;     // Inspector에 드래그할 레벨업 효과음 파일
    public AudioSource uiAudioSource; // Inspector에 연결할 AudioSource (없으면 자동 생성 로직 사용 가능)
    public float levelUpVolume = 3f;  // 재생 볼륨 (0..1)

    private int _lastLevel = 0; // 시작 시 실제 레벨을 기억

    private void Start()
    {
        // 플레이어 사망 구독
        var ph = FindObjectOfType<PlayerHealth>();
        if (ph != null) ph.onDeath += OnPlayerDeath;
        else Debug.LogWarning("[UIManager] PlayerHealth를 찾을 수 없음.");

        // GameManager 이벤트 구독 및 초기화
        if (GameManager.instance != null)
        {
            GameManager.instance.OnXPChanged += UpdateXPBar;
            GameManager.instance.OnLevelChanged += HandleLevelChanged;

            //초기화 : lastLevel 을 현재 레벨로 설정 (사운드 소리x)
            _lastLevel = GameManager.instance.playerLevel;

            // 초기 UI 반영
            UpdateXPBar(GameManager.instance.currentXP, GameManager.instance.GetXPForNextLevel(GameManager.instance.playerLevel));
            HandleLevelChanged(GameManager.instance.playerLevel);
        }
        else
        {
            Debug.LogWarning("[UIManager] GameManager.instance가 Start 시점에 null입니다.");
        }
        if (yourScoreText != null) yourScoreText.gameObject.SetActive(true);
        if (bestScoreText != null) bestScoreText.gameObject.SetActive(true);
        if (newRecordText != null) newRecordText.gameObject.SetActive(false);
    }
    

    public void UpdateTimerText(float timeLeft)
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = $"Time: {seconds}s";
    }

    private void OnDestroy()
    {
        // 동일한 핸들러 이름으로 언구독
        if (GameManager.instance != null)
        {
            GameManager.instance.OnXPChanged -= UpdateXPBar;
            GameManager.instance.OnLevelChanged -= HandleLevelChanged;
        }

        var ph = FindObjectOfType<PlayerHealth>();
        if (ph != null) ph.onDeath -= OnPlayerDeath;
    }

    // 기존 UI 함수들
    public void UpdateAmmoText(int magAmmo, int remainAmmo) => ammoText.text = magAmmo + "/" + remainAmmo;
    public void UpdateScoreText(int newScore) => scoreText.text = "Score : " + newScore;
    public void UpdateWaveText(int waves, int count) => waveText.text = "Wave : " + waves + "\nEnemy Left : " + count;
    public void SetActiveGameoverUI(bool active) => gameoverUI.SetActive(active);

    // ★★★ 게임오버 UI에 점수 표시하는 함수 추가 ★★★
    public void ShowGameOverScore(int currentScore, int highScore, bool isNewRecord)
    {
        if (yourScoreText != null)
            yourScoreText.text = $"Your Score : {currentScore}";
        if (bestScoreText != null)
            bestScoreText.text = $"Best Score : {highScore}";

        if (isNewRecord)
        {
            // 신기록 달성 → 기존 둘 숨기고 NewRecord 활성화
            if (yourScoreText != null) yourScoreText.gameObject.SetActive(false);
            if (bestScoreText != null) bestScoreText.gameObject.SetActive(false);
            if (newRecordText != null)
            {
                newRecordText.text = $"New Record : {currentScore}";
                newRecordText.gameObject.SetActive(true);
            }
        }
        else
        {
            // 평소 상태 → YourScore, BestScore 표시 / NewRecord 비활성화
            if (yourScoreText != null) yourScoreText.gameObject.SetActive(true);
            if (bestScoreText != null) bestScoreText.gameObject.SetActive(true);
            if (newRecordText != null) newRecordText.gameObject.SetActive(false);
        }
    }

    public void GameRestart()
    {
        //// 1. GunData 초기화
        //if (GameManager.instance != null)
        //{
        //    GameManager.instance.ResetGunData();
        //}

        // 2. 씬 재시작
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnPlayerDeath()
    {
        SetActiveGameoverUI(true);
        if (GameManager.instance != null) GameManager.instance.EndGame();
    }


    // XP 바 업데이트 (퍼센트 텍스트 제거, 바만 채움)
    private void UpdateXPBar(int currentXP, int nextNeeded)
    {
        if (xpFillImage == null)
        {
            Debug.LogWarning("[UIManager] xpFillImage가 연결되지 않았습니다.");
            return;
        }

        float targetFill = (nextNeeded > 0) ? (currentXP / (float)nextNeeded) : 0f;
        targetFill = Mathf.Clamp01(targetFill);

        if (smoothFill)
        {
            if (xpCoroutine != null) StopCoroutine(xpCoroutine);
            xpCoroutine = StartCoroutine(AnimateFill(xpFillImage.fillAmount, targetFill, smoothDuration));
        }
        else
        {
            xpFillImage.fillAmount = targetFill;
        }
    }

    // 부드러운 채움(퍼센트 텍스트 갱신 없음)
    private IEnumerator AnimateFill(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float v = Mathf.Lerp(from, to, duration <= 0f ? 1f : (t / duration));
            xpFillImage.fillAmount = v;
            yield return null;
        }
        xpFillImage.fillAmount = to;
    }

    // 레벨 변경 핸들러 (한곳에서만 정의)
    private void HandleLevelChanged(int newLevel)
    {
        // 레벨 텍스트 업데이트
        if (xpLabelText != null) xpLabelText.text = "Level " + newLevel;

        // 실제 레벨업인지(증가인지) 확인
        bool isLevelUp = newLevel > _lastLevel;

        // 사운드 재생 조건: 실제 증가이고, 새 레벨이 2 이상(원하는 경우)
        if (isLevelUp && newLevel >= 2)
        {
            if (levelUpClip != null)
            {
                if (uiAudioSource != null) uiAudioSource.PlayOneShot(levelUpClip, levelUpVolume);
                else AudioSource.PlayClipAtPoint(levelUpClip, Camera.main != null ? Camera.main.transform.position : Vector3.zero, levelUpVolume);
            }
        }

        // 마지막 레벨 갱신
        _lastLevel = newLevel;

        Debug.Log("[UIManager] HandleLevelChanged: " + newLevel);
    }

    private void OnEnable()
    {
        if (GameManager.instance == null) return;

        GameManager.instance.OnXPChanged -= UpdateXPBar;
        GameManager.instance.OnXPChanged += UpdateXPBar;

        GameManager.instance.OnLevelChanged -= HandleLevelChanged;
        GameManager.instance.OnLevelChanged += HandleLevelChanged;

        // 강제 초기 동기화: 리스타트/씬로드 직후에도 현재 상태 바로 반영
        UpdateXPBar(GameManager.instance.currentXP, GameManager.instance.GetXPForNextLevel(GameManager.instance.playerLevel));
        HandleLevelChanged(GameManager.instance.playerLevel);
    }
}