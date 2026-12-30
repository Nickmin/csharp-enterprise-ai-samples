using BookSamples;
using BookSamples.Ch22;

return await ExampleMenu.RunAsync(args, "22장 호스팅과 배포 — 웹 서버(끝내려면 Ctrl+C)",
    new("22-1", "에이전트를 등록하고 채팅 API 열기(22-2의 흘려보내기 포함)", Ex22_01.RunAsync),
    new("22-5", "AG-UI 엔드포인트 열기", Ex22_05.RunAsync));
