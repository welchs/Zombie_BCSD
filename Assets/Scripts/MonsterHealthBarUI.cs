using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthBarFillImage; // HPbar (Filled Image)
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;

        // 만약 healthBarFillImage가 연결되지 않았다면 자동으로 찾기 시도
        if (healthBarFillImage == null)
        {
            // 자식 오브젝트 중에서 'HPbar'라는 이름의 오브젝트 찾기
            Transform hpBarTransform = transform.Find("HPbar");
            if (hpBarTransform != null)
            {
                healthBarFillImage = hpBarTransform.GetComponent<Image>();
                Debug.Log($"[MonsterHealthBarUI] HPbar 이미지 자동 연결됨: {name}");
            }
            else
            {
                Debug.LogWarning($"[MonsterHealthBarUI] HPbar 이미지를 찾을 수 없음: {name}");
            }
        }
    }

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (healthBarFillImage == null)
        {
            Debug.LogWarning($"[MonsterHealthBarUI] Fill Image가 연결되지 않음: {name}");
            return;
        }

        float ratio = Mathf.Clamp01(currentHealth / maxHealth);
        Debug.Log($"[MonsterHealthBarUI] 체력바 업데이트 - {currentHealth}/{maxHealth} ({ratio})");
        healthBarFillImage.fillAmount = ratio;
    }

    // 체력바 fillAmount 값 가져오는 메서드 추가
    public float GetFillAmount()
    {
        return healthBarFillImage != null ? healthBarFillImage.fillAmount : 0f;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
        {
            // 메인 카메라를 찾지 못했다면 다시 찾기 시도
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        // 항상 카메라를 바라보게
        transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position);
        var rot = transform.localEulerAngles;
        rot.z = 0;
        transform.localEulerAngles = rot;
    }
}