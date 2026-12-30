# 6장. 채팅 클라이언트와 모델 공급자

OpenAI·Azure OpenAI·Foundry·로컬 모델을 같은 모양으로 붙이고, 생각하는 모델을 다룹니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 6-1 | 06-01절 81쪽 | 채팅 클라이언트를 직접 쓰기 vs 에이전트로 쓰기 | [Ex06_01_ClientOrAgent.cs](Ex06_01_ClientOrAgent.cs) | Ollama |
| 6-2 | 06-02절 84쪽 | 세 곳에 붙는 법 | [Ex06_02_Providers.cs](Ex06_02_Providers.cs) | OpenAI, Azure OpenAI, OpenAI 호환 게이트웨이 가운데 하나 |
| 6-3 | 06-03절 87쪽 | Foundry 프로젝트의 모델로 에이전트 만들기 | [Ex06_03_Foundry.cs](Ex06_03_Foundry.cs) | Microsoft Foundry |
| 6-4 | 06-04절 90쪽 | Ollama와 ONNX로 로컬 에이전트 만들기 | [Ex06_04_LocalModels.cs](Ex06_04_LocalModels.cs) | Ollama, ONNX 모델(없으면 건너뜀) |
| 6-5 | 06-05절 93쪽 | 평소에는 생각을 끄고, 필요한 질문만 깊이 생각하게 하기 | [Ex06_05_ReasoningAgent.cs](Ex06_05_ReasoningAgent.cs) | Ollama의 생각하는 모델(`qwen3.5:9b`) |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch06-models -- 6-1
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
