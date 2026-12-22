[System.Serializable]
public class LootyStatus
{
    public float CurrentHealth;
    public float MaxHealth;
    public float AttackPower;
    public float MoveSpeed;

    public LootyStatus()
    {
        CurrentHealth = 0f;
        MaxHealth = 0f;
        AttackPower = 0f;
        MoveSpeed = 0f;
    }
}