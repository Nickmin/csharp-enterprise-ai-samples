using BookSamples;
using BookSamples.Ch25;

return await ExampleMenu.RunAsync(args, "25장 평가와 품질 관리",
    new("25-1", "로컬 평가기로 질문 목록 점검하기", Ex25_01.RunAsync),
    new("25-3", "지어낸 숫자 점검 — 답의 숫자는 모두 자료에 있어야 한다", Ex25_03.RunAsync),
    new("25-4", "기대 출력과 함께 회귀 시험 돌리기", Ex25_04.RunAsync),
    new("25-5", "Foundry 평가기로 심사하기", Ex25_05.RunAsync));
