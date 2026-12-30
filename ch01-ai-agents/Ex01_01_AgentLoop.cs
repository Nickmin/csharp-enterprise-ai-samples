// 예제 1-1 · 에이전트 루프를 흉내 낸 개념 코드
// 책: 01-02. LLM에서 에이전트로
// 책과 다른 점: 책의 뼈대가 실제로 돌아가도록 가짜 모델(ScriptedLlm)과 도구를 붙였다. AI 서버는 필요 없다.
namespace BookSamples.Ch01;

internal static class Ex01_01
{
    public static async Task RunAsync()
    {
        string answer = await AskAsync(new ScriptedLlm(), new ToolBox(),
            instructions: "너는 재무 도우미야.",
            question: "법인카드를 밤 11시 30분에 썼어. 문제 있어?");
        Console.WriteLine($"최종 답: {answer}");
    }

    // ── 책의 코드 ──
    // 실제 MAF에서는 이 루프를 프레임워크가 대신 돌려 줍니다.
    static async Task<string> AskAsync(ScriptedLlm llm, ToolBox tools, string instructions, string question)
    {
        var messages = new List<Message> { System(instructions), User(question) };
        while (true)
        {
            var reply = await llm.ChatAsync(messages, tools);     // ① 생각한다
            if (reply.ToolCall is null)                           // 도구가 필요 없으면
                return reply.Text;                                //    최종 답을 돌려준다
            var result = await tools.InvokeAsync(reply.ToolCall); // ② 도구를 실행한다
            messages.Add(reply);                                  // ③ 요청과 결과를
            messages.Add(ToolResult(result));                     //    대화에 붙여 다시 생각
        }
    }

    // ── 루프를 돌려 보기 위한 최소한의 부품 ──
    sealed record ToolCall(string Name, string Argument);
    sealed record Message(string Role, string Text, ToolCall? ToolCall = null);

    static Message System(string text) => new("system", text);
    static Message User(string text) => new("user", text);
    static Message ToolResult(string text) => new("tool", text);

    sealed class ToolBox
    {
        public Task<string> InvokeAsync(ToolCall call)
        {
            Console.WriteLine($"도구 실행: {call.Name}({call.Argument})");
            return Task.FromResult(CardRules.IsLateNight(call.Argument) ? "심야 사용임" : "심야 사용 아님");
        }
    }

    // 진짜 모델 대신, 도구 결과가 없으면 도구를 요청하고 있으면 답을 쓰는 가짜 모델
    sealed class ScriptedLlm
    {
        public Task<Message> ChatAsync(List<Message> messages, ToolBox tools)
        {
            Message last = messages[^1];
            Console.WriteLine($"모델 호출: 메시지 {messages.Count}개");
            return Task.FromResult(last.Role == "tool"
                ? new Message("assistant", $"도구로 확인해 보니 '{last.Text}'입니다. 사유를 적어 승인을 받으세요.")
                : new Message("assistant", "", new ToolCall("IsLateNight", "23:30")));
        }
    }
}
