using UnityEngine;
using System.Collections;

public class Tile : MonoBehaviour
{
    /// <summary>
    /// 타일이 아래로 떨어지는 시간
    /// </summary>
    [SerializeField]
    private float falldownTime = 2;

    /// <summary>
    /// 타일 추락 설정을 위한 Rigidbody
    /// </summary>
    private Rigidbody rigid;
    /// <summary>
    /// 타일 재배치를 위한 컴포넌트
    /// </summary>
    private TileSpawner tileSpawner;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// 타일 오브젝트가 생성될 때 TileSpawner에서 호출된다.
    /// 매개변수로 받아온 tileSpawner(파란색)를 멤버 변수 tileSpawner(하얀색)에 저장한다.
    /// </summary>
    /// <param name="tileSpawner"></param>
    public void Setup(TileSpawner tileSpawner)
    {
        this.tileSpawner = tileSpawner;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(nameof(FallDownAndRespawnTile));
        }
    }

    /// <summary>
    /// 타일이 아래로 떨어지게 만드는 코루틴 함수
    /// 굳이 코루틴으로 사용하는 이유 :
    /// 플레이어가 빠져 나갔다고 해서 바로 실행하는게 아니라
    /// 아주 잠깐은 대기하고 실행해야 하기 때문에 코루틴을 쓴 것으로 생각 됨
    /// </summary>
    /// <returns></returns>
    private IEnumerator FallDownAndRespawnTile()
    {
        yield return new WaitForSeconds(0.1f);

        // 물리가 적용 되도록 설정 (중력을 받아 아래로 떨어진다.)
        rigid.isKinematic = false;

        yield return new WaitForSeconds(falldownTime);

        // 물리가 적용되지 않도록 설정
        rigid.isKinematic = true;

        // 처음부터 생성되어 있는 StartGround, FirstTile은 삭제
        // TileSpawner에 의해 생성된 타일은 재사용
        if(tileSpawner != null)
        {
            tileSpawner.SpawnTile(transform);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
