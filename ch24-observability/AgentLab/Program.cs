// 예제 24-3 · DevUI로 에이전트 시험하기
// 책: 24-02. Aspire 대시보드와 DevUI로 살펴보기
// 필요: Ollama. 띄운 뒤 브라우저에서 http://localhost:5043/devui 를 연다
// 주의: 질문과 답이 그대로 보이는 개발용 화면이다. 개발 환경(Development)이 아니면 열리지 않는다
using BookSamples;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using OllamaSharp;

SampleEnv.Load();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddChatClient(new OllamaApiClient(
    new Uri(builder.Configuration["OLLAMA_ENDPOINT"]!), builder.Configuration["OLLAMA_MODEL"]!));

// 시험할 에이전트를 등록한다. 여럿이면 화면에서 골라 쓴다
builder.AddChatClientAgent("finance-helper",
    "너는 재무 도우미야. 근거가 없으면 없다고 답해.");

builder.Services.AddOpenAIResponses();        // 화면이 에이전트를 부르는 통로
builder.Services.AddOpenAIConversations();    // 화면이 대화를 이어 가는 통로
if (builder.Environment.IsDevelopment()) builder.AddDevUI();

var app = builder.Build();
app.MapOpenAIResponses();
app.MapOpenAIConversations();
if (app.Environment.IsDevelopment()) app.MapDevUI();   // 주소 끝에 /devui를 붙여 연다
app.Run();
