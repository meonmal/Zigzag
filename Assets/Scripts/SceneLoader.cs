using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    /// <summary>
    /// 씬을 로드하는 함수
    /// </summary>
    /// <param name="sceneName">로드할 씬의 이름</param>
    public void LoadScene(string sceneName = "")
    {
        // Equals()는 == 과 똑같은 역할을 한다.
        // 즉, 아래 if문의 조건의 의미는 매개변수가 비어 있으면 실행하라는 의미다.
        if (sceneName.Equals(""))
        {
            // 현재 씬을 다시 로드
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        // 만약 매개변수가 비어있지 않으면
        else
        {
            // 매개변수에 입력된 문자열의 씬 로드
            SceneManager.LoadScene(sceneName);
        }
    }
}
