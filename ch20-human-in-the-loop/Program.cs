using BookSamples;
using BookSamples.Ch20;

// 20장 예제는 모두 AI 서버 없이 돌아간다
return await ExampleMenu.RunAsync(args, "20장 사람이 참여하는 장기 실행 워크플로",
    new("20-2", "요청을 받아 담당자에게 묻고 응답 돌려주기(20-1의 워크플로 사용)", Ex20_02.RunAsync),
    new("20-3", "파일에 검사점을 남기며 실행하기", Ex20_03.RunAsync),
    new("20-4", "저장 지점에서 이어 가기(20-3을 먼저 실행)", Ex20_04.RunAsync),
    new("20-5", "실행기 필드를 검사점에 담기", Ex20_05.RunAsync),
    new("20-6", "문서 변환을 하위 워크플로로 묶기", Ex20_06.RunAsync));
