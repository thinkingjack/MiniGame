using UnityEngine;

public class CardStabilizer : MonoBehaviour
{
    // 카드가 움직임이 거의 없는 상태인지 확인 프로퍼티
    // 속도 크기(velocity), (회전 속도 크기)angularVelocity 둘 다 매우 작으면 멈춘 상태로 판단
    public bool IsStopped =>
        rb.velocity.magnitude < 0.1f &&           // 속도 크기(실제 속력) 거의 없음
        rb.angularVelocity.magnitude < 0.1f;      // 회전 속도 크기 거의 없음

    private Rigidbody rb; // 카드 Rigidbody

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
}






