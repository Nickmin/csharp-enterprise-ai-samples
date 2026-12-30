using BookSamples;
using BookSamples.Ch18;

// 18장 예제는 모두 AI 서버 없이 돌아간다
return await ExampleMenu.RunAsync(args, "18장 워크플로 기초",
    new("18-2", "워크플로 조립하고 한 번에 실행하기(18-1의 세 실행기 사용)", Ex18_02.RunAsync),
    new("18-4", "이벤트를 받아 진행 상황 보여 주기(18-5의 시간 이벤트 포함)", Ex18_04.RunAsync),
    new("18-7", "질문 종류에 따라 길을 나누는 스위치", Ex18_07.RunAsync),
    new("18-8", "여러 실행기에 나눠 주고 모두 끝나면 모으기", Ex18_08.RunAsync),
    new("18-9", "상태 창고에 넣고 꺼내기", Ex18_09.RunAsync),
    new("18-11", "YAML 파일로 워크플로 만들기(18-10의 YAML 사용)", Ex18_11.RunAsync));
