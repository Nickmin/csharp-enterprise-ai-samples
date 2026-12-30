using BookSamples;
using BookSamples.Ch05;

return await ExampleMenu.RunAsync(args, "5장 개발 환경과 첫 번째 에이전트",
    new("5-3", "설정에서 값 읽기", Ex05_03.RunAsync),
    new("5-6", "첫 번째 에이전트", Ex05_06.RunAsync),
    new("5-8", "한 번에 받기와 흘려 받기", Ex05_08.RunAsync));
