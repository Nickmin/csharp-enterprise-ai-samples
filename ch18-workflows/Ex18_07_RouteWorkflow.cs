// 예제 18-7 · 질문 종류에 따라 길을 나누는 스위치
// 책: 18-04. 조건 분기와 병렬 처리
// AI 서버는 필요 없다
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

public enum QuestionKind { Rule, Data, Mixed, Chat }
public sealed record RoutedQuestion(string Text, QuestionKind Kind);

internal static class Ex18_07
{
    static Workflow BuildRoutes()
    {
        var classify = new ClassifyExecutor();   // 질문 → RoutedQuestion
        var ruleAnswer = new RuleAnswerExecutor();
        var dataAnswer = new DataAnswerExecutor();
        var mixedAnswer = new MixedAnswerExecutor();
        var chatAnswer = new ChatAnswerExecutor();

        Workflow workflow = new WorkflowBuilder(classify)
            .AddSwitch(classify, sw => sw
                .AddCase<RoutedQuestion>(q => q?.Kind == QuestionKind.Rule, ruleAnswer)
                .AddCase<RoutedQuestion>(q => q?.Kind == QuestionKind.Data, dataAnswer)
                .AddCase<RoutedQuestion>(q => q?.Kind == QuestionKind.Mixed, mixedAnswer)
                .WithDefault(chatAnswer))                         // 그 밖은 일반 대화
            .WithOutputFrom(ruleAnswer, dataAnswer, mixedAnswer, chatAnswer)
            .Build();
        return workflow;
    }

    public static async Task RunAsync()
    {
        foreach (string question in new[]
        {
            "법인카드 심야 사용이 규정에 어긋나나요?",
            "홍보부서가 지난달에 얼마를 썼나요?",
            "이번 집행 내역이 규정에 맞나요?",
            "안녕하세요",
        })
        {
            await using Run run = await InProcessExecution.RunAsync(BuildRoutes(), question);
            foreach (WorkflowEvent evt in run.NewEvents)
            {
                if (evt is WorkflowOutputEvent output) Console.WriteLine($"{question}\n  → {output.Data}");
                else if (evt is WorkflowErrorEvent error) Console.WriteLine($"[오류] {error.Exception}");
            }
        }
    }
}

// ── 책에는 이름만 나오는 실행기 ──

/// <summary>질문에 든 낱말로 종류를 가린다. 낱말로 가리기 어려우면 이 실행기 안에서만 모델을 부르면 된다.</summary>
internal sealed class ClassifyExecutor() : Executor<string, RoutedQuestion>("Classify")
{
    static readonly string[] RuleWords = ["규정", "지침"];
    static readonly string[] DataWords = ["얼마", "내역", "집행액"];

    public override ValueTask<RoutedQuestion> HandleAsync(
        string text, IWorkflowContext context, CancellationToken ct = default)
    {
        bool asksRule = RuleWords.Any(text.Contains), asksData = DataWords.Any(text.Contains);
        QuestionKind kind =
            asksRule && asksData ? QuestionKind.Mixed :
            asksRule ? QuestionKind.Rule :
            asksData ? QuestionKind.Data : QuestionKind.Chat;
        return ValueTask.FromResult(new RoutedQuestion(text, kind));
    }
}

/// <summary>실제로는 규정을 찾거나 DB를 조회할 자리. 여기서는 어느 길로 왔는지만 알려 준다.</summary>
internal abstract class AnswerExecutor(string id, string does) : Executor<RoutedQuestion, string>(id)
{
    public override ValueTask<string> HandleAsync(
        RoutedQuestion question, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult($"{Id} — {does}");
}

internal sealed class RuleAnswerExecutor() : AnswerExecutor("RuleAnswer", "규정을 찾아 답한다");
internal sealed class DataAnswerExecutor() : AnswerExecutor("DataAnswer", "DB를 조회해 답한다");
internal sealed class MixedAnswerExecutor() : AnswerExecutor("MixedAnswer", "규정과 DB를 함께 본다");
internal sealed class ChatAnswerExecutor() : AnswerExecutor("ChatAnswer", "일반 대화로 답한다");
