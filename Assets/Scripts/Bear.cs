using UnityEngine.AI;
using UnityEngine;
using System.Collections;
using System.Diagnostics.Eventing.Reader;
using UnityEngine;
using UnityEngine.AI; // AI, 내비게이션 시스템 관련 코드 가져오기

// 좀비 AI 구현
public class Bear : LivingEntity
{
    public LayerMask whatIsTarget; // 추적 대상 레이어
    public Transform Player;

    private LivingEntity targetEntity; // 추적 대상
    private NavMeshAgent navMeshAgent; // 경로 계산 AI 에이전트

    public ParticleSystem hitEffect; // 피격 시 재생할 파티클 효과
    public AudioClip deathSound; // 사망 시 재생할 소리
    public AudioClip hitSound; // 피격 시 재생할 소리

    private Animator zombieAnimator; // 애니메이터 컴포넌트
    private AudioSource zombieAudioPlayer; // 오디오 소스 컴포넌트
    private Renderer zombieRenderer; // 렌더러 컴포넌트

    public float damage = 20f; // 공격력
    public float timeBetAttack = 0.5f; // 공격 간격
    private float lastAttackTime; // 마지막 공격 시점

    private ZombieData zombieData; //**

    private float attackRange = 3.5f;


    // 추적할 대상이 존재하는지 알려주는 프로퍼티
    private bool hasTarget


    {
        get
        {
            // 추적할 대상이 존재하고, 대상이 사망하지 않았다면 true
            if (targetEntity != null && !targetEntity.dead)
            {
                return true;
            }

            // 그렇지 않다면 false
            return false;
        }
    }

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        zombieAnimator = GetComponent<Animator>();
        zombieAudioPlayer = GetComponent<AudioSource>();

        zombieRenderer = GetComponentInChildren<Renderer>();
        // 초기화
    }

    // 좀비 AI의 초기 스펙을 결정하는 셋업 메서드
    public void Setup(ZombieData zombieData)
    {
        startingHealth = zombieData.health;
        health = zombieData.health;

        damage = zombieData.damage;

        navMeshAgent.speed = zombieData.speed;

        zombieRenderer.material.color = zombieData.skinColor;

        this.zombieData = zombieData; // **

    }

    private void Start()
    {
        // 게임 오브젝트 활성화와 동시에 AI의 추적 루틴 시작
        StartCoroutine(UpdatePath());
        Player = GameObject.FindWithTag("Player").transform;
        if (navMeshAgent != null && navMeshAgent.enabled)
        {
            navMeshAgent.isStopped = false; // 시작 시점에 NavMeshAgent의 이동을 허용
        }
    }

    private void Update()
    {
        zombieAnimator.SetBool("HasTarget", hasTarget);
    }

    // 주기적으로 추적할 대상의 위치를 찾아 경로 갱신
    private IEnumerator UpdatePath()
    {
        // 살아 있는 동안 무한 루프
        while (!dead)
        {
            // 몬스터가 '멈춰있지 않은' 상태일 때 (공격이 끝났을 때)
            // 그리고 유효한 타겟이 있을 때만 추적!
            if (navMeshAgent != null && navMeshAgent.enabled && !navMeshAgent.isStopped && hasTarget)
            {
                // 타겟이 유효한지 다시 한번 확인하고, 없으면 null로 만들어서 타겟 재탐색 유도
                if (targetEntity == null || targetEntity.dead)
                {
                    targetEntity = null; // 타겟이 죽었거나 사라졌다면 null로 설정하여 재탐색 유도
                    zombieAnimator.SetBool("HasTarget", false); // 애니메이터도 멈춤 상태로 전환
                }
                else // 유효한 타겟이 있다면 추적
                {
                    navMeshAgent.SetDestination(targetEntity.transform.position);
                    zombieAnimator.SetBool("HasTarget", true); // 이동 애니메이션 켜기 (혹은 "isMoving")
                }
            }
            else // 몬스터가 멈춰있어야 할 때 (공격 중이거나, 타겟이 없거나, NavMeshAgent가 비활성화된 경우)
            {
                // NavMeshAgent 멈춤 상태 유지 및 애니메이션 끄기
                if (navMeshAgent != null && navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
                {
                    navMeshAgent.isStopped = true;
                }
                zombieAnimator.SetBool("HasTarget", false); // 이동 애니메이션 끄기

                // 타겟이 없으면 (또는 유효하지 않으면) 새 타겟 찾기
                if (targetEntity == null || targetEntity.dead) // 여기에 targetEntity == null 추가!
                {
                    // 주변 콜라이더에서 타겟을 찾는다.
                    Collider[] colliders = Physics.OverlapSphere(transform.position, 20f, whatIsTarget);
                    targetEntity = null; // 새로운 타겟을 찾기 전에 기존 타겟을 초기화

                    for (int i = 0; i < colliders.Length; i++)
                    {
                        LivingEntity livingEntity = colliders[i].GetComponent<LivingEntity>();

                        if (livingEntity != null && !livingEntity.dead)
                        {
                            targetEntity = livingEntity; // 새로운 타겟 발견!
                            break;
                        }
                    }
                }
            }

            yield return new WaitForSeconds(0.25f);
        }
    }


    // 데미지를 입었을 때 실행할 처리
    public override void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (!dead)
        {
            hitEffect.transform.position = hitPoint;
            hitEffect.transform.rotation = Quaternion.LookRotation(hitNormal);
            hitEffect.Play();

            zombieAudioPlayer.PlayOneShot(hitSound);
        }
        // LivingEntity의 OnDamage()를 실행하여 데미지 적용
        base.OnDamage(damage, hitPoint, hitNormal);
    }

    // 사망 처리
    private bool _hasDiedHandled = false;

    public override void Die()
    {
        // 중복 사망 처리 방지
        if (_hasDiedHandled) return;
        _hasDiedHandled = true;

        // optional: 디버그(한번만 찍힘)
        Debug.Log($"[Zombie] Die() handled for {gameObject.name} at time {Time.time}");

        // 기존 부모 처리
        base.Die();

        // disable colliders
        Collider[] zombieColliders = GetComponents<Collider>();
        for (int i = 0; i < zombieColliders.Length; i++)
        {
            if (zombieColliders[i] != null) zombieColliders[i].enabled = false;
        }

        // navMeshAgent 안전 처리
        if (navMeshAgent != null)
        {
            if (navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.ResetPath();
            }
            navMeshAgent.enabled = false;
        }

        // 애니메이터/사운드
        if (zombieAnimator != null) zombieAnimator.SetTrigger("Die");
        if (zombieAudioPlayer != null && deathSound != null) zombieAudioPlayer.PlayOneShot(deathSound);

        // 경험치 지급 (한 번만)
        if (GameManager.instance != null && zombieData != null)
        {
            GameManager.instance.AddXP(zombieData.xpValue);
            Debug.Log($"[XP] Gained {zombieData.xpValue} XP from {gameObject.name}");
        }


    }
    private void OnTriggerStay(Collider other)
    {
        if (dead) return;
        if (!dead && Time.time < lastAttackTime + timeBetAttack) return;

        LivingEntity attackTarget = other.GetComponent<LivingEntity>();
        if (attackTarget != null && attackTarget == targetEntity)
        {
            targetEntity = attackTarget;
            lastAttackTime = Time.time;

            navMeshAgent.isStopped = true;
            zombieAnimator.SetTrigger("Attack");
        }


        // 트리거 충돌한 상대방 게임 오브젝트가 추적 대상이라면 공격 실행
    }

    public void DoAttackDamage()
    {
        if (targetEntity != null && !targetEntity.dead)
        {
            if (Vector3.Distance(transform.position, targetEntity.transform.position) <= attackRange)
            {
                Vector3 hitPoint = targetEntity.transform.position;
                Vector3 hitNormal = transform.position - targetEntity.transform.position;

                targetEntity.OnDamage(damage, hitPoint, hitNormal);
                Debug.Log("공격 데미지 적용 성공!");
            }
            else
            {
                // 타겟이 공격 사거리 밖으로 벗어난 경우 (공격 시작 후 이동)
                Debug.Log("타겟이 공격 사거리 밖으로 벗어나 데미지 적용 안 함!");
            }
        }
    }

    public void OnAttackAnimationEnd()
    {

        navMeshAgent.isStopped = false;
        zombieAnimator.ResetTrigger("Attack");
        Debug.Log("공격 종료, 이동 재개");
    }
}


