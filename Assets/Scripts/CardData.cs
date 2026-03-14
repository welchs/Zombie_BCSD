using UnityEngine;

[CreateAssetMenu(fileName = "NewCardData", menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;
    public string description;
    public Sprite icon;

    // 카드종류
    public enum EffectType { DamageUp, Heal, MaxHealthUp, MaxAmmoUp }  // 
    public EffectType effectType;
    public float effectValue;

    public void ApplyEffect(PlayerStats player)
    {
        if (player == null)
        {
            Debug.LogWarning("PlayerStats가 할당되지 않아 카드 효과를 적용할 수 없습니다.");
            return;
        }

        switch (effectType)
        {
            case EffectType.DamageUp:
                player.damageBonus += effectValue; // 데미지 보너스 적용
                Debug.Log($"공격력 {effectValue} 증가! 현재 공격력 보너스: {player.damageBonus}");
                break;
            case EffectType.Heal:
                player.Heal(effectValue);
                Debug.Log($"체력 {effectValue} 회복! 현재 체력: {player.currentHealth}");
                break;
            case EffectType.MaxHealthUp:
                player.maxHealth += effectValue;
                player.UpdateMaxHealth(); // 체력 동기화
                Debug.Log($"최대 체력 {effectValue} 증가! 현재 최대 체력: {player.maxHealth}");
                break;
            case EffectType.MaxAmmoUp:
                // 최대 탄약 증가
                Gun[] guns = player.GetComponentsInChildren<Gun>();
                if (guns.Length > 0)
                {
                    foreach (Gun gun in guns)
                    {
                        // 잠깐수정 10/26
                        gun.gunData.maxTotalAmmo += Mathf.RoundToInt(effectValue);
                        Debug.Log($"최대 탄약 {effectValue} 증가! 현재 최대 탄약: {gun.gunData.maxTotalAmmo}");
                    }
                }
                else
                {
                    Debug.LogWarning("플레이어에게 Gun 컴포넌트가 없습니다.");
                }
                break;
        }
    }
}