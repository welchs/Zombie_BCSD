using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    public Image icon;
    public Text nameText;
    public Text descriptionText;

    // 효과음 관련 변수 추가
    public AudioSource audioSource;
    public AudioClip cardSelectSound;
    [Range(0.0f, 1.0f)]
    public float soundVolume = 0.7f; // 볼륨 조절용 (0.0 ~ 1.0)

    private CardData cardData;
    private PlayerStats player;
    private LevelUpManager levelUpManager;

    void Awake()
    {
        // 오디오 소스가 없으면 추가
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void Setup(CardData data, PlayerStats playerStats, LevelUpManager manager)
    {
        cardData = data;
        player = playerStats;
        levelUpManager = manager;

        // null 체크 추가
        if (nameText != null && data != null)
            nameText.text = data.cardName;

        if (descriptionText != null && data != null)
            descriptionText.text = data.description;

        // 아이콘 설정 부분 null 체크 강화
        if (data != null && data.icon != null && icon != null)
        {
            icon.sprite = data.icon;
            icon.enabled = true;

            // 크기 강제 조절 코드 삭제함 (이 부분이 문제였음)
            // 프리팹에서 설정한 크기대로 나오게 됨

            Debug.Log($"아이콘 설정됨: {data.icon.name}");
        }
        else
        {
            if (icon != null)
            {
                icon.enabled = false;
                Debug.LogWarning("카드 아이콘이 null입니다!");
            }
            else
            {
                Debug.LogError("Icon 이미지 컴포넌트가 null입니다!");
            }
        }
    }

    public void OnClickCard()
    {
        Debug.Log("카드 클릭됨!");

        if (audioSource != null && cardSelectSound != null)
        {
            Debug.Log("사운드 재생 시도!");
            audioSource.PlayOneShot(cardSelectSound, soundVolume);
        }
        else
        {
            Debug.LogWarning("오디오 소스나 사운드가 null입니다!");
        }
        // 효과음 재생 코드 추가
        if (audioSource != null && cardSelectSound != null)
        {
            audioSource.PlayOneShot(cardSelectSound, soundVolume);
        }

        if (cardData != null && player != null)
        {
            cardData.ApplyEffect(player);
            Debug.Log($"카드 '{cardData.cardName}' 효과 적용됨!");

            if (levelUpManager != null)
                levelUpManager.OnCardSelected();
        }
    }
}