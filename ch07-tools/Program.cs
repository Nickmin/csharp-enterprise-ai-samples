using BookSamples;
using BookSamples.Ch07;

return await ExampleMenu.RunAsync(args, "7장 도구로 업무 기능 연결하기",
    new("7-1", "법인카드 규칙을 도구로 단 에이전트", Ex07_01.RunAsync),
    new("7-2", "지출 점검 결과를 양식으로 받기", Ex07_02.RunAsync),
    new("7-3", "호스트형 도구 쓰기(Foundry)", Ex07_03.RunAsync),
    new("7-4", "총괄 에이전트가 전문 에이전트를 부른다", Ex07_04.RunAsync));
