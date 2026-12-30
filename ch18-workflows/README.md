# 18장. 워크플로 기초

정해진 순서로 일하는 워크플로를 만들고, 갈라지고, 모으고, 진행 상황을 보여 줍니다. 모두 AI 서버 없이 돌아갑니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 18-1 | 18-01절 228쪽 | 세 실행기 — 읽기, 추출, 점검 | [Ex18_01_NoticeExecutors.cs](Ex18_01_NoticeExecutors.cs) | 18-2와 함께 실행 |
| 18-2 | 18-02절 231쪽 | 워크플로 조립하고 한 번에 실행하기 | [Ex18_02_BuildAndRun.cs](Ex18_02_BuildAndRun.cs) | **없음** |
| 18-3 | 18-02절 232쪽 | 실행 결과(예시) | [Ex18_02_BuildAndRun.cs](Ex18_02_BuildAndRun.cs) | 18-2의 실행 결과 |
| 18-4 | 18-03절 235쪽 | 이벤트를 받아 진행 상황 보여 주기 | [Ex18_04_WatchProgress.cs](Ex18_04_WatchProgress.cs) | **없음** |
| 18-5 | 18-03절 235쪽 | 단계별 소요 시간을 알리는 이벤트 | [Ex18_05_StepTimeEvent.cs](Ex18_05_StepTimeEvent.cs) | 18-4와 함께 실행 |
| 18-6 | 18-03절 236쪽 | 실행 결과(예시) | [Ex18_04_WatchProgress.cs](Ex18_04_WatchProgress.cs) | 18-4의 실행 결과 |
| 18-7 | 18-04절 237쪽 | 질문 종류에 따라 길을 나누는 스위치 | [Ex18_07_RouteWorkflow.cs](Ex18_07_RouteWorkflow.cs) | **없음** |
| 18-8 | 18-04절 239쪽 | 여러 실행기에 나눠 주고 모두 끝나면 모으기 | [Ex18_08_FanOutIn.cs](Ex18_08_FanOutIn.cs) | **없음** |
| 18-9 | 18-05절 241쪽 | 상태 창고에 넣고 꺼내기 | [Ex18_09_StateDemo.cs](Ex18_09_StateDemo.cs) | **없음** |
| 18-10 | 18-06절 244쪽 | 입력을 확인받는 선언적 워크플로 | [ConfirmAmount.yaml](workflows/ConfirmAmount.yaml) | 18-11이 읽는 워크플로 |
| 18-11 | 18-06절 245쪽 | YAML 파일로 워크플로 만들기 | [Ex18_11_LoadYaml.cs](Ex18_11_LoadYaml.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch18-workflows -- 18-2
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.
