using UnityEngine;
using UnityEngine.UI;

public class GaugeController : MonoBehaviour
{
    public Slider powerSlider;        // UI 슬라이더(파워 게이지)
    public float speed = 1.5f;        // 게이지 변화 속도

    private bool isIncreasing = true; // true면 증가, false면 감소
    private float powerValue = 0f;    // 0~1 사이의 현재 게이지 값
    private bool isActive = false;    // 게이지 동작 여부

    // 현재 파워(0~100) 계산용 프로퍼티
    public float CurrentPower => powerValue * 100f;

    void Update()
    {
        if (!isActive) return; // 비활성 상태면 return

#if UNITY_EDITOR
        // 에디터에서는 Space 누르는 동안만 게이지 작동
        bool isPressed = Input.GetKey(KeyCode.Space);
#else
        // 모바일은 터치 유지(Stationary 상태)일 때만 작동
        bool isPressed = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Stationary;
#endif

        // 누르고 있는 동안만 게이지 좌→우→좌 반복 이동
        if (isPressed)
        {
            // 증가/감소 방향에 따라 powerValue 변경
            powerValue += (isIncreasing ? 1 : -1) * Time.deltaTime * speed;

            // 1을 넘어가면 넘친 만큼 반대 방향으로 튕기기(왕복 처리)
            if (powerValue > 1f)
            {
                powerValue = 1f - (powerValue - 1f); // 튕겨서 되돌림
                isIncreasing = false;                // 감소 방향으로 전환
            }
            // 0보다 작아지면 반대 방향으로 튕기기
            else if (powerValue < 0f)
            {
                powerValue = -powerValue; // 0 아래로 내려간 만큼 튕김
                isIncreasing = true;      // 증가 방향으로 전환
            }

            // 슬라이더 값 업데이트
            if (powerSlider != null)
                powerSlider.value = powerValue;
        }
    }

    // 게이지 작동 시작
    public void StartGauge()
    {
        isActive = true;
        isIncreasing = true;
    }

    // 게이지 정지
    public void StopGauge()
    {
        isActive = false;
    }

    // 게이지 초기화
    public void ResetGauge()
    {
        powerValue = 0f;        // 값 리셋
        isIncreasing = true;    // 증가 상태 초기화
        isActive = false;       // 비활성화
        if (powerSlider != null)
            powerSlider.value = 0f; // UI 슬라이더 초기화
    }
}