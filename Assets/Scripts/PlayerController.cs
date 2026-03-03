using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private GameController gameController;

    /// <summary>
    /// 플레이어 이동 제어를 위한 Movement 컴포넌트
    /// </summary>
    private Movement movement;
    private float limitDeathY;

    private void Awake()
    {
        movement = GetComponent<Movement>();

        //// 최초 이동 방향을 오른쪽으로 설정
        //movement.MoveDirection = Vector3.right;

        // 현재 플레이어의 y위치에서 y/2 크기를 뺀 만큼이 사망하는 y 위치
        limitDeathY = transform.position.y - transform.localScale.y * 0.5f;
    }

    private IEnumerator Start()
    {
        while (true)
        {
            if(gameController.IsGameStart == true)
            {
                movement.MoveDirection = Vector3.right;

                yield break;
            }

            yield return null;
        }
    }

    private void Update()
    {
        // 게임 오버 상태라면 실행 x
        if(gameController.IsGameOver == true)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            // 현재 이동 방향이 Vector3.forward(0, 0, 1)이면 이동 방향을 Vector3.right(1, 0, 0)으로 설정
            // 현재 이동 방향이 Vector3.right(1, 0, 0)이면 이동 방향을 Vector3.forward(0, 0, 1)으로 설정
            // movement.MoveDirection == Vector3.forward ? Vector3.right : Vector3.forward; 삼항 연산자로 확인하고
            // movement.MoveDirection = movement.MoveDirection로 값을 넣어준다.
            movement.MoveDirection = movement.MoveDirection == Vector3.forward ? Vector3.right : Vector3.forward;
            // 방향을 전환할 때 마다 점수 추가
            // IncreaseScore에서 매개변수의 값을 정했기 때문에 여기에선 굳이 안 넣어도 된다.
            gameController.IncreaseScore();
        }

        // 플레이어의 y위치가 limitDeathY보다 작으면 사망처리
        if(transform.position.y < limitDeathY)
        {
            // 게임 컨트롤러에 있는 GameOver() 함수 실행
            gameController.GameOver();
        }
    }
}
