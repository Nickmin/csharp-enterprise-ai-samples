# 14장. RAG로 사내 지식 연결하기

규정을 찾아 붙여 답하게 하고, 영수증 사진에서 값을 읽습니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 14-1 | 14-01절 182쪽 | RAG의 뼈대 — 찾고, 붙이고, 묻는다 (개념 코드) | [Ex14_01_RagBasics.cs](Ex14_01_RagBasics.cs) | Ollama |
| 14-2 | 14-02절 185쪽 | 규정 검색을 붙인 에이전트 | [Ex14_02_RegulationAgent.cs](Ex14_02_RegulationAgent.cs) | Ollama |
| 14-3 | 14-03절 188쪽 | 필요할 때 검색 + 출처 표시 규칙 | [Ex14_03_SearchOnDemand.cs](Ex14_03_SearchOnDemand.cs) | Ollama(도구 호출을 지원하는 모델) |
| 14-4 | 14-04절 191쪽 | 영수증 사진에서 값 뽑기 | [Ex14_04_ReceiptReader.cs](Ex14_04_ReceiptReader.cs) | Ollama의 이미지 모델(`qwen2.5vl:7b`) |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch14-rag -- 14-2
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 검색 대상은 `common/SampleRegulations.cs`에 든 가상 규정입니다. `data/receipt.jpg`는 만들어 낸 가상 영수증입니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
