using BookSamples;
using BookSamples.Ch22.Clients;

return await ExampleMenu.RunAsync(args, "22장 호스팅과 배포 — 부르는 쪽",
    new("22-6", "AG-UI 서버를 에이전트처럼 부르기", Ex22_06.RunAsync),
    new("22-7", "다른 부서의 A2A 에이전트 부르기", Ex22_07.RunAsync));
