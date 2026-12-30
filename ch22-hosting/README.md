# 22장. 호스팅과 배포

에이전트를 웹 API로 열고, 답을 흘려보내고, 다른 화면과 다른 부서의 에이전트에 잇습니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 22-1 | 22-02절 294쪽 | 에이전트를 등록하고 채팅 API 열기 | [Ex22_01_ChatApi.cs](web-api/Ex22_01_ChatApi.cs) | Ollama |
| 22-2 | 22-02절 295쪽 | 답변을 글자 조각으로 흘려보내기 | [Ex22_02_StreamEndpoint.cs](web-api/Ex22_02_StreamEndpoint.cs) | 22-1과 함께 실행 |
| 22-3 | 22-03절 297쪽 | Azure Functions에 지속성 에이전트 올리기 | [Program.cs](functions/Program.cs) | Ollama, Azure Functions 도구, 작업 스케줄러 |
| 22-4 | 22-03절 299쪽 | 오케스트레이션 안에서 에이전트 부르기 | [Orchestration.cs](functions/Orchestration.cs) | 22-3과 함께 실행 |
| 22-5 | 22-04절 301쪽 | AG-UI 엔드포인트 열기 | [Ex22_05_AguiServer.cs](web-api/Ex22_05_AguiServer.cs) | Ollama |
| 22-6 | 22-04절 302쪽 | AG-UI 서버를 에이전트처럼 부르기 | [Ex22_06_AguiClient.cs](clients/Ex22_06_AguiClient.cs) | 22-5를 먼저 실행 |
| 22-7 | 22-05절 303쪽 | 다른 부서의 A2A 에이전트 부르기 | [Ex22_07_A2AClient.cs](clients/Ex22_07_A2AClient.cs) | A2A로 공개된 에이전트 |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch22-hosting/web-api -- 22-1
dotnet run --project ch22-hosting/clients -- 22-6
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 프로젝트가 셋입니다. `web-api`는 웹 서버, `clients`는 부르는 쪽, `functions`는 Azure Functions 앱입니다.
- 함수 앱은 `functions` 폴더에서 `local.settings.sample.json`을 `local.settings.json`으로 복사해 값을 넣고 `func start`로 실행합니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
