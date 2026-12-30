// 예제 10-3 · SQL Server에 대화 기록 저장하기
// 책: 10-03. 대화 기록을 DB에 저장하기
// 먼저 sql/10-03-create-agent-chat-message.sql로 테이블을 만든다
using System.Text.Json;
using Dapper;
using Microsoft.Agents.AI;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch10;

public sealed class SqlChatHistoryProvider(string connectionString) : ChatHistoryProvider
{
    // 세션마다 DB 키를 하나씩 만들어 세션 상태에 보관한다
    private readonly ProviderSessionState<State> _state = new(
        _ => new State(Guid.NewGuid().ToString("N")), nameof(SqlChatHistoryProvider));

    protected override async ValueTask<IEnumerable<ChatMessage>> ProvideChatHistoryAsync(
        InvokingContext context, CancellationToken ct = default)
    {
        string key = _state.GetOrInitializeState(context.Session).SessionKey;
        await using var db = new SqlConnection(connectionString);
        var rows = await db.QueryAsync<string>(
            """
            SELECT TOP (20) Content FROM dbo.AgentChatMessage
            WHERE SessionKey = @key ORDER BY Seq DESC
            """, new { key });
        return rows.Reverse()
                   .Select(j => JsonSerializer.Deserialize<ChatMessage>(j)!)
                   .ToList();
    }

    protected override async ValueTask StoreChatHistoryAsync(
        InvokedContext context, CancellationToken ct = default)
    {
        string key = _state.GetOrInitializeState(context.Session).SessionKey;
        var all = context.RequestMessages.Concat(context.ResponseMessages ?? []);
        await using var db = new SqlConnection(connectionString);
        foreach (ChatMessage m in all)
            await db.ExecuteAsync(
                """
                INSERT dbo.AgentChatMessage (SessionKey, Role, Content, CreatedAt)
                VALUES (@key, @role, @json, SYSDATETIME())
                """, new { key, role = m.Role.Value, json = JsonSerializer.Serialize(m) });
    }

    public sealed record State(string SessionKey);
}
