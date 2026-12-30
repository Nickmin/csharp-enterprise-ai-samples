# 24장. 관찰 가능성

에이전트가 무엇을 했는지 추적하고, 화면으로 시험하고, 비용을 셉니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 24-1 | 24-01절 321쪽 | 에이전트와 채팅 클라이언트에 추적 붙이기 | [Ex24_01_Telemetry.cs](console/Ex24_01_Telemetry.cs) | Ollama(도구 호출을 지원하는 모델) |
| 24-2 | 24-02절 323쪽 | Aspire 대시보드 띄우기 (개발 PC) | [24-02-aspire-dashboard.ps1](commands/24-02-aspire-dashboard.ps1) | Docker. 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 24-3 | 24-02절 325쪽 | DevUI로 에이전트 시험하기 | [Program.cs](AgentLab/Program.cs) | Ollama |
| 24-4 | 24-03절 327쪽 | 워크플로에 추적 붙이기 | [Ex24_04_WorkflowTelemetry.cs](console/Ex24_04_WorkflowTelemetry.cs) | **없음** |
| 24-5 | 24-04절 329쪽 | 호출마다 토큰 사용량 남기기 | [Ex24_05_UsageLog.cs](console/Ex24_05_UsageLog.cs) | Ollama |
| 24-6 | 24-04절 330쪽 | 캐시 토큰을 나눠 비용 계산하기 | [Ex24_06_TokenCost.cs](console/Ex24_06_TokenCost.cs) | **없음** |
| 24-7 | 24-04절 333쪽 | 세션마다 경로를 기억하는 라우팅 | [Ex24_07_ModelRouting.cs](console/Ex24_07_ModelRouting.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch24-observability/console -- 24-4
dotnet run --project ch24-observability/AgentLab
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다(`AgentLab`은 번호를 쓰지 않습니다).

## 알아 둘 점

- 예제 24-3(`AgentLab`)은 번호 없이 실행하고 브라우저에서 `http://localhost:5043/devui`를 엽니다. 질문과 답이 그대로 보이는 개발용 화면이라 개발 환경에서만 열립니다.
- 예제 24-1과 24-4는 대시보드가 없어도 구간 이름을 화면에 찍습니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
