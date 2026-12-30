using BookSamples;
using BookSamples.Ch12;

return await ExampleMenu.RunAsync(args, "12장 미들웨어로 에이전트 제어하기",
    new("12-1", "미들웨어를 끼우는 두 자리(12-2의 세 미들웨어 사용)", Ex12_01.RunAsync),
    new("12-3", "금지된 SQL을 막고 루프를 멈추는 미들웨어", Ex12_03.RunAsync),
    new("12-4", "질문 하나에 시간 제한 두기", Ex12_04.RunAsync),
    new("12-5", "거부 답변을 잡아 다시 묻고, 안 되면 사실만 출력", Ex12_05.RunAsync),
    new("12-6", "상태 가방에 쓰고, 도구에서 읽기", Ex12_06.RunAsync),
    new("12-8", "모델에 넘기기 직전의 내용 엿보기(12-7의 PromptPeek 사용)", Ex12_08.RunAsync),
    new("12-10", "로그로 내용까지 남기기(개발·시험용)", Ex12_10.RunAsync));
