
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeTransition : MonoBehaviour
{
    public Image fade;
    public float duration = 1f;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            fade.color = new Color(0, 0, 0, 1 - t / duration);
            yield return null;
        }
    }

    public void ChangeScene()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            fade.color = new Color(0, 0, 0, t / duration);
            yield return null;
        }

        SceneManager.LoadScene("GameScene");
    }
}
