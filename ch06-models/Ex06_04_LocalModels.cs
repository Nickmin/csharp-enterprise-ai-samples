// 예제 6-4 · Ollama와 ONNX로 로컬 에이전트 만들기
// 책: 06-04. 로컬 모델 연결 — Ollama·ONNX
// 필요: ① Ollama  ② 내려받아 둔 ONNX 모델 폴더(ONNX_MODEL_PATH). 없으면 ①만 실행한다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.ML.OnnxRuntimeGenAI;
using OllamaSharp;

namespace BookSamples.Ch06;

internal static class Ex06_04
{
    public static async Task RunAsync()
    {
        // ① Ollama: 사내 AI 서버에 붙는다 (서버가 모델을 메모리에 올려 두고 있다)
        AIAgent serverAgent = new OllamaApiClient(
                new Uri(Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT")!),
                Environment.GetEnvironmentVariable("OLLAMA_MODEL")!)
            .AsAIAgent(instructions: "너는 재무 도우미야.", name: "InternalAI");
        Console.WriteLine(await serverAgent.RunAsync("지출결의가 뭐예요?"));

        // ② ONNX Runtime GenAI: 이 프로그램 안에서 모델 파일을 직접 실행한다
        if (SampleEnv.Get("ONNX_MODEL_PATH") is not string modelPath)
        {
            Console.WriteLine("ONNX_MODEL_PATH 값이 없어 ONNX 부분은 건너뜁니다.");
            return;
        }
        using OnnxRuntimeGenAIChatClient onnxClient = new(modelPath);
        AIAgent offlineAgent =
            onnxClient.AsAIAgent(instructions: "너는 재무 도우미야.", name: "OfflineAI");
        Console.WriteLine(await offlineAgent.RunAsync("지출결의가 뭐예요?"));
    }
}
