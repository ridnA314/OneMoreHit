using UnityEngine;

public class Looty : MonoBehaviour
{
    //ToDo.server 미응답 시, so 기초 데이터를 이용하게끔 추후 추가
    [SerializeField] private LootyStatus _status;
    private LootyStatus _statusModifier = new LootyStatus();
    private LootyStatus _statusMultiplier = new LootyStatus();

    public float MoveSpeed => _status.MoveSpeed * (1 + _statusMultiplier.MoveSpeed) + _statusModifier.MoveSpeed;
    public float AttackPower => _status.AttackPower * (1 + _statusMultiplier.AttackPower) + _statusModifier.AttackPower;

    public float BaseMoveSpeed => _status.MoveSpeed;

    private void Start()
    {
        //Test
        OnSpawn();
    }

    public void OnSpawn()
    {
        ResetStatus();
    }

    private void ResetStatus()
    {
        if (_status == null)
        {
            _status = new LootyStatus();
        }

        //ToDo.outgame의 upgrade 수치에 맞춰서 status 조정

        _status.CurrentHealth = _status.MaxHealth;
    }
}
