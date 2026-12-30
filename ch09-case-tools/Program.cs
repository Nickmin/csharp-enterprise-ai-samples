using BookSamples;
using BookSamples.Ch09;

return await ExampleMenu.RunAsync(args, "9장 사례로 보기 — 재무 AI와 에이전트·도구",
    new("9-1", "사내·외부·동시비교를 MAF로 옮긴다면", Ex09_01.RunAsync),
    new("9-2", "[DB 조회]를 켰을 때만 조회 도구를 주기", Ex09_02.RunAsync));
