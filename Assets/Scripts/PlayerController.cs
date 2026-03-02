using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /// <summary>
    /// 플레이어 이동 제어를 위한 Movement 컴포넌트
    /// </summary>
    private Movement movement;
    private float limitDeathY;

    private void Awake()
    {
        movement = GetComponent<Movement>();

        // 최초 이동 방향을 오른쪽으로 설정
        movement.MoveDirection = Vector3.right;

        // 현재 플레이어의 y위치에서 y/2 크기를 뺀 만큼이 사망하는 y 위치
        limitDeathY = transform.position.y - transform.localScale.y * 0.5f;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 현재 이동 방향이 Vector3.forward(0, 0, 1)이면 이동 방향을 Vector3.right(1, 0, 0)으로 설정
            // 현재 이동 방향이 Vector3.right(1, 0, 0)이면 이동 방향을 Vector3.forward(0, 0, 1)으로 설정
            // movement.MoveDirection == Vector3.forward ? Vector3.right : Vector3.forward; 삼항 연산자로 확인하고
            // movement.MoveDirection = movement.MoveDirection로 값을 넣어준다.
            movement.MoveDirection = movement.MoveDirection == Vector3.forward ? Vector3.right : Vector3.forward;
        }

        // 플레이어의 y위치가 limitDeathY보다 작으면 사망처리
        if(transform.position.y < limitDeathY)
        {
            Debug.Log("게임 오버");
        }
    }
}
