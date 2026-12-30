# 15장. 임베딩과 벡터 저장소

글을 숫자로 바꿔 뜻이 가까운 것을 찾고, 문서를 알맞게 잘라 넣습니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 15-1 | 15-01절 196쪽 | 임베딩을 만들고 유사도 재 보기 | [Ex15_01_EmbeddingDemo.cs](Ex15_01_EmbeddingDemo.cs) | Ollama의 임베딩 모델(`bge-m3`) |
| 15-2 | 15-01절 196쪽 | 실행 결과(예시 — 실제 값은 모델과 버전에 따라 다릅니다) | [Ex15_01_EmbeddingDemo.cs](Ex15_01_EmbeddingDemo.cs) | 15-1의 실행 결과 |
| 15-3 | 15-02절 198쪽 | 규정 조각 저장하고 의미로 찾기 | [Ex15_03_RegulationStore.cs](Ex15_03_RegulationStore.cs) | Ollama의 임베딩 모델(`bge-m3`) |
| 15-4 | 15-03절 200쪽 | PDF에서 글자 뽑기 | [Ex15_04_PdfText.cs](Ex15_04_PdfText.cs) | **없음** |
| 15-5 | 15-03절 201쪽 | 겹치게 자르기, 조항 단위로 자르기 | [Ex15_05_Chunker.cs](Ex15_05_Chunker.cs) | **없음** |
| 15-6 | 15-04절 204쪽 | 두 검색 결과를 순위로 합치기 — RRF | [Ex15_06_HybridRank.cs](Ex15_06_HybridRank.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch15-embeddings -- 15-5
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- `data/여비규정.pdf`는 예제용으로 만든 가상 규정입니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
