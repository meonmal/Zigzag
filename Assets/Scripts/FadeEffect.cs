using System.Collections;
using TMPro;
using UnityEngine;

public class FadeEffect : MonoBehaviour
{
    /// <summary>
    /// 페이드 효과가 완료되는 시간
    /// </summary>
    [SerializeField]
    private float fadeTime = 0.5f;
    /// <summary>
    /// 페이드 효과가 적용되는 값을 직선이 아닌 곡선으로 설정할 때 사용
    /// </summary>
    [SerializeField]
    private AnimationCurve fadeCurve;
    
    /// <summary>
    /// 페이드 효과가 적용되는 Text UI
    /// </summary>
    private TextMeshProUGUI fadeText;

    private void Awake()
    {
        fadeText = GetComponent<TextMeshProUGUI>();
    }

    public void FadeIn()
    {
        // UI의 알파값이 0에서 1로 변환
        StartCoroutine(Fade(0, 1));
    }

    /// <summary>
    /// UI의 알파값을 바꾸는 코루틴 함수
    /// </summary>
    /// <param name="start">시작 알파값</param>
    /// <param name="end">종료 알파값</param>
    /// <returns></returns>
    private IEnumerator Fade(float start, float end)
    {
        float percent = 0;

        while(percent < 1)
        {
            // percent를 시간 단위로 늘린다. (fadeTime 시간 동안 while문 재생)
            percent += Time.deltaTime / fadeTime;

            Color color = fadeText.color;
            /// Mathf.Lerp()는 두 값 사이에 있는 특정 값에 대한 보간 메소드다.
            /// 예를 들어 start 값을 0, end 값을 100이라고 하고 t는 0.3이라 가정 한다면
            /// 이 0.3 위치의 값은 30이 되는 것이다.
            /// Evaluate()는 fadeCurve 그래프에서 x축 값이 percent일 때 y축 값을 반환한다.
            color.a = Mathf.Lerp(start, end, fadeCurve.Evaluate(percent));
            fadeText.color = color;

            yield return null;

        }
    }

}
