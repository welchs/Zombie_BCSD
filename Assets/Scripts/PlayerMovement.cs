using UnityEngine;

// 플레이어 캐릭터를 사용자 입력에 따라 움직이는 스크립트
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public bool normalizeDiagonal = true;

    private PlayerInput playerInput;
    private Rigidbody rb;
    private Animator animator;
    private float lastAnimMoveValue = 0f;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (playerInput == null) Debug.LogError("[PlayerMovement] PlayerInput 없음");
        if (rb == null) Debug.LogError("[PlayerMovement] Rigidbody 없음");
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (playerInput == null || rb == null) return;

        float h = playerInput.horizontal;
        float v = playerInput.vertical;

        // 카메라 기준 이동 (화면 위/오른쪽)
        Camera cam = Camera.main;
        Vector3 camForward, camRight;
        if (cam != null)
        {
            camForward = cam.transform.forward;
            camRight = cam.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
        }
        else
        {
            camForward = Vector3.forward;
            camRight = Vector3.right;
        }

        Vector3 moveDir = camForward * v + camRight * h;

        if (normalizeDiagonal && moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        Vector3 displacement = moveDir * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + displacement);

        // 애니메이터에 Move값 전달 (선택)
        if (animator != null)
        {
            float animVal = Mathf.Clamp01(Mathf.Abs(h) + Mathf.Abs(v));
            lastAnimMoveValue = Mathf.MoveTowards(lastAnimMoveValue, animVal, 10f * Time.fixedDeltaTime);
            animator.SetFloat("Move", lastAnimMoveValue);
        }
    }

    // 디버그용: Scene뷰에서 방향 가시화
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        if (playerInput == null) return;

        Vector3 dir = (Camera.main != null ? Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized : Vector3.forward) * playerInput.vertical
                      + (Camera.main != null ? Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up).normalized : Vector3.right) * playerInput.horizontal;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position + Vector3.up * 0.1f, transform.position + Vector3.up * 0.1f + dir.normalized);
    }
}