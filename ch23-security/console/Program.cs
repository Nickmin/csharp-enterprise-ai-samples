using BookSamples;
using BookSamples.Ch23;

return await ExampleMenu.RunAsync(args, "23장 보안과 권한",
    new("23-1", "승인을 받아야 실행되는 도구", Ex23_01.RunAsync),
    new("23-3", "도구 안에서 사용자 권한 확인하기", Ex23_03.RunAsync),
    new("23-4", "외부 AI 앞에 세운 전송 관문", Ex23_04.RunAsync),
    new("23-5", "채팅 클라이언트에 Purview 정책 검사 붙이기", Ex23_05.RunAsync));
