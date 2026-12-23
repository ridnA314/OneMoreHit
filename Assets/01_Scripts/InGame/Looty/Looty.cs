using UnityEngine;

public class Looty : MonoBehaviour
{
    // 초기 능력치. 서버의 기획 데이터가 있으면 그 값으로 바뀐다
    [SerializeField] private LootyStatus _status;
    private LootyStatus _statusModifier = new LootyStatus();
    private LootyStatus _statusMultiplier = new LootyStatus();

    public float MoveSpeed => _status.MoveSpeed * (1 + _statusMultiplier.MoveSpeed) + _statusModifier.MoveSpeed;
    public float AttackPower => _status.AttackPower * (1 + _statusMultiplier.AttackPower) + _statusModifier.AttackPower;

    public float BaseMoveSpeed => _status.MoveSpeed;

    private void Awake()
    {
        if (PlayerDataManager.GameData == null) return;

        // 현재 체력이 기획 데이터에 섞이지 않게 복사해서 쓴다
        LootyStatus initial = PlayerDataManager.GameData.Looty;
        _status = new LootyStatus
        {
            MaxHealth = initial.MaxHealth,
            AttackPower = initial.AttackPower,
            MoveSpeed = initial.MoveSpeed,
        };
    }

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
