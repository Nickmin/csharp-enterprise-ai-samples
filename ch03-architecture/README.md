# 3장. 기업 AI 아키텍처 설계

사내 AI와 외부 AI를 같은 방식으로 다루고, 무엇을 밖으로 내보낼지 서버에서 정합니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 3-1 | 03-01절 46쪽 | 층별로 정리한 설정 파일 뼈대 | [03-01-appsettings.json](files/03-01-appsettings.json) | 참고 파일 |
| 3-2 | 03-02절 50쪽 | 사내 AI와 외부 AI를 같은 방식으로 다루기 | [Ex03_02_HybridAgents.cs](Ex03_02_HybridAgents.cs) | Ollama, 외부 AI |
| 3-3 | 03-03절 53쪽 | 서버에서 강제하는 외부 전송 규칙 | [Ex03_03_OutboundPolicy.cs](Ex03_03_OutboundPolicy.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch03-architecture -- 3-3
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 예제 3-1의 외부 AI 주소와 모델은 비워 두었습니다. 키는 이 파일에도 적지 않습니다(예제 5-2).

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
