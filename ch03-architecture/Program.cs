using BookSamples;
using BookSamples.Ch03;

return await ExampleMenu.RunAsync(args, "3장 기업 AI 아키텍처 설계",
    new("3-2", "사내 AI와 외부 AI를 같은 방식으로 다루기", Ex03_02.RunAsync),
    new("3-3", "서버에서 강제하는 외부 전송 규칙", Ex03_03.RunAsync));
