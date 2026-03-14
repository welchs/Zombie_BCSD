using System.Collections;
using UnityEngine;

// 총을 구현
public class Gun : MonoBehaviour
{
    public enum State { Ready, Empty, Reloading }
    public State state { get; private set; }

    [Header("Transforms")]
    public Transform fireTransform; // 발사 시작 위치 (muzzle tip)
    public Transform muzzle; // optional: 시각적 muzzle (없으면 fireTransform 사용)

    [Header("Effects & Data")]
    public ParticleSystem muzzleFlashEffect;
    public ParticleSystem shellEjectEffect;
    public GunData gunData;

    private LineRenderer bulletLineRenderer;
    private AudioSource gunAudioPlayer;

    [Header("Settings")]
    public float fireDistance = 50f; // Inspector에서 조정 가능(기본값)

    [Header("Ammo")]
    public int ammoRemain = 100;
    public int magAmmo;

    private float lastFireTime;

   
    //  PlayerStats 참조 추가
    private PlayerStats playerStats;

    private void Awake()
    {
        gunAudioPlayer = GetComponent<AudioSource>();
        bulletLineRenderer = GetComponent<LineRenderer>();
        if (bulletLineRenderer != null)
        {
            bulletLineRenderer.positionCount = 2;
            bulletLineRenderer.enabled = false;
        }
        if (muzzle == null) muzzle = fireTransform;
    }

    private void Start()
    {
        // 기존 초기화 후 PlayerStats 찾기
        playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats == null)
        {
            Debug.LogWarning("[Gun] 씬에서 PlayerStats를 찾을 수 없습니다. damageBonus 미적용.");
        }
    }

    private void OnEnable()
    {
        if (gunData != null)
        {
            ammoRemain = Mathf.Min(gunData.startAmmoRemain, gunData.maxTotalAmmo);
            magAmmo = gunData.magCapacity;
            if (gunData.fireDistance > 0f) fireDistance = gunData.fireDistance;
        }
        state = State.Ready;
        lastFireTime = 0f;
    }

    public void Fire()
    {
        if (gunData == null) return;
        if (state == State.Ready && Time.time >= lastFireTime + gunData.timeBetFire)
        {
            lastFireTime = Time.time;
            Vector3 origin = (fireTransform != null) ? fireTransform.position : transform.position;
            Vector3 dir = (fireTransform != null) ? fireTransform.forward : transform.forward;
            FireWithDirectionFrom(origin + dir * 0.15f, dir); // 안전 오프셋
        }
    }

    public void FireWithDirection(Vector3 direction)
    {
        Vector3 origin = (fireTransform != null) ? fireTransform.position : transform.position;
        origin += direction.normalized * 0.15f;
        FireWithDirectionFrom(origin, direction);
    }

    //  핵심: PlayerStats의 damageBonus를 적용한 FireWithDirectionFrom 수정
    public void FireWithDirectionFrom(Vector3 origin, Vector3 direction)
    {
        if (gunData == null) return;
        if (direction.sqrMagnitude < 0.000001f) return;
        if (state != State.Ready) return;
        if (Time.time < lastFireTime + gunData.timeBetFire) return;

        lastFireTime = Time.time;

        Vector3 dir = direction.normalized;
        float maxDist = (gunData.fireDistance > 0f) ? gunData.fireDistance : fireDistance;

        float originOffset = 0.25f;
        Vector3 rayOrigin = origin + dir * originOffset;

        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, dir, maxDist);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        Transform playerRoot = transform.root;
        RaycastHit? validHit = null;

        foreach (var h in hits)
        {
            if (h.collider == null) continue;
            if (h.collider.transform.IsChildOf(playerRoot)) continue;
            if (h.collider.gameObject.name.ToLower().Contains("cross")) continue;
            validHit = h;
            break;
        }

        Vector3 hitPosition = rayOrigin + dir * maxDist;

        if (validHit.HasValue)
        {
            var h = validHit.Value;

            //  데미지 계산 시 PlayerStats의 damageBonus 적용 (고정값으로 더하기)
            float finalDamage = gunData.damage;

            // PlayerStats 찾기 (만약 필드에 없다면)
            if (playerStats == null)
            {
                playerStats = FindObjectOfType<PlayerStats>();
            }

            // 데미지 보너스 적용 (고정값 더하기)
            if (playerStats != null)
            {
                finalDamage += playerStats.damageBonus; // 퍼센트가 아닌 고정값으로 더하기
             
            }

            IDamageable target = h.collider.GetComponent<IDamageable>();
            if (target != null)
            {
                target.OnDamage(finalDamage, h.point, h.normal);
            }
            hitPosition = h.point;
        }
        else
        {
            Debug.Log($"[Gun] No valid hit. Using full range end at {hitPosition}");
        }

        StartCoroutine(ShotEffect(hitPosition));

        magAmmo--;
        if (magAmmo <= 0) state = State.Empty;
    }

    private IEnumerator ShotEffect(Vector3 hitPosition)
    {
        if (muzzleFlashEffect != null) muzzleFlashEffect.Play();
        if (shellEjectEffect != null) shellEjectEffect.Play();
        if (gunAudioPlayer != null && gunData != null && gunData.shotClip != null)
            gunAudioPlayer.PlayOneShot(gunData.shotClip);

        if (bulletLineRenderer != null && fireTransform != null)
        {
            bulletLineRenderer.SetPosition(0, fireTransform.position);
            bulletLineRenderer.SetPosition(1, hitPosition);
            bulletLineRenderer.enabled = true;
            yield return new WaitForSeconds(0.03f);
            bulletLineRenderer.enabled = false;
        }
        else
        {
            yield return null;
        }
    }

    public bool Reload()
    {
        if (gunData == null) return false;
        if (state == State.Reloading || ammoRemain <= 0 || magAmmo >= gunData.magCapacity) return false;
        StartCoroutine(ReloadRoutine());
        return true;
    }

    public void AddAmmo(int amount)
    {
        if (gunData == null) return;
        ammoRemain = Mathf.Min(ammoRemain + amount, gunData.maxTotalAmmo);
        Debug.Log($"[Gun] 총알 {amount}개 획득! 현재 총알: {ammoRemain}/{gunData.maxTotalAmmo}");
    }

    private IEnumerator ReloadRoutine()
    {
        state = State.Reloading;
        if (gunAudioPlayer != null && gunData != null && gunData.reloadClip != null)
            gunAudioPlayer.PlayOneShot(gunData.reloadClip);

        yield return new WaitForSeconds(gunData.reloadTime);

        int ammoTofill = gunData.magCapacity - magAmmo;
        if (ammoRemain < ammoTofill) ammoTofill = ammoRemain;

        magAmmo += ammoTofill;
        ammoRemain -= ammoTofill;
        state = State.Ready;
    }
}