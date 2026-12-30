using BookSamples;
using BookSamples.Ch06;

return await ExampleMenu.RunAsync(args, "6장 채팅 클라이언트와 모델 공급자",
    new("6-1", "채팅 클라이언트를 직접 쓰기 vs 에이전트로 쓰기", Ex06_01.RunAsync),
    new("6-2", "세 곳에 붙는 법", Ex06_02.RunAsync),
    new("6-3", "Foundry 프로젝트의 모델로 에이전트 만들기", Ex06_03.RunAsync),
    new("6-4", "Ollama와 ONNX로 로컬 에이전트 만들기", Ex06_04.RunAsync),
    new("6-5", "평소에는 생각을 끄고, 필요한 질문만 깊이 생각하게 하기", Ex06_05.RunAsync));
