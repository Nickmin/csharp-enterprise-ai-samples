using BookSamples;
using BookSamples.Ch02;

return await ExampleMenu.RunAsync(args, "2장 Microsoft Agent Framework 한눈에 보기",
    new("2-1", "사내 Ollama 모델에 붙는 첫 에이전트", Ex02_01.RunAsync),
    new("2-2", "두 단계짜리 워크플로 맛보기", Ex02_02.RunAsync));
