using UnityEngine;

public class DirectionGauge : MonoBehaviour
{
    public RectTransform arrow;      // 회전 화살표 
    public float rotateSpeed = 100f; // 화살표가 회전하는 속도
    public float maxAngle = 60f;     // 회전할 수 있는 최대 각도

    private bool isIncreasing = true; // true면 각도가 증가(오른쪽), false면 감소(왼쪽)
    private float currentAngle = 0f;  // 현재 회전 각도
    private bool isActive = false;    // 게이지 활성화 여부

    // 현재 방향 읽는 프로퍼티
    public float CurrentDirection => currentAngle;

    void Update()
    {
        if (!isActive) return; // 비활성 상태면 동작 안 함

#if UNITY_EDITOR
        // 에디터에서는 Space 키를 누르는 동안 회전
        bool isPressed = Input.GetKey(KeyCode.Space);
#else
        // 모바일에서는 터치 유지 중일 때만 회전
        bool isPressed = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Stationary;
#endif

        // 누르고 있는 동안만 좌우로 왕복 회전
        if (isPressed)
        {
            float delta = rotateSpeed * Time.deltaTime;

            // 증가 방향이면 각도 증가, 아니면 감소
            currentAngle += isIncreasing ? delta : -delta;

            // 최대 각도에 도달하면 방향 반전
            if (currentAngle >= maxAngle)
            {
                currentAngle = maxAngle;
                isIncreasing = false;
            }
            // 최소 각도(-maxAngle) 도달하면 방향 반전
            else if (currentAngle <= -maxAngle)
            {
                currentAngle = -maxAngle;
                isIncreasing = true;
            }

            // 화살표 UI 회전 적용 (UI는 z축 회전)
            arrow.localRotation = Quaternion.Euler(0, 0, -currentAngle);
        }
    }

    // 게이지 시작 (회전 가능 상태)
    public void StartGauge()
    {
        isActive = true;
        isIncreasing = true;
    }

    // 게이지 정지
    public void StopGauge() => isActive = false;

    // 게이지 초기화
    public void ResetGauge()
    {
        currentAngle = 0f;                       // 각도 초기화
        isIncreasing = true;                     // 증가 방향으로 초기화
        isActive = false;                        // 비활성 상태로 전환
        if (arrow != null) arrow.localRotation = Quaternion.identity; // 화살표 원위치
    }
}