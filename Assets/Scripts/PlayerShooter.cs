using UnityEngine;
using UnityEngine.UIElements;

// 주어진 Gun 오브젝트를 쏘거나 재장전
// 알맞은 애니메이션을 재생하고 IK를 사용해 캐릭터 양손이 총에 위치하도록 조정
public class PlayerShooter : MonoBehaviour
{
    public Gun gun;
    public Transform gunPivot;
    public Transform leftHandMount;
    public Transform rightHandMount;

    public float bodyRotationSpeed = 720f;
    public float pivotRotationSpeed = 1000f;

    private PlayerInput playerInput;
    private Animator playerAnimator;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        playerAnimator = GetComponent<Animator>();
        if (playerInput == null) Debug.LogError("[PlayerShooter] PlayerInput 없음");
        if (gun == null) Debug.LogWarning("[PlayerShooter] Gun이 할당되지 않음");
    }

    private void Update()
    {
        if (playerInput == null) return;

        Vector3 aimPos = playerInput.MouseWorldPos;

        // 몸체 회전 (y만)
        Vector3 bodyDir = aimPos - transform.position;
        bodyDir.y = 0f;
        if (bodyDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetBodyRot = Quaternion.LookRotation(bodyDir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetBodyRot, bodyRotationSpeed * Time.deltaTime);
        }

        // gunPivot 회전 (y만)
        if (playerInput.fire && gun != null)
        {
            Transform originTransform = (gun != null && gun.muzzle != null) ? gun.muzzle : gun.fireTransform;
            if (originTransform == null)
            {
                gun.Fire();
            }
            else
            {
                Camera cam = Camera.main;
                Vector3 dir;

                if (cam != null)
                {
                    // 카메라 레이를 만들고, "originTransform의 Y 높이"로 정의한 평면과 교차점을 구한다.
                    Ray camRay = cam.ScreenPointToRay(playerInput.MouseScreenPos); // PlayerInput에 MouseScreenPos가 없으면 Input.mousePosition으로 변경
                    Plane horizPlane = new Plane(Vector3.up, originTransform.position); // 총구 높이 평면

                    float enter;
                    Vector3 aimPoint;
                    if (horizPlane.Raycast(camRay, out enter))
                    {
                        aimPoint = camRay.GetPoint(enter); // 카메라 레이와 muzzle 높이 평면의 교점
                    }
                    else
                    {
                        // 안전 fallback: 카메라의 멀리 있는 점을 사용하되 y는 muzzle 높이로 보정
                        Vector3 farPoint = camRay.GetPoint(100f);
                        aimPoint = new Vector3(farPoint.x, originTransform.position.y, farPoint.z);
                    }

                    // 최종 방향: muzzle(또는 originTransform) -> aimPoint (y는 muzzle 높이로 맞춰져있음)
                    dir = (aimPoint - originTransform.position).normalized;
                }
                else
                {
                    // 카메라가 없는 경우: MouseWorldPos의 y를 muzzle 높이로 맞춘 뒤 사용
                    Vector3 aim = playerInput.MouseWorldPos;
                    aim.y = originTransform.position.y;
                    dir = (aim - originTransform.position).normalized;
                }

                // origin을 총구 앞쪽으로 소량 이동시켜 자기 콜라이더 회피
                float originOffset = 0.18f; // 필요하면 0.25f 등으로 늘려보자
                Vector3 origin = originTransform.position + dir * originOffset;

                // 이제 Gun에게 origin + 방향으로 발사하라고 요청
                gun.FireWithDirectionFrom(origin, dir);
            }
        }

        else if (playerInput.reload && gun != null)
        {
            if (gun.Reload() && playerAnimator != null) playerAnimator.SetTrigger("Reload");
        }

        // UI 업데이트(선택)
        if (gun != null && UIManager.instance != null) UIManager.instance.UpdateAmmoText(gun.magAmmo, gun.ammoRemain);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (playerAnimator == null) return;

        if (gunPivot != null)
        {
            gunPivot.position = playerAnimator.GetIKHintPosition(AvatarIKHint.RightElbow);
        }

        if (leftHandMount != null)
        {
            playerAnimator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1.0f);
            playerAnimator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1.0f);
            playerAnimator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandMount.position);
            playerAnimator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandMount.rotation);
        }

        if (rightHandMount != null)
        {
            playerAnimator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1.0f);
            playerAnimator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1.0f);
            playerAnimator.SetIKPosition(AvatarIKGoal.RightHand, rightHandMount.position);
            playerAnimator.SetIKRotation(AvatarIKGoal.RightHand, rightHandMount.rotation);
        }
    }
}