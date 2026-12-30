using BookSamples;
using BookSamples.Ch19;

return await ExampleMenu.RunAsync(args, "19장 에이전트와 워크플로 결합",
    new("19-1", "세 에이전트를 잇는 보고서 워크플로", Ex19_01.RunAsync),
    new("19-2", "순차 오케스트레이션 한 줄로 만들기", Ex19_02.RunAsync),
    new("19-3", "동시 오케스트레이션 결과 받기", Ex19_03.RunAsync),
    new("19-5", "접수 → 담당 상담 핸드오프", Ex19_05.RunAsync),
    new("19-6", "작성자와 검토자의 그룹 채팅", Ex19_06.RunAsync),
    new("19-7", "Magentic 팀 구성", Ex19_07.RunAsync),
    new("19-8", "워크플로를 에이전트처럼 쓰기", Ex19_08.RunAsync));
