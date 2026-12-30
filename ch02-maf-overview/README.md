# 2장. Microsoft Agent Framework 한눈에 보기

Microsoft Agent Framework(MAF)로 에이전트 하나와 워크플로 하나를 가장 짧게 만들어 봅니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 2-1 | 02-01절 33쪽 | 사내 Ollama 모델에 붙는 첫 에이전트 | [Ex02_01_FirstAgent.cs](Ex02_01_FirstAgent.cs) | Ollama |
| 2-2 | 02-03절 38쪽 | 두 단계짜리 워크플로 맛보기 | [Ex02_02_FirstWorkflow.cs](Ex02_02_FirstWorkflow.cs) | **없음** |
| 2-3 | 02-03절 38쪽 | 실행 결과(예시) | [Ex02_02_FirstWorkflow.cs](Ex02_02_FirstWorkflow.cs) | 2-2의 실행 결과 |
| 2-4 | 02-04절 41쪽 | 패키지 설치 명령 | [02-04-install-packages.ps1](commands/02-04-install-packages.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 2-5 | 02-04절 42쪽 | 버전을 고정한 프로젝트 파일 | [02-05-FinAgent.csproj.xml](files/02-05-FinAgent.csproj.xml) | 참고 파일 |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch02-maf-overview -- 2-2
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
