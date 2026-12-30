using BookSamples;
using BookSamples.Ch10;

return await ExampleMenu.RunAsync(args, "10장 에이전트 세션과 대화 기록",
    new("10-1", "세션으로 대화 이어 가기, 저장했다가 다시 열기", Ex10_01.RunAsync),
    new("10-2", "메모리 안 기록 + 최근 20개만 유지", Ex10_02.RunAsync),
    new("10-3", "SQL Server에 대화 기록 저장하기", Ex10_03.RunAsync),
    new("10-4", "압축 파이프라인을 단 에이전트", Ex10_04.RunAsync));
