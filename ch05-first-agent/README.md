# 5장. 개발 환경과 첫 번째 에이전트

개발 PC를 준비하고, 비밀값을 소스 밖에 두고, 첫 번째 에이전트를 만듭니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 5-1 | 05-01절 68쪽 | 설치 확인과 실습용 모델 준비 | [05-01-check-environment.ps1](commands/05-01-check-environment.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 5-2 | 05-02절 71쪽 | user-secrets와 환경 변수에 키 넣기 | [05-02-set-secrets.ps1](commands/05-02-set-secrets.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 5-3 | 05-02절 71쪽 | 설정에서 값 읽기 | [Ex05_03_ReadSettings.cs](Ex05_03_ReadSettings.cs) | **없음** |
| 5-4 | 05-03절 74쪽 | 프로젝트 만들기와 패키지 추가 | [05-04-create-project.ps1](commands/05-04-create-project.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 5-5 | 05-03절 74쪽 | 지침 파일 | [finance-helper.md](Prompts/finance-helper.md) | 5-6이 읽는 지침 파일 |
| 5-6 | 05-03절 74쪽 | 첫 번째 에이전트 | [Ex05_06_HelloAgent.cs](Ex05_06_HelloAgent.cs) | Ollama |
| 5-7 | 05-03절 75쪽 | 실행 결과(예시) | [Ex05_06_HelloAgent.cs](Ex05_06_HelloAgent.cs) | 5-6의 실행 결과 |
| 5-8 | 05-04절 77쪽 | 한 번에 받기와 흘려 받기 | [Ex05_08_RunningAgents.cs](Ex05_08_RunningAgents.cs) | Ollama |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch05-first-agent -- 5-6
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
