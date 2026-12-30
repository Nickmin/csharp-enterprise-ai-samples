using BookSamples;
using BookSamples.Ch16;

return await ExampleMenu.RunAsync(args, "16장 업무 DB 조회 도구",
    new("16-1", "읽기 전용 조회 도구", Ex16_01.RunAsync),
    new("16-2", "실행 전에 SQL 검사하기", Ex16_02.RunAsync),
    new("16-3", "검증된 SQL 틀 하나 — 부서별 예산 대비 집행", Ex16_03.RunAsync),
    new("16-4", "AI가 채울 조회 신청서", Ex16_04.RunAsync),
    new("16-5", "조건을 확인하고 검증된 틀로 조회하기", Ex16_05.RunAsync));
