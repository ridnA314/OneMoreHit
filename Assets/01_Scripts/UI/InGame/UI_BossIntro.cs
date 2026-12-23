using System.Collections;
using UnityEngine;

// 마왕전으로 넘어갈 때의 암전. 어두워진 화면에 마왕의 한마디를 띄운다
public class UI_BossIntro : MonoBehaviour
{
    // 암막은 켜져 있는 동안 메뉴 버튼 클릭도 막는다
    [SerializeField] private CanvasGroup _curtain;
    [SerializeField] private CanvasGroup _message;

    [SerializeField] private float _darkenDuration = 1.2f;
    [SerializeField] private float _messageFadeDuration = 0.8f;
    [SerializeField] private float _messageHoldDuration = 2f;
    [SerializeField] private float _brightenDuration = 1.2f;

    private void Awake()
    {
        _curtain.gameObject.SetActive(false);
    }

    public IEnumerator Darken()
    {
        _message.alpha = 0f;
        _curtain.gameObject.SetActive(true);
        yield return Fade(_curtain, 0f, 1f, _darkenDuration);
    }

    public IEnumerator ShowMessage()
    {
        yield return Fade(_message, 0f, 1f, _messageFadeDuration);
        yield return new WaitForSeconds(_messageHoldDuration);
        yield return Fade(_message, 1f, 0f, _messageFadeDuration);
    }

    public IEnumerator Brighten()
    {
        yield return Fade(_curtain, 1f, 0f, _brightenDuration);
        _curtain.gameObject.SetActive(false);
    }

    private static IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        group.alpha = to;
    }
}
