# 10장. 에이전트 세션과 대화 기록

대화를 이어 가고, 저장했다가 다시 열고, 길어지면 줄입니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 10-1 | 10-01절 136쪽 | 세션으로 대화 이어 가기, 저장했다가 다시 열기 | [Ex10_01_AgentSession.cs](Ex10_01_AgentSession.cs) | Ollama |
| 10-2 | 10-02절 140쪽 | 메모리 안 기록 + 최근 20개만 유지 | [Ex10_02_InMemoryHistory.cs](Ex10_02_InMemoryHistory.cs) | Ollama |
| 10-3 | 10-03절 141쪽 | SQL Server에 대화 기록 저장하기 | [SqlChatHistoryProvider.cs](SqlChatHistoryProvider.cs) | Ollama, SQL Server |
| 10-4 | 10-04절 145쪽 | 압축 파이프라인을 단 에이전트 | [Ex10_04_Compaction.cs](Ex10_04_Compaction.cs) | Ollama |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch10-sessions -- 10-1
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 예제 10-3은 먼저 `sql/10-03-create-agent-chat-message.sql`로 표를 만들고, 연결 문자열을 `AGENT_DB`에 넣은 뒤 실행합니다. 돌려 보는 코드는 `Ex10_03_SqlHistory.cs`입니다.
- 예제 10-1이 만드는 `session.json`에는 나눈 말이 그대로 들어 있습니다. 실행 폴더에만 생기고 저장소에는 올라가지 않습니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
