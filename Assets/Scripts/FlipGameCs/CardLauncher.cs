using UnityEngine;

public class CardLauncher : MonoBehaviour
{

    public Rigidbody[] cards;   // 힘 적용할 카드 Rigidbody 배열 (2개)

    public float gaugeSpeed = 1.5f; // 게이지가 위아래로 움직이는 속도
    public float maxForce = 12f;    // 최대 힘 (게이지 100%일 때)

    private float gaugeValue = 0f;       // 0~1 사이로 움직이는 게이지 값
    private bool isCharging = false;     // 게이지가 현재 움직이는 중인지
    private bool gaugeIncreasing = true; // true면 증가, false면 감소

    void Update()
    {
        HandleGauge();   // 게이지 움직임 처리
        HandleInput();   // 입력 처리 (Space 누름/뗌)
    }

    // 게이지 왕복 처리
    void HandleGauge()
    {
        if (!isCharging) return; // 충전 중일 때만 게이지 움직임

        if (gaugeIncreasing)
        {
            gaugeValue += Time.deltaTime * gaugeSpeed;

            // 최대치 도달 시 방향 반전
            if (gaugeValue >= 1f)
            {
                gaugeValue = 1f;
                gaugeIncreasing = false;
            }
        }
        else
        {
            gaugeValue -= Time.deltaTime * gaugeSpeed;

            // 최소치 도달 시 방향 반전
            if (gaugeValue <= 0f)
            {
                gaugeValue = 0f;
                gaugeIncreasing = true;
            }
        }
    }

    // 입력 처리: Space 눌렀을 때 시작, 뗐을 때 발사
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isCharging = true;      // 게이지 시작
            gaugeValue = 0f;        // 초기화
            gaugeIncreasing = true; // 처음은 증가 방향
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            isCharging = false;         // 게이지 멈춤
            ApplyForceToCards(gaugeValue); // 현재 게이지 비율(0~1)만큼 힘 적용
        }
    }

    // 카드 두 장에 힘을 가하는 실제 물리 기능
    void ApplyForceToCards(float power)
    {
        // power(0~1) → 실제 힘으로 변환
        float force = maxForce * power;

        foreach (var rb in cards)
        {
            // 위로 치는 힘 (핵심 반동)
            rb.AddForce(Vector3.up * force, ForceMode.Impulse);

            // 현실감 있게 살짝 앞으로 가는 힘 추가
            rb.AddForce(transform.forward * (force * 0.3f), ForceMode.Impulse);

            // 회전 랜덤 토크 (카드가 뒤집히는 느낌)
            rb.AddTorque(new Vector3(
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f)
            ), ForceMode.Impulse);
        }
    }
}