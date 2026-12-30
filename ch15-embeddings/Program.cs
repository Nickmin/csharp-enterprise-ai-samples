using BookSamples;
using BookSamples.Ch15;

return await ExampleMenu.RunAsync(args, "15장 임베딩과 벡터 저장소",
    new("15-1", "임베딩을 만들고 유사도 재 보기", Ex15_01.RunAsync),
    new("15-3", "규정 조각 저장하고 의미로 찾기", Ex15_03.RunAsync),
    new("15-4", "PDF에서 글자 뽑기", Ex15_04.RunAsync),
    new("15-5", "겹치게 자르기, 조항 단위로 자르기", Ex15_05.RunAsync),
    new("15-6", "두 검색 결과를 순위로 합치기 — RRF", Ex15_06.RunAsync));
