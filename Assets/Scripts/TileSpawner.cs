using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    /// <summary>
    /// 맵에 배치되는 타일 프리팹
    /// </summary>
    [SerializeField]
    private GameObject tilePrefab;
    /// <summary>
    /// 현재 타일 Trasform 정보 (새로운 타일의 생성 위치 설정에 사용)
    /// </summary>
    [SerializeField]
    private Transform currentTile;
    /// <summary>
    /// 게임을 시작할 때 생성되는 타일 개수
    /// </summary>
    [SerializeField]
    private int spawnTileCountAtStart = 100;

    private void Awake()
    {
        // spawnTileCountAtStart의 횟수 만큼 CreateTile() 호출
        for(int i=0; i<spawnTileCountAtStart; i++)
        {
            CreateTile();
        }
    }

    private void CreateTile()
    {
        // tilePrefab 오브젝트를 생성하고 tileSpawner의 자식으로 배치
        GameObject clone = Instantiate(tilePrefab, transform);

        SpawnTile(clone.transform);
    }

    private void SpawnTile(Transform tile)
    {
        // 0과 1 중 임의의 숫자 생성
        // 0이 나오면 currentTile의 오른쪽에
        // 1이 나오면 currentTile의 앞쪽에 타일 배치
        int index = Random.Range(0, 2);

        Vector3 addPosition = index == 0 ? Vector3.right : Vector3.forward;
        tile.position = currentTile.position + addPosition;

        // 마지막에 설정한 tile을 currentTile로 설정 (다음 타일을 배치할 때 위치 저오 활용)
        currentTile = tile;
    }
}
