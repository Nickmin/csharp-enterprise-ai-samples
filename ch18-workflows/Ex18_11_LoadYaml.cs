// 예제 18-11 · YAML 파일로 워크플로 만들기
// 책: 18-06. 선언적 워크플로
// 금액을 두 번 물어 같으면 확인, 다르면 다시 묻는다
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Declarative;
using Microsoft.Agents.AI.Workflows.Declarative.Events;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch18;

internal static class Ex18_11
{
    public static async Task RunAsync()
    {
        var agentProvider = new NoAgentProvider();

        // 에이전트를 부르는 동작이 있다면 에이전트 공급자가 필요하다
        DeclarativeWorkflowOptions options = new(agentProvider);
        Workflow workflow = DeclarativeWorkflowBuilder.Build<string>("workflows/ConfirmAmount.yaml", options);

        Console.WriteLine("처음 입력한 금액: 1250000");
        await using StreamingRun run =
            await InProcessExecution.RunStreamingAsync(workflow, "1250000");

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case MessageActivityEvent activity:                       // SendActivity가 보낸 글
                    Console.WriteLine(activity.Message.Trim());
                    break;
                case RequestInfoEvent info when info.Request.TryGetDataAs<ExternalInputRequest>(out var question):
                    Console.Write($"{question.AgentResponse.Text.Trim()} > ");   // Question이 묻는 말
                    string reply = Console.ReadLine() ?? "";
                    await run.SendResponseAsync(info.Request.CreateResponse(
                        new ExternalInputResponse(new ChatMessage(ChatRole.User, reply))));
                    break;
                case WorkflowErrorEvent error:
                    Console.WriteLine($"[오류] {error.Exception}");
                    break;
            }
        }
    }

    // 이 YAML은 에이전트를 부르지 않으므로, 대화만 메모리에 담아 두는 최소한의 공급자로 충분하다
    sealed class NoAgentProvider : ResponseAgentProvider
    {
        readonly Dictionary<string, List<ChatMessage>> _conversations = [];

        public override Task<string> CreateConversationAsync(CancellationToken cancellationToken = default)
        {
            string id = Guid.NewGuid().ToString("N");
            _conversations[id] = [];
            return Task.FromResult(id);
        }

        public override Task<ChatMessage> CreateMessageAsync(string conversationId, ChatMessage conversationMessage,
            CancellationToken cancellationToken = default)
        {
            conversationMessage.MessageId ??= Guid.NewGuid().ToString("N");
            _conversations[conversationId].Add(conversationMessage);
            return Task.FromResult(conversationMessage);
        }

        public override Task<ChatMessage> GetMessageAsync(string conversationId, string messageId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_conversations[conversationId].Single(m => m.MessageId == messageId));

        public override async IAsyncEnumerable<ChatMessage> GetMessagesAsync(string conversationId, int? limit = null,
            string? after = null, string? before = null, bool newestFirst = false,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            IEnumerable<ChatMessage> messages = _conversations[conversationId];
            if (newestFirst) messages = messages.Reverse();
            foreach (ChatMessage m in messages.Take(limit ?? int.MaxValue)) yield return m;
        }

        public override IAsyncEnumerable<AgentResponseUpdate> InvokeAgentAsync(string agentId, string? agentVersion,
            string? conversationId, IEnumerable<ChatMessage>? messages, IDictionary<string, object?>? inputArguments,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("이 예제는 에이전트를 부르지 않습니다.");
    }
}
