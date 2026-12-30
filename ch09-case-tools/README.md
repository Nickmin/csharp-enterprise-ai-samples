# 9장. 사례로 보기 — 재무 AI와 에이전트·도구

5~8장에서 배운 것을 재무 AI에 어떻게 옮기는지 봅니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 9-1 | 129쪽 | 사내·외부·동시비교를 MAF로 옮긴다면 | [Ex09_01_AgentResolver.cs](Ex09_01_AgentResolver.cs) | Ollama(외부 AI는 없어도 됨) |
| 9-2 | 131쪽 | [DB 조회]를 켰을 때만 조회 도구를 주기 | [Ex09_02_ToolsPerRun.cs](Ex09_02_ToolsPerRun.cs) | Ollama(도구 호출을 지원하는 모델) |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch09-case-tools -- 9-2
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
