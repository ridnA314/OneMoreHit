using UnityEngine;

// 피격 위치에 문자를 생성한다
public class HitTextSpawner : MonoBehaviour, IHitReaction
{
    [SerializeField] private HitText _hitTextPrefab;
    [SerializeField] private string _message = "톡";

    public void React(ClickInfo clickInfo)
    {
        HitText hitText = Instantiate(_hitTextPrefab, clickInfo.HitPosition, Quaternion.identity);
        hitText.Show(_message);
    }
}
