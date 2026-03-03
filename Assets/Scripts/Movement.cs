using UnityEngine;

public class Movement : MonoBehaviour
{
    /// <summary>
    /// 플레이어의 이동속도
    /// </summary>
    [SerializeField]
    private float moveSpeed;
    [SerializeField]
    private float increaseAmount;
    [SerializeField]
    private float increaseCycleTime;

    private float lastTime = 0f;

    /// <summary>
    /// 플레이어의 이동 방향
    /// 외부에서 이동 방향을 설정, 확인 할 수 있도록 프로퍼티로 정의함
    /// </summary>
    public Vector3 MoveDirection { get; set; } = Vector3.zero;

    private void Update()
    {
        transform.position += MoveDirection * moveSpeed * Time.deltaTime;

        if(Time.time - lastTime > increaseCycleTime)
        {
            moveSpeed += increaseAmount;
            lastTime = Time.time;
        }
    }
}
