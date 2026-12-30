# 7장. 도구로 업무 기능 연결하기

업무 규칙을 함수 도구로 달고, 답을 정해 둔 양식으로 받고, 다른 에이전트를 도구처럼 부릅니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 7-1 | 07-01절 98쪽 | 법인카드 규칙을 도구로 단 에이전트 | [Ex07_01_FunctionTools.cs](Ex07_01_FunctionTools.cs) | Ollama(도구 호출을 지원하는 모델) |
| 7-2 | 07-02절 100쪽 | 지출 점검 결과를 양식으로 받기 | [Ex07_02_ExpenseCheck.cs](Ex07_02_ExpenseCheck.cs) | Ollama |
| 7-3 | 07-03절 103쪽 | 호스트형 도구 쓰기 (Foundry 프로젝트 기준) | [Ex07_03_HostedTools.cs](Ex07_03_HostedTools.cs) | Microsoft Foundry |
| 7-4 | 07-04절 106쪽 | 총괄 에이전트가 전문 에이전트를 부른다 | [Ex07_04_TeamAgents.cs](Ex07_04_TeamAgents.cs) | Ollama(도구 호출을 지원하는 모델) |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch07-tools -- 7-1
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
