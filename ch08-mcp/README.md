# 8장. MCP로 도구 확장하기

MCP로 바깥 도구를 붙이고, 우리 규정 검색을 다른 프로그램도 쓰도록 MCP 서버로 엽니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 8-1 | 08-01절 110쪽 | MCP 서버가 알려 주는 도구 정의(예) | [08-01-tool-definition.json](files/08-01-tool-definition.json) | 참고 파일 |
| 8-2 | 08-02절 112쪽 | 파일 시스템 MCP 서버를 에이전트에 붙이기 | [Ex08_02_LocalMcp.cs](clients/Ex08_02_LocalMcp.cs) | Ollama(도구 호출을 지원하는 모델), Node.js |
| 8-3 | 08-03절 114쪽 | 호스트된 MCP 도구 | [Ex08_03_HostedMcp.cs](clients/Ex08_03_HostedMcp.cs) | Azure OpenAI, 공개 MCP 서버의 주소 |
| 8-4 | 08-04절 117쪽 | 보호된 MCP 서버에 연결하기 | [Ex08_04_SecureMcp.cs](clients/Ex08_04_SecureMcp.cs) | 키로 지키는 MCP 서버(8-7로 대신할 수 있음), 로그인으로 지키는 MCP 서버 |
| 8-5 | 08-05절 120쪽 | 재무 규정 에이전트를 MCP 서버로 공개 | [Program.cs](RegulationMcp/Program.cs) | Ollama. MCP를 쓰는 프로그램이 띄운다 |
| 8-6 | 08-05절 120쪽 | MCP 클라이언트 설정 예 | [08-06-mcp-client-config.json](files/08-06-mcp-client-config.json) | 참고 파일 |
| 8-7 | 08-06절 123쪽 | 규정 도구를 HTTP로 여는 MCP 서버 | [RegulationHub.cs](RegulationHub/RegulationHub.cs) | **없음** |
| 8-8 | 08-06절 124쪽 | 키를 확인해 이름과 역할 정하기 | [ApiKeyAuthHandler.cs](RegulationHub/ApiKeyAuthHandler.cs) | 8-7과 함께 실행 |
| 8-9 | 08-06절 125쪽 | 쓰는 곳마다 키와 역할을 따로 적기 | [appsettings.json](RegulationHub/appsettings.json) | 8-7이 읽는 설정 |
| 8-10 | 08-06절 125쪽 | 실행 결과 | [Ex08_10_ThreeVisitors.cs](RegulationHub/Ex08_10_ThreeVisitors.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch08-mcp/clients -- 8-2
dotnet run --project ch08-mcp/RegulationHub -- 8-10
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 프로젝트가 셋입니다. `clients`는 부르는 쪽, `RegulationMcp`는 내 PC 안에서 쓰는 서버(stdio), `RegulationHub`는 사내망에 여는 서버(HTTP)입니다.
- 예제 8-4의 ①은 우리 서버로 시험할 수 있습니다.
  1. `dotnet run --project ch08-mcp/RegulationHub -- 8-9`로 새 키와 지문을 만듭니다.
  2. `RegulationHub` 폴더에 `appsettings.Local.json`을 만들어 `appsettings.json`과 같은 모양으로 지문을 적습니다. 이 파일은 저장소에 올라가지 않습니다.
  3. `-- 8-7`로 서버를 띄웁니다.
  4. 다른 창에서 `INTERNAL_MCP_URL`에 `http://localhost:5081/mcp`, `MCP_API_KEY`에 1번에서 만든 키를 넣고 8-4를 실행합니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
