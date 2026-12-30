# 11장. 컨텍스트 공급자와 메모리

질문마다 날짜·규정·지난 기억 같은 맥락을 알아서 붙여 주는 컨텍스트 공급자를 만듭니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 11-1 | 11-01절 150쪽 | 컨텍스트 공급자 여러 개 달기 | [Ex11_01_ContextProviders.cs](Ex11_01_ContextProviders.cs) | Ollama(대화 모델과 임베딩 모델) |
| 11-2 | 11-02절 151쪽 | 오늘 날짜와 회계연도를 알려 주는 공급자 | [Ex11_02_FiscalCalendarProvider.cs](Ex11_02_FiscalCalendarProvider.cs) | Ollama |
| 11-3 | 11-03절 154쪽 | 사용자별 장기 메모리 달기 | [Ex11_03_LongTermMemory.cs](Ex11_03_LongTermMemory.cs) | Ollama(대화 모델과 임베딩 모델) |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch11-context -- 11-2
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
