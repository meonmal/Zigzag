using UnityEngine;
using System.Collections;
using TMPro;

public class GameController : MonoBehaviour
{
    /// <summary>
    /// 게임 시작 시 FadeIn이 실행 되어야 하는 UI들
    /// </summary>
    [Header("GameStart UI")]
    [SerializeField]
    private FadeEffect[] fadeGameStart;
    /// <summary>
    /// 게임 시작 Panel 오브젝트
    /// </summary>
    [SerializeField]
    private GameObject panelGameStart;
    /// <summary>
    /// 게임 시작 시 최고 점수 출력용 Text UI
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI textGameStartBestScore;

    /// <summary>
    /// 게임에서 획득한 점수 출력용 Text UI 
    /// </summary>
    [Header("InGame UI")]
    [SerializeField]
    private TextMeshProUGUI textInGameScore;

    /// <summary>
    /// 게임 오버 Panel 오브젝트
    /// </summary>
    [Header("GameOver UI")]
    [SerializeField]
    private GameObject panelGameOver;
    /// <summary>
    /// 게임오버 되었을 때 게임에서 획득한 점수 출력용 Text UI
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI textGameOverScore;
    /// <summary>
    /// 시간 배율(Time.timeScale)이 0이 될 때까지 소요 시간
    /// </summary>
    [SerializeField]
    private float timeStopTime;
    /// <summary>
    /// 게임 오버 되었을 때 출력할 최고 점수 Text UI
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI textGameOverBestScore;

    /// <summary>
    /// 게임에서 획득한 점수 데이터
    /// </summary>
    private int currentScore;

    /// <summary>
    /// 게임 시작 여부를 나타내는 프로퍼티
    /// </summary>
    public bool IsGameStart { private set; get; } = false;
    /// <summary>
    /// 게임 오버 여부를 나타내는 프로퍼티
    /// </summary>
    public bool IsGameOver { private set; get; } = false;

    private IEnumerator Start()
    {
        // 시간 배율을 1로 설정
        Time.timeScale = 1f;

        int bestScore = PlayerPrefs.GetInt(Constants.BestScore);
        textGameStartBestScore.text = bestScore.ToString();

        // 게임 타이틀, "TAP TO PLAY" 텍스트의 FadeIn 효과 재생
        for( int i=0; i<fadeGameStart.Length; i++)
        {
            fadeGameStart[i].FadeIn();
        }

        // 마우스 왼쪽 버튼을 누르기 전까지 계속 실행된다.
        while (true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                GameStart();

                // 외부에서도 게임 시작을 알 수 있도록 만든다.
                IsGameStart = true;

                yield break;
            }

            yield return null;
        }
    }

    /// <summary>
    /// 게임이 시작되면 실행될 함수
    /// 마우스 왼쪽 버튼을 눌러야 실행된다.
    /// </summary>
    public void GameStart()
    {
        // panelGameStart 게임 오브젝트 비활성화
        panelGameStart.SetActive(false);
        // InGame 점수 출력용 Text UI 활성화
        textInGameScore.gameObject.SetActive(true);
    }

    /// <summary>
    /// 점수를 더하고 출력하는 함수
    /// </summary>
    /// <param name="score">더할 점수(보통은 1이다)</param>
    public void IncreaseScore(int score = 1)
    {
        // score 만큼 현재 점수(currentScore) 증가
        currentScore += score;
        // 변경된 점수(currentScore) 정보를 Text UI에 갱신
        textInGameScore.text = currentScore.ToString();
    }

    public void GameOver()
    {
        // 외부 클래스에서 게임 오버를 알 수 있도록 한다.
        IsGameOver = true;
        // 게임 오버 되었을 때 출력되는 현재 스테이지 획득 점수
        textGameOverScore.text = currentScore.ToString();
        // InGame 점수 출력용 Text UI 비활성화
        textInGameScore.gameObject.SetActive(false);
        // 게임 오버 UI들을 담은 Panel 오브젝트 활성화
        panelGameOver.SetActive(true);

        int bestScore = PlayerPrefs.GetInt(Constants.BestScore);
        if(currentScore > bestScore)
        {
            PlayerPrefs.SetInt(Constants.BestScore, currentScore);
            textGameOverBestScore.text = currentScore.ToString();
        }
        else
        {
            textGameOverBestScore.text = bestScore.ToString();
        }

            // SlowAndStopTime 실행
            StartCoroutine(nameof(SlowAndStopTime));
    }

    private IEnumerator SlowAndStopTime()
    {
        // 시간 배율을 0.5로 설정
        Time.timeScale = 0.5f;

        float percent = 0;

        while(percent < 1)
        {
            percent += Time.deltaTime / timeStopTime;

            yield return null;
        }

        // 시간 배율을 0배로 설정해 오브젝트들을 멈춘다(Player, Tile)
        Time.timeScale = 0;
    }
}
