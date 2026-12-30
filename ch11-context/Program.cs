using BookSamples;
using BookSamples.Ch11;

return await ExampleMenu.RunAsync(args, "11장 컨텍스트 공급자와 메모리",
    new("11-1", "컨텍스트 공급자 여러 개 달기", Ex11_01.RunAsync),
    new("11-2", "오늘 날짜와 회계연도를 알려 주는 공급자", Ex11_02.RunAsync),
    new("11-3", "사용자별 장기 메모리 달기", Ex11_03.RunAsync));
