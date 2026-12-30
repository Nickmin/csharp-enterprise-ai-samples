# 19장. 에이전트와 워크플로 결합

여러 에이전트를 순서대로, 동시에, 서로 넘겨 가며 일하게 합니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 19-1 | 19-01절 248쪽 | 세 에이전트를 잇는 보고서 워크플로 | [Ex19_01_ReportChain.cs](Ex19_01_ReportChain.cs) | Ollama |
| 19-2 | 19-02절 250쪽 | 순차·동시 오케스트레이션 한 줄로 만들기 | [Ex19_02_Orchestrations.cs](Ex19_02_Orchestrations.cs) | Ollama |
| 19-3 | 19-02절 251쪽 | 동시 오케스트레이션 결과 받기 | [Ex19_03_ConcurrentResult.cs](Ex19_03_ConcurrentResult.cs) | Ollama |
| 19-4 | 19-02절 252쪽 | 실행 결과(예시 — 답변 내용은 모델에 따라 다릅니다) | [Ex19_03_ConcurrentResult.cs](Ex19_03_ConcurrentResult.cs) | 19-3의 실행 결과 |
| 19-5 | 19-03절 253쪽 | 접수 → 담당 상담 핸드오프 | [Ex19_05_HandoffDesk.cs](Ex19_05_HandoffDesk.cs) | Ollama(도구 호출을 지원하는 모델) |
| 19-6 | 19-03절 255쪽 | 작성자와 검토자의 그룹 채팅 | [Ex19_06_WriterReviewer.cs](Ex19_06_WriterReviewer.cs) | Ollama |
| 19-7 | 19-03절 255쪽 | Magentic 팀 구성 | [Ex19_07_MagenticTeam.cs](Ex19_07_MagenticTeam.cs) | Ollama(도구 호출을 지원하는 모델) |
| 19-8 | 19-04절 258쪽 | 워크플로를 에이전트처럼 쓰기 | [Ex19_08_WorkflowAsAgent.cs](Ex19_08_WorkflowAsAgent.cs) | Ollama |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch19-agent-workflows -- 19-1
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 19-5와 19-7은 모델이 도구를 정확히 불러야 해서, 작은 모델로는 끝까지 가지 못할 수 있습니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
