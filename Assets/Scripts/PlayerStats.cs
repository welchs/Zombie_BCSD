using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float damageBonus = 0f; // 데미지 보너스 (고정값)
    public float moveSpeed = 5f;
    public float maxHealth = 100f;
    public float currentHealth;
    private Gun playerGun;

    private LivingEntity livingEntity;

    private void Awake()
    {
        livingEntity = GetComponent<LivingEntity>();
        if (livingEntity != null)
        {
            livingEntity.startingHealth = maxHealth;
            currentHealth = livingEntity.startingHealth;
        }
        else
        {
            Debug.LogError("PlayerStats에 LivingEntity 컴포넌트가 없습니다!");
            currentHealth = maxHealth;
        }

        // 플레이어의 총 찾기 (Start 대신 Awake에서 초기화)
        playerGun = GetComponentInChildren<Gun>();
        if (playerGun != null && playerGun.gunData != null)
        {
            playerGun.gunData = Instantiate(playerGun.gunData);
        }
        else
        {
            Debug.LogWarning("플레이어에게 Gun 컴포넌트를 찾을 수 없거나 GunData가 할당되지 않았습니다!");
        }
    }

    private void Start()
    {
        // 이미 Awake에서 Gun을 초기화했으므로 Start는 필요한 다른 초기화 작업에 사용
    }

    public void Heal(float amount)
    {
        if (livingEntity != null)
        {
            livingEntity.RestoreHealth(amount);
            currentHealth = livingEntity.health; // 읽기만 하므로 문제 없음
        }
        else
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        }
    }

    public void UpdateMaxHealth()
    {
        if (livingEntity != null)
        {
            float oldMax = livingEntity.startingHealth;
            livingEntity.startingHealth = maxHealth;

            // 체력 비율 계산 (예: 최대의 50%였다면 새 최대의 50%로)
            float healthRatio = livingEntity.health / oldMax;
            float newHealth = maxHealth * healthRatio;

            // SetHealth 메서드를 통해 체력 설정
            livingEntity.SetHealth(newHealth);

            // PlayerStats의 currentHealth 동기화
            currentHealth = livingEntity.health;
        }
        else
        {
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }
    }

    // 최대 탄약 증가 메서드
    public void IncreaseMaxAmmo(float amount)
    {
        if (playerGun != null && playerGun.gunData != null)
        {
            playerGun.gunData.maxTotalAmmo += (int)amount;
            Debug.Log($"최대 탄약 {amount}개 증가! 현재 최대 탄약: {playerGun.gunData.maxTotalAmmo}");
        }
    }

    // 데미지 보너스 증가 메서드 수정
    public void IncreaseDamageBonus(float amount)
    {
        damageBonus += amount;
        Debug.Log($"데미지 보너스 {amount} 증가! 현재 데미지 보너스: {damageBonus}");
    }

    // 현재 데미지 보너스 반환 (총기 데미지 계산에 사용)
    public float GetDamageBonus()
    {
        return damageBonus; // 고정 데미지 보너스 반환
    }
}