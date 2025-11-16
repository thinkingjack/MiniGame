using UnityEngine;
using UnityEngine.UI;

public class TestGameManager : MonoBehaviour
{
    public RectTransform directionArrow;  // 방향 게이지의 화살표 UI
    public Slider powerGauge;             // 파워 게이지 슬라이더
    public Transform spawnPoint;          // 병뚜껑 생성 위치
    public GameObject bottleCapPrefab;    // 병뚜껑 프리팹

    private DirectionGauge directionGauge; // 방향 게이지 스크립트
    private GaugeController powerGaugeCtrl; // 파워 게이지 스크립트
    private GameObject currentCap;          // 현재 생성된 병뚜껑 오브젝트

    private float selectedAngle;  // 선택된 방향(각도)
    private float selectedPower;  // 선택된 파워

    // 게임 단계 관리
    private enum GamePhase { Direction, Power }
    private GamePhase currentPhase = GamePhase.Direction;

    void Start()
    {
        // 컴포넌트 가져오기
        directionGauge = GetComponent<DirectionGauge>();
        powerGaugeCtrl = GetComponent<GaugeController>();

        // UI 요소 연결하기
        directionGauge.arrow = directionArrow;
        powerGaugeCtrl.powerSlider = powerGauge;

        // 초기화
        directionGauge.ResetGauge();
        powerGaugeCtrl.ResetGauge();
    }

    void Update()
    {
#if UNITY_EDITOR
        // PC: Space 키로 시작(press down), 끝(press up)
        bool pressedDown = Input.GetKeyDown(KeyCode.Space);
        bool pressedUp = Input.GetKeyUp(KeyCode.Space);
#else
        // 모바일: 터치 시작/종료 감지
        bool pressedDown = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
        bool pressedUp = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended;
#endif

        // 현재 단계에 따라 처리
        switch (currentPhase)
        {
            case GamePhase.Direction:
                HandleDirectionPhase(pressedDown, pressedUp);
                break;

            case GamePhase.Power:
                HandlePowerPhase(pressedDown, pressedUp);
                break;
        }
    }

    // 방향 게이지 처리
    void HandleDirectionPhase(bool pressedDown, bool pressedUp)
    {
        if (pressedDown)
        {
            directionGauge.ResetGauge();  // 매번 초기화
            directionGauge.StartGauge();  // 방향 게이지 시작
        }

        if (pressedUp)
        {
            selectedAngle = directionGauge.CurrentDirection; // 최종 각도 저장
            directionGauge.StopGauge();                      // 방향 게이지 정지

            // 다음 단계(파워 게이지)로 전환
            currentPhase = GamePhase.Power;
            powerGaugeCtrl.ResetGauge();
            powerGaugeCtrl.StartGauge();

            // 병뚜껑 생성
            currentCap = Instantiate(bottleCapPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    // 파워 게이지 단계 처리
    void HandlePowerPhase(bool pressedDown, bool pressedUp)
    {
        if (pressedDown)
        {
            powerGaugeCtrl.StartGauge(); // 누르는 동안 파워 게이지 움직이기
        }

        if (pressedUp)
        {
            selectedPower = powerGaugeCtrl.CurrentPower; // 파워 저장
            powerGaugeCtrl.StopGauge();                 // 파워 게이지 정지

            Shoot();                                    // 발사
            currentPhase = GamePhase.Direction;         // 다시 방향 선택 단계로
        }
    }

    // 발사 처리
    void Shoot()
    {
        if (currentCap == null) return;

        Rigidbody rb = currentCap.GetComponent<Rigidbody>();

        // 선택된 각도 기반으로 방향 회전 값 생성
        Quaternion directionRot = Quaternion.Euler(0, selectedAngle, 0);

        // 지정된 방향 + 파워 값으로 힘 가함
        rb.AddForce(directionRot * Vector3.forward * selectedPower * 0.03f, ForceMode.Impulse);

        // 병뚜껑 회전 랜덤
        rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);
    }
}