using BookSamples;
using BookSamples.Ch08;

return await ExampleMenu.RunAsync(args, "8장 MCP로 도구 확장하기",
    new("8-2", "파일 시스템 MCP 서버를 에이전트에 붙이기", Ex08_02.RunAsync),
    new("8-3", "호스트된 MCP 도구", Ex08_03.RunAsync),
    new("8-4", "보호된 MCP 서버에 연결하기", Ex08_04.RunAsync));
