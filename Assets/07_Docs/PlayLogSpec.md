# 플레이 기록 Spec

**문서 상태**　초안 (2026-12-23)　　**관련 문서**　`GameJam 클릭커 기획서.md` 07장

동의한 계정의 플레이를 회차마다 한 행씩 `play_runs` 테이블에 모아 밸런스를 조정할 때 본다.

## 1. 동의

| 항목 | 규칙 |
| --- | --- |
| 묻는 때 | 로그인한 직후, 아직 답하지 않은 계정에만 묻는다. 이미 가입한 계정에도 한 번 묻는다 |
| 성격 | 선택 동의. 거절해도 게임은 똑같이 하고, 다시 묻지 않는다 |
| 바꾸기 | 일시 정지 화면의 `플레이 기록 제공` 버튼 |
| 철회 | 답을 저장하는 순간 DB의 트리거가 그 계정의 `play_runs`와 `play_run_archives`를 모두 지운다 |
| 저장 위치 | `players`의 `is_play_log_agreed`, `play_log_consent_version`, `play_log_answered_at`(DB가 적는 시각) |
| 막는 곳 | 동의하지 않은 계정의 기록은 클라이언트가 보내지 않고, 보내도 RLS가 거부한다 |

모으는 항목이나 동의 문구(`UI_PlayLogConsentScreen` 프리팹의 `UI_Body`)를 바꾸면 `PlayLogConsent.CurrentVersion`을 1 올린다. 그러면 모두에게 다시 묻고, 답하기 전에는 적지 않는다.

## 2. 모으는 것

컬럼의 뜻은 서버 저장소의 `20261223001000_add_play_logs.sql`에 적혀 있다.

- 진행: 게임 버전, 결과, 파밍 시간, 번 골드, 클릭 수, 나온 보따리·연 보따리·판 아이템의 수
- `purchases`: 산 강화의 종류, 단계, 레벨, 비용, 산 때의 파밍 시간
- `timeline`: 파밍 10초마다 적은 누적값(골드, 클릭, 보따리, 아이템). 간격은 `PlayRunRecorder._sampleInterval`
- `skills`: 그 회차에 갖고 있던 스킬
- 마왕전: 들어간 횟수, 마지막 마왕전의 시간과 두 캐릭터의 남은 체력

읽을 때 주의할 것

- 회차 중간에 동의하면 앞부분이 없다. 회차 전체가 필요한 분석은 `recorded_from = 0`인 행만 쓴다.
- 기획 수치의 버전은 따로 적지 않는다. 수치를 바꾼 뒤의 기록만 보려면 `created_at`으로 거른다.
- 마왕을 호출한 회차는 `farming_time`이 제한 시간으로 건너뛴다. `timeline`의 끝에서 두 번째가 호출한 시점이고, 마지막과 10초 넘게 벌어진다. 파밍을 끝까지 한 회차만 보려면 아래 조건으로 거른다(제한 시간 10초 전부터 부른 회차는 가려내지 못한다).
  `coalesce((timeline -> -1 ->> 'time')::float - (timeline -> -2 ->> 'time')::float, 0) <= 10`
- 클리어한 회차에 다시 로그인해 마왕전을 또 해도 처음의 결과를 남긴다.
- 일시 정지 화면에서 새로 시작하면 그때까지의 기록은 `play_run_archives`로 옮긴다. 컬럼은 `play_runs`와 같고, 옮긴 시각 `restarted_at`이 같은 행이 한 번에 옮긴 기록이다. 아래 SQL은 새로 시작하기 전의 기록을 세지 않는다.

## 3. 자주 볼 질문 (Supabase SQL Editor)

**첫 강화가 너무 늦지는 않은가?**　회차별 첫 구매 시간의 중앙값과 느린 10%의 경계

```sql
select run_count, count(*) as runs,
       percentile_cont(0.5) within group (order by (purchases -> 0 ->> 'time')::float) as median,
       percentile_cont(0.9) within group (order by (purchases -> 0 ->> 'time')::float) as slow_10
from play_runs
where recorded_from = 0 and jsonb_array_length(purchases) > 0
group by run_count
order by run_count;
```

**환생 후 성장이 빨라졌는가?**　지난 회차의 최고 수입(초당 골드)에 다시 도달한 시간

```sql
with sample as (
    select player_id, run_count, (s ->> 'time')::float as time, (s ->> 'earned_gold')::float as gold
    from play_runs, jsonb_array_elements(timeline) as s
    where recorded_from = 0
), income as (
    select player_id, run_count, time,
           (gold - lag(gold, 1, 0::float) over run) / nullif(time - lag(time, 1, 0::float) over run, 0) as gold_per_sec
    from sample
    window run as (partition by player_id, run_count order by time)
), best as (
    select player_id, run_count, max(gold_per_sec) as gold_per_sec from income group by player_id, run_count
), reached as (
    select income.player_id, income.run_count, min(income.time) as time
    from income join best on best.player_id = income.player_id and best.run_count = income.run_count - 1
    where income.gold_per_sec >= best.gold_per_sec
    group by income.player_id, income.run_count
)
select run_count, count(*) as runs, percentile_cont(0.5) within group (order by time) as median_time
from reached
group by run_count
order by run_count;
```

**어떤 강화를 언제 사는가?**

```sql
select type, stage, level, count(*) as bought, percentile_cont(0.5) within group (order by time) as median_time
from (
    select (enum_range(null::upgrade_type))[(p ->> 'type')::int + 1] as type,
           (p ->> 'stage')::int as stage, (p ->> 'level')::int as level, (p ->> 'time')::float as time
    from play_runs, jsonb_array_elements(purchases) as p
    where recorded_from = 0
) as purchase
group by type, stage, level
order by type, stage, level;
```

**마왕이 너무 세거나 약하지 않은가?**　`time_over`는 용사가 살아 있는데 시간이 다 된 횟수

```sql
select run_count, count(*) as runs,
       avg((result = 'GameClear')::int) as clear_rate,
       count(*) filter (where result = 'GameOver' and looty_health > 0) as time_over,
       avg(boss_time) as boss_time,
       avg(1 - boss_health / nullif(boss_max_health, 0)) as damage_ratio
from play_runs
where result <> 'Playing'
group by run_count
order by run_count;
```
