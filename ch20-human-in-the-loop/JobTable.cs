// 예제 20-3과 20-4의 부품 · 작업마다 마지막 저장 지점을 적어 두는 표(여기서는 JSON 파일)
// 책: 20-02. 검사점과 재개 — 책에는 이름(jobs)만 나온다
using System.Text.Json;

namespace BookSamples.Ch20;

internal sealed class JobTable
{
    sealed record Row(string SessionId, string CheckpointId);

    static string FileOf(string jobId) => Path.GetFullPath($"work/{jobId}.json");

    public Task SaveCheckpointAsync(string jobId, string sessionId, string checkpointId) =>
        File.WriteAllTextAsync(FileOf(jobId), JsonSerializer.Serialize(new Row(sessionId, checkpointId)));

    public async Task<(string SessionId, string CheckpointId)> GetCheckpointAsync(string jobId)
    {
        if (!File.Exists(FileOf(jobId)))
            throw new NotReadyException("저장 지점이 없습니다. 20-3을 먼저 실행하세요.");
        Row row = JsonSerializer.Deserialize<Row>(await File.ReadAllTextAsync(FileOf(jobId)))!;
        return (row.SessionId, row.CheckpointId);
    }
}
