using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    [SerializeField] private Image fadeImage;
    [SerializeField] private TMP_Text fadeText;
    private Animator anim;

    private void Awake()
    {
        Instance = this;
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeText.color = new Color(1, 1, 1, 0);
    }

    public IEnumerator FadeIn(float duration)
    {
        //trigger text animator (text is children inside of fade image)
        anim = fadeText.GetComponent<Animator>();
        anim.SetTrigger("FadeIn");

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float a = Mathf.Clamp01(t / duration);
            fadeImage.color = new Color(0, 0, 0, a);
            fadeText.color = new Color(1, 1, 1, a);
            yield return null;
        }

        fadeImage.color = Color.black;
        fadeText.color = Color.white;
    }
}
