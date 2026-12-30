# 25장. 평가와 품질 관리

질문 목록으로 답을 점검하고, 지어낸 숫자를 잡고, 고칠 때마다 다시 시험합니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 25-1 | 25-02절 338쪽 | 로컬 평가기로 질문 목록 점검하기 | [Ex25_01_LocalEval.cs](Ex25_01_LocalEval.cs) | Ollama |
| 25-2 | 25-02절 339쪽 | 실행 결과(예시) | [Ex25_01_LocalEval.cs](Ex25_01_LocalEval.cs) | 25-1의 실행 결과 |
| 25-3 | 25-02절 339쪽 | 지어낸 숫자 점검 — 답의 숫자는 모두 자료에 있어야 한다 | [Ex25_03_NumberCheck.cs](Ex25_03_NumberCheck.cs) | **없음** |
| 25-4 | 25-03절 341쪽 | 기대 출력과 함께 회귀 시험 돌리기 | [Ex25_04_Regression.cs](Ex25_04_Regression.cs) | Ollama |
| 25-5 | 25-04절 344쪽 | Foundry 평가기로 심사하기 | [Ex25_05_FoundryEval.cs](Ex25_05_FoundryEval.cs) | Microsoft Foundry |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch25-evaluation -- 25-3
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
