# 21장. 하네스 에이전트

스스로 계획하고, 할 일을 적고, 일을 맡기고, 스킬을 꺼내 쓰는 하네스 에이전트를 만듭니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 21-1 | 21-01절 274쪽 | 사내 AI로 만든 하네스 에이전트 | [Ex21_01_FinanceHarness.cs](Ex21_01_FinanceHarness.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-2 | 21-02절 277쪽 | 에이전트의 할 일 목록을 화면에 보여 주기 | [Ex21_02_TodoView.cs](Ex21_02_TodoView.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-3 | 21-02절 277쪽 | 실행 결과(예시 — 내용은 모델에 따라 다릅니다) | [Ex21_02_TodoView.cs](Ex21_02_TodoView.cs) | 21-2의 실행 결과 |
| 21-4 | 21-03절 279쪽 | 일을 맡을 에이전트를 붙인 주 에이전트 | [Ex21_04_DelegatingLead.cs](Ex21_04_DelegatingLead.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-5 | 21-04절 281쪽 | 세 가지 평가기로 반복하기 | [Ex21_05_LoopPatterns.cs](Ex21_05_LoopPatterns.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-6 | 21-05절 283쪽 | 지출결의 점검 스킬 | [SKILL.md](skills/expense-check/SKILL.md) | 21-7이 읽는 스킬 |
| 21-7 | 21-05절 285쪽 | 스킬 폴더를 에이전트에 연결하기 | [Ex21_07_SkillsAgent.cs](Ex21_07_SkillsAgent.cs) | Ollama(도구 호출을 지원하는 모델), 파이썬 |
| 21-8 | 21-05절 285쪽 | 코드로 정의한 스킬 | [Ex21_08_InlineSkill.cs](Ex21_08_InlineSkill.cs) | Ollama(도구 호출을 지원하는 모델) |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch21-harness -- 21-1
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 부록의 예제 A-1(실험 경고 끄기)도 `Ex21_01_FinanceHarness.cs` 맨 위에 있습니다.
- 예제 21-7의 스크립트 실행기(`SubprocessScriptRunner`)는 실습용입니다. 파이썬 파일만 실행하고 10초가 지나면 멈춥니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
