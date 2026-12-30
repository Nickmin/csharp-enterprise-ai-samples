# 20장. 사람이 참여하는 장기 실행 워크플로

사람의 확인을 기다렸다가, 프로그램을 껐다 켜도 멈춘 곳에서 이어 갑니다. 모두 AI 서버 없이 돌아갑니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 20-1 | 20-01절 263쪽 | 담당자 확인 단계가 있는 워크플로 | [Ex20_01_ReviewWorkflow.cs](Ex20_01_ReviewWorkflow.cs) | 20-2와 함께 실행 |
| 20-2 | 20-01절 263쪽 | 요청을 받아 담당자에게 묻고 응답 돌려주기 | [Ex20_02_ReviewLoop.cs](Ex20_02_ReviewLoop.cs) | **없음** |
| 20-3 | 20-02절 266쪽 | 파일에 검사점을 남기며 실행하기 | [Ex20_03_CheckpointRun.cs](Ex20_03_CheckpointRun.cs) | **없음** |
| 20-4 | 20-02절 267쪽 | 저장 지점에서 이어 가기 | [Ex20_04_ResumeRun.cs](Ex20_04_ResumeRun.cs) | 20-3을 먼저 실행 |
| 20-5 | 20-02절 267쪽 | 실행기 필드를 검사점에 담기 | [Ex20_05_RetryCounter.cs](Ex20_05_RetryCounter.cs) | **없음** |
| 20-6 | 20-03절 270쪽 | 문서 변환을 하위 워크플로로 묶기 | [Ex20_06_SubWorkflow.cs](Ex20_06_SubWorkflow.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch20-human-in-the-loop -- 20-2
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.
