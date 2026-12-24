public enum GameState
{
    Ready,
    Playing,
    Paused,

    // 버튼으로 마왕을 불러 Looty가 마몽을 마구 때리는 연출 중
    BossCall,

    // 파밍 시간이 다 되어 마왕전으로 넘어가는 연출 중
    BossIntro,
    GameOver,
    GameClear,
}
