using BookSamples;
using BookSamples.Ch14;

return await ExampleMenu.RunAsync(args, "14장 RAG로 사내 지식 연결하기",
    new("14-1", "RAG의 뼈대 — 찾고, 붙이고, 묻는다", Ex14_01.RunAsync),
    new("14-2", "규정 검색을 붙인 에이전트", Ex14_02.RunAsync),
    new("14-3", "필요할 때 검색 + 출처 표시 규칙", Ex14_03.RunAsync),
    new("14-4", "영수증 사진에서 값 뽑기", Ex14_04.RunAsync));
