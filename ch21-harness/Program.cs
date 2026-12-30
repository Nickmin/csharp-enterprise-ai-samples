using BookSamples;
using BookSamples.Ch21;

return await ExampleMenu.RunAsync(args, "21장 하네스 에이전트",
    new("21-1", "사내 AI로 만든 하네스 에이전트", Ex21_01.RunAsync),
    new("21-2", "에이전트의 할 일 목록을 화면에 보여 주기", Ex21_02.RunAsync),
    new("21-4", "일을 맡을 에이전트를 붙인 주 에이전트", Ex21_04.RunAsync),
    new("21-5", "세 가지 평가기로 반복하기", Ex21_05.RunAsync),
    new("21-7", "스킬 폴더를 에이전트에 연결하기(21-6의 스킬 사용)", Ex21_07.RunAsync),
    new("21-8", "코드로 정의한 스킬", Ex21_08.RunAsync));
