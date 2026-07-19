# Unity 규칙 기반 FSM & AI 타겟팅 시스템

## 프로젝트 개요

인터페이스 기반 설계를 통해 **상태(State), 상태 전이 규칙(Rule), 타겟 탐색(TargetFinder)** 세 영역을 서로 독립적으로 확장 가능하도록 설계한 AI 행동 제어 시스템입니다. 몬스터/유닛의 Idle → Move → Attack 흐름을 하드코딩된 분기문 없이, **선언적 규칙 조합**만으로 제어합니다.

---

## 1. 규칙 기반 상태 머신 (Rule-based FSM)

`StateMachineBase`는 상태 전이 실행(공통 로직)만 담당하고, `RuleBasedStateMachine`은 **"언제 전이할지"를 규칙(`TransitionRule`) 객체로 분리**했습니다.

```csharp
ruleBasedStateMachine.AddGlobalRule(typeof(MoveState), hasTarget.And(inAttackRange.Not()));
ruleBasedStateMachine.AddGlobalRule(typeof(AttackState), inAttackRange);
ruleBasedStateMachine.AddRules(typeof(MoveState), typeof(IdleState), agentReachedDestination.Or(hasTarget.Not()));
```

- **확장성**: 새로운 상태(예: `DeadState`, `StunState`)를 추가해도 기존 상태 클래스나 전이 로직을 수정할 필요 없이 `AddState` + `AddRules` 호출만 추가하면 됩니다.
- **낮은 결합도**: `IState`는 전이 조건을 알지 못합니다. 전이 판단은 전적으로 `TransitionRule`과 `ICondition`의 책임이므로, 상태(State)와 규칙(Rule)이 서로의 구현을 몰라도 동작합니다.
- **안전장치**: `AddRule`에서 `fromState == toState`인 자기 참조 규칙을 생성 시점에 예외로 차단해 잘못된 설정을 조기에 발견합니다.
- **재사용성**: `ManualStateMachine`으로 규칙 기반이 아닌 수동 전이 방식도 동일한 `StateMachineBase` 위에서 지원 — 상속 구조만으로 두 가지 운용 방식을 모두 커버합니다.

---

## 2. Composite 패턴 기반 조건 조합 시스템

전이 조건을 개별 `ICondition` 객체로 캡슐화하고, `And / Or / Not` 확장 메서드로 **런타임에 조건식을 조립**합니다.

```csharp
var hasTarget = new HasTargetCondition(targetProvider);
var inAttackRange = new TargetInAttackRangeCondition(targetProvider, attackInfoProvider);

hasTarget.And(inAttackRange.Not());  // "타겟은 있지만 사거리 밖" 조건을 코드 수정 없이 조합
```

- 새로운 조건이 필요하면 `ICondition` 하나만 구현하면 되고, 기존 조건과 자유롭게 And/Or/Not으로 결합 가능 — **조건의 개수가 늘어나도 기존 코드에 영향 없음(개방-폐쇄 원칙)**.
- 델리게이트 기반 `FuncCondition`을 통해 별도 클래스 없이도 임시/단순 조건을 즉시 만들 수 있어 유연성을 확보했습니다.

---

## 3. 전략 패턴 기반 타겟 탐색 (ITargetFinder)

타겟 탐색 알고리즘을 `TargetFinder`(MonoBehaviour, 어댑터 역할)에서 분리해 `ITargetFinder` 인터페이스로 추상화했습니다.

```csharp
public void ChangeTargetFinder(ITargetFinder targetFinder)
```

- 기본은 `NearestTargetFinder`(최단 거리)지만, 런타임에 `ChangeTargetFinder`로 우선순위 타겟팅, 최저 체력 타겟팅 등 다른 전략으로 즉시 교체 가능 — **새 탐색 알고리즘 추가 시 기존 코드를 건드리지 않음**.
- `TargetProvider`를 통해 "타겟 데이터"와 "타겟 탐색 로직"을 분리, 여러 시스템(State, TransitionRule, AttackStateController)이 탐색 알고리즘의 구현을 몰라도 동일한 `TargetProvider` 참조만으로 최신 타겟 정보를 공유합니다.

---

## 4. 성능 최적화

```csharp
private readonly Collider[] targets = new Collider[50];
Physics.OverlapSphereNonAlloc(TrOwner.position, 100.0f, targets, TargetMask);
```

- `OverlapSphereNonAlloc` + 고정 크기 버퍼 재사용으로 매 프레임 발생하는 **GC Allocation을 제거**해 다수의 AI 유닛이 동시에 동작할 때의 GC 스파이크를 방지했습니다.
- 상태 전이 판단은 `CurrentState.CanExit`가 `true`일 때만 규칙을 순회하도록 해 (예: 공격 애니메이션 중 다른 상태 전이 차단) 불필요한 조건 평가를 스킵합니다.

---

## 5. 낮은 결합도를 위한 인터페이스 설계

| 인터페이스 | 역할 분리 |
|---|---|
| `IMoveable` | 이동 로직(NavMeshAgent 등 구현체)과 State를 분리 — 이동 방식 교체 시 `MoveState` 수정 불필요 |
| `IState` / `IStateMachine` | 상태 객체와 상태 머신 구현체 간 의존성 제거 |
| `ITargetFinder` | 탐색 알고리즘 교체를 위한 전략 인터페이스 |
| `ICondition` | 전이 조건의 최소 단위 추상화, Composite 조합의 기반 |

애니메이션 이벤트(`AttackStateBehavior`)와 게임 로직(`AttackStateController`) 사이도 직접 참조 없이 컴포넌트 조회로 연결해, Animator 레이어와 FSM 레이어의 결합을 최소화했습니다.

---

## 한 줄 요약

**"상태 전이 규칙", "조건 조합", "타겟 탐색 전략"을 각각 독립된 축으로 분리**해, 신규 상태·조건·AI 행동 추가 시 기존 코드의 수정 없이 확장 가능한 구조를 설계했으며, NonAlloc API를 활용해 다수 유닛 환경에서의 GC 부하를 최소화했습니다.
