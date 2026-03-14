using System.Diagnostics.Eventing.Reader;
//using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

// 플레이어 캐릭터를 조작하기 위한 사용자 입력을 감지
// 감지된 입력값을 다른 컴포넌트들이 사용할 수 있도록 제공
public class PlayerInput : MonoBehaviour
{
    public string horizontalAxisName = "Horizontal";
    public string verticalAxisName = "Vertical";
    public string fireButtonName = "Fire1";
    public string reloadButtonName = "Reload";

    // 입력값 (읽기 전용 외부 접근 허용)
    public float horizontal { get; private set; }
    public float vertical { get; private set; }
    public bool fire { get; private set; }
    public bool reload { get; private set; }

    // 마우스 위치
    public Vector2 MouseScreenPos { get; private set; } // 스크린 좌표
    public Vector3 MouseWorldPos { get; private set; } // 월드 좌표 (플레이어 높이 기준 평면)

    private void Update()
    {
        // 게임 오버 등 별도 체크가 필요하면 여기서 처리
        // 키 입력 (디지털 느낌: GetAxisRaw)
        horizontal = Input.GetAxisRaw(horizontalAxisName);
        vertical = Input.GetAxisRaw(verticalAxisName);

        // 버튼
        fire = Input.GetButton(fireButtonName);
        reload = Input.GetButtonDown(reloadButtonName);

        // 마우스 포지션
        MouseScreenPos = Input.mousePosition;

        // Screen -> World: 플레이어 높이를 기준으로 평면에 투영(탑다운에 적합)
        Camera cam = Camera.main;
        if (cam != null)
        {
            Plane plane = new Plane(Vector3.up, transform.position); // 플레이어 높이 평면
            Ray ray = cam.ScreenPointToRay(MouseScreenPos);
            float enter;
            if (plane.Raycast(ray, out enter))
            {
                MouseWorldPos = ray.GetPoint(enter);
            }
            else
            {
                // fallback: 카메라 앞 방향의 가까운 점
                MouseWorldPos = transform.position + cam.transform.forward * 5f;
            }
        }
        else
        {
            MouseWorldPos = transform.position + Vector3.forward * 5f;
        }
    }
}