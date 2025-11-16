using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    public CardController card1;   // 첫 번째 카드
    public CardController card2;   // 두 번째 카드

    private bool gameFinished = false; // 성공 여부 플래그 (한 번 성공하면 더 이상 체크 안 함)

    void Update()
    {
        if (gameFinished) return;  // 이미 성공했으면 더 이상 검사 X

        // 두 카드 모두 앞면(Front)일 때 성공
        if (card1.IsFront && card2.IsFront)
        {
            gameFinished = true;
            OnSuccess("두 카드 모두 앞면!");
        }

        // 두 카드 모두 뒷면(Back)일 때 성공
        if (card1.IsBack && card2.IsBack)
        {
            gameFinished = true;
            //OnSuccess("두 카드 모두 뒷면!");
        }
    }

    // 성공 시 처리 (UI, 효과음, 애니메이션 등 예정)
    void OnSuccess(string message)
    {
        Debug.Log("성공! " + message);
        // UI 표시, 사운드, 파티클 등 추가 예정
    }
}
