using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [SerializeField]
    private GameController gameController;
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

    /// <summary>
    /// 타일을 생성하는 함수
    /// Tile의 Setup()은 여기에서 실행된다.
    /// </summary>
    private void CreateTile()
    {
        // tilePrefab 오브젝트를 생성하고 tileSpawner의 자식으로 배치
        GameObject clone = Instantiate(tilePrefab, transform);
        // 타일이 재생성될 때 TileSpawner가 필요하기 때문에 Setup() 메소드 매개변수로 넘겨준다.
        clone.GetComponent<Tile>().Setup(this);
        clone.transform.GetChild(1).GetComponent<Item>().Setup(gameController);
        // 타일 위치 설정
        SpawnTile(clone.transform);
    }

    /// <summary>
    /// 타일을 랜덤으로 배치하는 함수
    /// </summary>
    /// <param name="tile">배치할 타일</param>
    public void SpawnTile(Transform tile)
    {
        // 0과 1 중 임의의 숫자 생성
        // 0이 나오면 currentTile의 오른쪽에
        // 1이 나오면 currentTile의 앞쪽에 타일 배치
        int index = Random.Range(0, 2);

        Vector3 addPosition = index == 0 ? Vector3.right : Vector3.forward;
        tile.position = currentTile.position + addPosition;

        int spawnItem = Random.Range(0, 100);
        if(spawnItem < 20)
        {
            tile.GetChild(1).gameObject.SetActive(true);
        }

        // 마지막에 설정한 tile을 currentTile로 설정 (다음 타일을 배치할 때 위치 저오 활용)
        currentTile = tile;
    }
}
