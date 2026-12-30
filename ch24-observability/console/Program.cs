using BookSamples;
using BookSamples.Ch24;

return await ExampleMenu.RunAsync(args, "24장 관찰 가능성",
    new("24-1", "에이전트와 채팅 클라이언트에 추적 붙이기", Ex24_01.RunAsync),
    new("24-4", "워크플로에 추적 붙이기", Ex24_04.RunAsync),
    new("24-5", "호출마다 토큰 사용량 남기기", Ex24_05.RunAsync),
    new("24-6", "캐시 토큰을 나눠 비용 계산하기", Ex24_06.RunAsync),
    new("24-7", "세션마다 경로를 기억하는 라우팅", Ex24_07.RunAsync));
