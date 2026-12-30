using BookSamples;
using BookSamples.Ch01;

return await ExampleMenu.RunAsync(args, "1장 기업 AI와 AI 에이전트",
    new("1-1", "에이전트 루프를 흉내 낸 개념 코드", Ex01_01.RunAsync),
    new("1-2", "규칙은 함수로 — 심야 사용 판정", Ex01_02.RunAsync));
