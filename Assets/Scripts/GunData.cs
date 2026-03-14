using UnityEngine;
[CreateAssetMenu(menuName = "Scriptable/GunData", fileName = "Gun Data")]
public class GunData : ScriptableObject
{
    public AudioClip shotClip;
    public AudioClip reloadClip;

    public float damage = 25f;

    public int startAmmoRemain = 100;
    public int magCapacity = 25;

    public float timeBetFire = 0.12f;
    public float reloadTime = 1.8f;

    // ★ 추가: 총의 사정거리
    public float fireDistance = 50f;
    // 최대 지닐수있는 탄의 수
    public int maxTotalAmmo = 100;

    // 카드 효과로 증가시킬 수 있는 변수들
    [Header("카드 효과로 증가 가능")]
    public int additionalMaxAmmo = 0; // 카드 효과로 추가된 최대 탄약량

    // 실제 최대 탄약 수를 계산하는 프로퍼티
    public int GetTotalMaxAmmo
    {
        get { return maxTotalAmmo + additionalMaxAmmo; }
    }
}