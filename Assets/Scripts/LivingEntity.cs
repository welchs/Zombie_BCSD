using System;
using UnityEngine;

public class LivingEntity : MonoBehaviour, IDamageable
{
    public float startingHealth = 100f; // 시작 체력
    public float health { get; protected set; } // 현재 체력
    public bool dead { get; protected set; } // 사망 상태
    public event Action onDeath; // 사망시 발동할 이벤트

    // 체력바 관련 변수들 제거 (몬스터에 직접 체력바를 넣을 것이므로)
    // [Header("Health Bar UI")] 부분 제거
    // public GameObject monsterHealthBarUIPrefab; 제거
    // public Vector3 healthBarOffset = new Vector3(0, 1.5f, 0); 제거

    // private MonsterHealthBarUI healthBarUIInstance; 제거

    protected virtual void OnEnable()
    {
        dead = false;
        health = startingHealth;

        // 체력바 초기화 (몬스터에 직접 붙어있는 체력바 사용)
        UpdateHealthBar();
    }

    protected virtual void OnDisable()
    {
        // 비활성화 시 특별한 처리 필요 없음 (몬스터와 함께 비활성화됨)
    }

    // 체력바 업데이트 메서드
    protected virtual void UpdateHealthBar()
    {
        // 자식 오브젝트에서 체력바 컴포넌트 찾기
        MonsterHealthBarUI healthBar = GetComponentInChildren<MonsterHealthBarUI>();
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(health, startingHealth);
        }
    }

    // OnDamage에서 체력바 갱신
    public virtual void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        Debug.Log($"[LivingEntity] OnDamage 호출 - 현재 체력: {health}");
        if (dead) return; // 죽은 상태면 데미지를 받지 않음

        health -= damage; // 먼저 체력 감소

        // 체력바 갱신
        UpdateHealthBar();

        if (health <= 0 && !dead)
        {
            Die();
        }
    }

    // 체력을 회복하는 기능
    public virtual void RestoreHealth(float newHealth)
    {
        if (dead) return;

        health += newHealth;
        health = Mathf.Min(health, startingHealth); // 최대체력 초과 방지

        // 체력바 갱신
        UpdateHealthBar();
    }

    // Die에서 체력바 처리 (몬스터와 함께 사라짐)
    public virtual void Die()
    {
        // 이벤트 호출
        if (onDeath != null)
            onDeath();

        dead = true;

        // 체력바는 따로 처리할 필요 없음 (몬스터 오브젝트와 함께 처리됨)
    }

    // SetHealth에서도 체력바 업데이트
    public virtual void SetHealth(float newHealth)
    {
        if (dead) return;

        health = Mathf.Clamp(newHealth, 0f, startingHealth);

        // 체력바 갱신
        UpdateHealthBar();

        if (health <= 0 && !dead)
            Die();
    }
}