using BookSamples;
using BookSamples.Ch13;

return await ExampleMenu.RunAsync(args, "13장 사례로 보기 — 재무 AI와 대화·통제",
    new("13-1", "승인된 예시를 넣어 주는 컨텍스트 공급자", Ex13_01.RunAsync),
    new("13-2", "외부 AI에 넘길 이전 대화 고르기", Ex13_02.RunAsync));
