using UnityEngine;

public class TextPulse : MonoBehaviour
{
    public float pulseSpeed = 5f;   // 속도
    public float scaleAmount = 0.2f; // 확대량 (기본 크기 대비 20%)

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        // 사인 함수를 이용해서 자연스럽게 커졌다 작아졌다
        float scale = 1 + Mathf.Sin(Time.time * pulseSpeed) * scaleAmount;
        transform.localScale = originalScale * scale;
    }
}
