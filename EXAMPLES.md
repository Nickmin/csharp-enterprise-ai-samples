# 예제 찾아보기

책의 예제 번호나 쪽수로 파일을 찾는 표입니다. 책 379쪽 ‘이 책의 예제 목록’과 번호, 쪽수가 같습니다.

- 파일 이름에는 책의 예제 제목 옆에 적힌 이름이 들어 있습니다. 책의 `HybridAgents.cs`는 `Ex03_02_HybridAgents.cs`입니다. 책에 `Program.cs`라고 적힌 예제에는 하는 일을 이름으로 붙였습니다.
- `준비할 것`이 **없음**이면 AI 서버 없이 바로 실행할 수 있습니다.
- 실행하는 법과 알아 둘 점은 장마다 있는 README에 있습니다.

## 1장. 기업 AI와 AI 에이전트

폴더: [ch01-ai-agents](ch01-ai-agents/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 1-1 | 24 | 에이전트 루프를 흉내 낸 개념 코드 | [Ex01_01_AgentLoop.cs](ch01-ai-agents/Ex01_01_AgentLoop.cs) | **없음** |
| 1-2 | 27 | 규칙은 함수로 — 심야 사용 판정 | [Ex01_02_CardRules.cs](ch01-ai-agents/Ex01_02_CardRules.cs) | **없음** |

## 2장. Microsoft Agent Framework 한눈에 보기

폴더: [ch02-maf-overview](ch02-maf-overview/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 2-1 | 33 | 사내 Ollama 모델에 붙는 첫 에이전트 | [Ex02_01_FirstAgent.cs](ch02-maf-overview/Ex02_01_FirstAgent.cs) | Ollama |
| 2-2 | 38 | 두 단계짜리 워크플로 맛보기 | [Ex02_02_FirstWorkflow.cs](ch02-maf-overview/Ex02_02_FirstWorkflow.cs) | **없음** |
| 2-3 | 38 | 실행 결과(예시) | [Ex02_02_FirstWorkflow.cs](ch02-maf-overview/Ex02_02_FirstWorkflow.cs) | 2-2의 실행 결과 |
| 2-4 | 41 | 패키지 설치 명령 | [02-04-install-packages.ps1](ch02-maf-overview/commands/02-04-install-packages.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 2-5 | 42 | 버전을 고정한 프로젝트 파일 | [02-05-FinAgent.csproj.xml](ch02-maf-overview/files/02-05-FinAgent.csproj.xml) | 참고 파일 |

## 3장. 기업 AI 아키텍처 설계

폴더: [ch03-architecture](ch03-architecture/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 3-1 | 46 | 층별로 정리한 설정 파일 뼈대 | [03-01-appsettings.json](ch03-architecture/files/03-01-appsettings.json) | 참고 파일 |
| 3-2 | 50 | 사내 AI와 외부 AI를 같은 방식으로 다루기 | [Ex03_02_HybridAgents.cs](ch03-architecture/Ex03_02_HybridAgents.cs) | Ollama, 외부 AI |
| 3-3 | 53 | 서버에서 강제하는 외부 전송 규칙 | [Ex03_03_OutboundPolicy.cs](ch03-architecture/Ex03_03_OutboundPolicy.cs) | **없음** |

## 5장. 개발 환경과 첫 번째 에이전트

폴더: [ch05-first-agent](ch05-first-agent/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 5-1 | 68 | 설치 확인과 실습용 모델 준비 | [05-01-check-environment.ps1](ch05-first-agent/commands/05-01-check-environment.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 5-2 | 71 | user-secrets와 환경 변수에 키 넣기 | [05-02-set-secrets.ps1](ch05-first-agent/commands/05-02-set-secrets.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 5-3 | 71 | 설정에서 값 읽기 | [Ex05_03_ReadSettings.cs](ch05-first-agent/Ex05_03_ReadSettings.cs) | **없음** |
| 5-4 | 74 | 프로젝트 만들기와 패키지 추가 | [05-04-create-project.ps1](ch05-first-agent/commands/05-04-create-project.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 5-5 | 74 | 지침 파일 | [finance-helper.md](ch05-first-agent/Prompts/finance-helper.md) | 5-6이 읽는 지침 파일 |
| 5-6 | 74 | 첫 번째 에이전트 | [Ex05_06_HelloAgent.cs](ch05-first-agent/Ex05_06_HelloAgent.cs) | Ollama |
| 5-7 | 75 | 실행 결과(예시) | [Ex05_06_HelloAgent.cs](ch05-first-agent/Ex05_06_HelloAgent.cs) | 5-6의 실행 결과 |
| 5-8 | 77 | 한 번에 받기와 흘려 받기 | [Ex05_08_RunningAgents.cs](ch05-first-agent/Ex05_08_RunningAgents.cs) | Ollama |

## 6장. 채팅 클라이언트와 모델 공급자

폴더: [ch06-models](ch06-models/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 6-1 | 81 | 채팅 클라이언트를 직접 쓰기 vs 에이전트로 쓰기 | [Ex06_01_ClientOrAgent.cs](ch06-models/Ex06_01_ClientOrAgent.cs) | Ollama |
| 6-2 | 84 | 세 곳에 붙는 법 | [Ex06_02_Providers.cs](ch06-models/Ex06_02_Providers.cs) | OpenAI, Azure OpenAI, OpenAI 호환 게이트웨이 가운데 하나 |
| 6-3 | 87 | Foundry 프로젝트의 모델로 에이전트 만들기 | [Ex06_03_Foundry.cs](ch06-models/Ex06_03_Foundry.cs) | Microsoft Foundry |
| 6-4 | 90 | Ollama와 ONNX로 로컬 에이전트 만들기 | [Ex06_04_LocalModels.cs](ch06-models/Ex06_04_LocalModels.cs) | Ollama, ONNX 모델(없으면 건너뜀) |
| 6-5 | 93 | 평소에는 생각을 끄고, 필요한 질문만 깊이 생각하게 하기 | [Ex06_05_ReasoningAgent.cs](ch06-models/Ex06_05_ReasoningAgent.cs) | Ollama의 생각하는 모델(`qwen3.5:9b`) |

## 7장. 도구로 업무 기능 연결하기

폴더: [ch07-tools](ch07-tools/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 7-1 | 98 | 법인카드 규칙을 도구로 단 에이전트 | [Ex07_01_FunctionTools.cs](ch07-tools/Ex07_01_FunctionTools.cs) | Ollama(도구 호출을 지원하는 모델) |
| 7-2 | 100 | 지출 점검 결과를 양식으로 받기 | [Ex07_02_ExpenseCheck.cs](ch07-tools/Ex07_02_ExpenseCheck.cs) | Ollama |
| 7-3 | 103 | 호스트형 도구 쓰기 (Foundry 프로젝트 기준) | [Ex07_03_HostedTools.cs](ch07-tools/Ex07_03_HostedTools.cs) | Microsoft Foundry |
| 7-4 | 106 | 총괄 에이전트가 전문 에이전트를 부른다 | [Ex07_04_TeamAgents.cs](ch07-tools/Ex07_04_TeamAgents.cs) | Ollama(도구 호출을 지원하는 모델) |

## 8장. MCP로 도구 확장하기

폴더: [ch08-mcp](ch08-mcp/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 8-1 | 110 | MCP 서버가 알려 주는 도구 정의(예) | [08-01-tool-definition.json](ch08-mcp/files/08-01-tool-definition.json) | 참고 파일 |
| 8-2 | 112 | 파일 시스템 MCP 서버를 에이전트에 붙이기 | [Ex08_02_LocalMcp.cs](ch08-mcp/clients/Ex08_02_LocalMcp.cs) | Ollama(도구 호출을 지원하는 모델), Node.js |
| 8-3 | 114 | 호스트된 MCP 도구 | [Ex08_03_HostedMcp.cs](ch08-mcp/clients/Ex08_03_HostedMcp.cs) | Azure OpenAI, 공개 MCP 서버의 주소 |
| 8-4 | 117 | 보호된 MCP 서버에 연결하기 | [Ex08_04_SecureMcp.cs](ch08-mcp/clients/Ex08_04_SecureMcp.cs) | 키로 지키는 MCP 서버(8-7로 대신할 수 있음), 로그인으로 지키는 MCP 서버 |
| 8-5 | 120 | 재무 규정 에이전트를 MCP 서버로 공개 | [Program.cs](ch08-mcp/RegulationMcp/Program.cs) | Ollama. MCP를 쓰는 프로그램이 띄운다 |
| 8-6 | 120 | MCP 클라이언트 설정 예 | [08-06-mcp-client-config.json](ch08-mcp/files/08-06-mcp-client-config.json) | 참고 파일 |
| 8-7 | 123 | 규정 도구를 HTTP로 여는 MCP 서버 | [RegulationHub.cs](ch08-mcp/RegulationHub/RegulationHub.cs) | **없음** |
| 8-8 | 124 | 키를 확인해 이름과 역할 정하기 | [ApiKeyAuthHandler.cs](ch08-mcp/RegulationHub/ApiKeyAuthHandler.cs) | 8-7과 함께 실행 |
| 8-9 | 125 | 쓰는 곳마다 키와 역할을 따로 적기 | [appsettings.json](ch08-mcp/RegulationHub/appsettings.json) | 8-7이 읽는 설정 |
| 8-10 | 125 | 실행 결과 | [Ex08_10_ThreeVisitors.cs](ch08-mcp/RegulationHub/Ex08_10_ThreeVisitors.cs) | **없음** |

## 9장. 사례로 보기 — 재무 AI와 에이전트·도구

폴더: [ch09-case-tools](ch09-case-tools/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 9-1 | 129 | 사내·외부·동시비교를 MAF로 옮긴다면 | [Ex09_01_AgentResolver.cs](ch09-case-tools/Ex09_01_AgentResolver.cs) | Ollama(외부 AI는 없어도 됨) |
| 9-2 | 131 | [DB 조회]를 켰을 때만 조회 도구를 주기 | [Ex09_02_ToolsPerRun.cs](ch09-case-tools/Ex09_02_ToolsPerRun.cs) | Ollama(도구 호출을 지원하는 모델) |

## 10장. 에이전트 세션과 대화 기록

폴더: [ch10-sessions](ch10-sessions/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 10-1 | 136 | 세션으로 대화 이어 가기, 저장했다가 다시 열기 | [Ex10_01_AgentSession.cs](ch10-sessions/Ex10_01_AgentSession.cs) | Ollama |
| 10-2 | 140 | 메모리 안 기록 + 최근 20개만 유지 | [Ex10_02_InMemoryHistory.cs](ch10-sessions/Ex10_02_InMemoryHistory.cs) | Ollama |
| 10-3 | 141 | SQL Server에 대화 기록 저장하기 | [SqlChatHistoryProvider.cs](ch10-sessions/SqlChatHistoryProvider.cs) | Ollama, SQL Server |
| 10-4 | 145 | 압축 파이프라인을 단 에이전트 | [Ex10_04_Compaction.cs](ch10-sessions/Ex10_04_Compaction.cs) | Ollama |

## 11장. 컨텍스트 공급자와 메모리

폴더: [ch11-context](ch11-context/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 11-1 | 150 | 컨텍스트 공급자 여러 개 달기 | [Ex11_01_ContextProviders.cs](ch11-context/Ex11_01_ContextProviders.cs) | Ollama(대화 모델과 임베딩 모델) |
| 11-2 | 151 | 오늘 날짜와 회계연도를 알려 주는 공급자 | [Ex11_02_FiscalCalendarProvider.cs](ch11-context/Ex11_02_FiscalCalendarProvider.cs) | Ollama |
| 11-3 | 154 | 사용자별 장기 메모리 달기 | [Ex11_03_LongTermMemory.cs](ch11-context/Ex11_03_LongTermMemory.cs) | Ollama(대화 모델과 임베딩 모델) |

## 12장. 미들웨어로 에이전트 제어하기

폴더: [ch12-middleware](ch12-middleware/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 12-1 | 158 | 미들웨어를 끼우는 두 자리 | [Ex12_01_Pipeline.cs](ch12-middleware/Ex12_01_Pipeline.cs) | Ollama(도구 호출을 지원하는 모델) |
| 12-2 | 160 | 세 가지 미들웨어의 생김새 | [Ex12_02_Middlewares.cs](ch12-middleware/Ex12_02_Middlewares.cs) | 12-1과 함께 실행 |
| 12-3 | 162 | 금지된 SQL을 막고 루프를 멈추는 미들웨어 | [Ex12_03_SqlGuard.cs](ch12-middleware/Ex12_03_SqlGuard.cs) | Ollama(도구 호출을 지원하는 모델) |
| 12-4 | 163 | 질문 하나에 180초 제한 두기 | [Ex12_04_TimeBudget.cs](ch12-middleware/Ex12_04_TimeBudget.cs) | **없음** |
| 12-5 | 166 | 거부 답변을 잡아 다시 묻고, 안 되면 사실만 출력 | [Ex12_05_RefusalGuard.cs](ch12-middleware/Ex12_05_RefusalGuard.cs) | **없음** |
| 12-6 | 168 | 상태 가방에 쓰고, 도구에서 읽기 | [Ex12_06_StateBag.cs](ch12-middleware/Ex12_06_StateBag.cs) | Ollama(도구 호출을 지원하는 모델) |
| 12-7 | 170 | 모델에 넘기기 직전의 내용을 펼쳐 보기 | [Ex12_07_PromptPeek.cs](ch12-middleware/Ex12_07_PromptPeek.cs) | 12-8과 함께 실행 |
| 12-8 | 171 | 엿보기를 끼우고 질문하기 | [Ex12_08_UsePeek.cs](ch12-middleware/Ex12_08_UsePeek.cs) | Ollama(도구 호출을 지원하는 모델) |
| 12-9 | 171 | 실행 결과(마지막 줄의 답은 모델에 따라 다릅니다) | [Ex12_08_UsePeek.cs](ch12-middleware/Ex12_08_UsePeek.cs) | 12-8의 실행 결과 |
| 12-10 | 172 | 로그로 내용까지 남기기(개발·시험용) | [Ex12_10_LogEverything.cs](ch12-middleware/Ex12_10_LogEverything.cs) | Ollama |

## 13장. 사례로 보기 — 재무 AI와 대화·통제

폴더: [ch13-case-conversation](ch13-case-conversation/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 13-1 | 176 | 승인된 예시를 넣어 주는 컨텍스트 공급자 | [Ex13_01_ApprovedExamplesProvider.cs](ch13-case-conversation/Ex13_01_ApprovedExamplesProvider.cs) | **없음** |
| 13-2 | 177 | 외부 AI에 넘길 이전 대화 고르기 | [Ex13_02_HistoryForExternal.cs](ch13-case-conversation/Ex13_02_HistoryForExternal.cs) | **없음** |

## 14장. RAG로 사내 지식 연결하기

폴더: [ch14-rag](ch14-rag/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 14-1 | 182 | RAG의 뼈대 — 찾고, 붙이고, 묻는다 (개념 코드) | [Ex14_01_RagBasics.cs](ch14-rag/Ex14_01_RagBasics.cs) | Ollama |
| 14-2 | 185 | 규정 검색을 붙인 에이전트 | [Ex14_02_RegulationAgent.cs](ch14-rag/Ex14_02_RegulationAgent.cs) | Ollama |
| 14-3 | 188 | 필요할 때 검색 + 출처 표시 규칙 | [Ex14_03_SearchOnDemand.cs](ch14-rag/Ex14_03_SearchOnDemand.cs) | Ollama(도구 호출을 지원하는 모델) |
| 14-4 | 191 | 영수증 사진에서 값 뽑기 | [Ex14_04_ReceiptReader.cs](ch14-rag/Ex14_04_ReceiptReader.cs) | Ollama의 이미지 모델(`qwen2.5vl:7b`) |

## 15장. 임베딩과 벡터 저장소

폴더: [ch15-embeddings](ch15-embeddings/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 15-1 | 196 | 임베딩을 만들고 유사도 재 보기 | [Ex15_01_EmbeddingDemo.cs](ch15-embeddings/Ex15_01_EmbeddingDemo.cs) | Ollama의 임베딩 모델(`bge-m3`) |
| 15-2 | 196 | 실행 결과(예시 — 실제 값은 모델과 버전에 따라 다릅니다) | [Ex15_01_EmbeddingDemo.cs](ch15-embeddings/Ex15_01_EmbeddingDemo.cs) | 15-1의 실행 결과 |
| 15-3 | 198 | 규정 조각 저장하고 의미로 찾기 | [Ex15_03_RegulationStore.cs](ch15-embeddings/Ex15_03_RegulationStore.cs) | Ollama의 임베딩 모델(`bge-m3`) |
| 15-4 | 200 | PDF에서 글자 뽑기 | [Ex15_04_PdfText.cs](ch15-embeddings/Ex15_04_PdfText.cs) | **없음** |
| 15-5 | 201 | 겹치게 자르기, 조항 단위로 자르기 | [Ex15_05_Chunker.cs](ch15-embeddings/Ex15_05_Chunker.cs) | **없음** |
| 15-6 | 204 | 두 검색 결과를 순위로 합치기 — RRF | [Ex15_06_HybridRank.cs](ch15-embeddings/Ex15_06_HybridRank.cs) | **없음** |

## 16장. 업무 DB 조회 도구

폴더: [ch16-db-tools](ch16-db-tools/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 16-1 | 207 | 읽기 전용 조회 도구 | [BizQueryTool.cs](ch16-db-tools/BizQueryTool.cs) | **없음** |
| 16-2 | 210 | 실행 전에 SQL 검사하기 | [SqlRules.cs](ch16-db-tools/SqlRules.cs) | **없음** |
| 16-3 | 214 | 검증된 SQL 틀 하나 — 부서별 예산 대비 집행 | [QueryTemplates.cs](ch16-db-tools/QueryTemplates.cs) | **없음** |
| 16-4 | 217 | AI가 채울 조회 신청서 | [BudgetFilter.cs](ch16-db-tools/BudgetFilter.cs) | Ollama |
| 16-5 | 218 | 조건을 확인하고 검증된 틀로 조회하기 | [BudgetQuery.cs](ch16-db-tools/BudgetQuery.cs) | **없음** |

## 18장. 워크플로 기초

폴더: [ch18-workflows](ch18-workflows/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 18-1 | 228 | 세 실행기 — 읽기, 추출, 점검 | [Ex18_01_NoticeExecutors.cs](ch18-workflows/Ex18_01_NoticeExecutors.cs) | 18-2와 함께 실행 |
| 18-2 | 231 | 워크플로 조립하고 한 번에 실행하기 | [Ex18_02_BuildAndRun.cs](ch18-workflows/Ex18_02_BuildAndRun.cs) | **없음** |
| 18-3 | 232 | 실행 결과(예시) | [Ex18_02_BuildAndRun.cs](ch18-workflows/Ex18_02_BuildAndRun.cs) | 18-2의 실행 결과 |
| 18-4 | 235 | 이벤트를 받아 진행 상황 보여 주기 | [Ex18_04_WatchProgress.cs](ch18-workflows/Ex18_04_WatchProgress.cs) | **없음** |
| 18-5 | 235 | 단계별 소요 시간을 알리는 이벤트 | [Ex18_05_StepTimeEvent.cs](ch18-workflows/Ex18_05_StepTimeEvent.cs) | 18-4와 함께 실행 |
| 18-6 | 236 | 실행 결과(예시) | [Ex18_04_WatchProgress.cs](ch18-workflows/Ex18_04_WatchProgress.cs) | 18-4의 실행 결과 |
| 18-7 | 237 | 질문 종류에 따라 길을 나누는 스위치 | [Ex18_07_RouteWorkflow.cs](ch18-workflows/Ex18_07_RouteWorkflow.cs) | **없음** |
| 18-8 | 239 | 여러 실행기에 나눠 주고 모두 끝나면 모으기 | [Ex18_08_FanOutIn.cs](ch18-workflows/Ex18_08_FanOutIn.cs) | **없음** |
| 18-9 | 241 | 상태 창고에 넣고 꺼내기 | [Ex18_09_StateDemo.cs](ch18-workflows/Ex18_09_StateDemo.cs) | **없음** |
| 18-10 | 244 | 입력을 확인받는 선언적 워크플로 | [ConfirmAmount.yaml](ch18-workflows/workflows/ConfirmAmount.yaml) | 18-11이 읽는 워크플로 |
| 18-11 | 245 | YAML 파일로 워크플로 만들기 | [Ex18_11_LoadYaml.cs](ch18-workflows/Ex18_11_LoadYaml.cs) | **없음** |

## 19장. 에이전트와 워크플로 결합

폴더: [ch19-agent-workflows](ch19-agent-workflows/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 19-1 | 248 | 세 에이전트를 잇는 보고서 워크플로 | [Ex19_01_ReportChain.cs](ch19-agent-workflows/Ex19_01_ReportChain.cs) | Ollama |
| 19-2 | 250 | 순차·동시 오케스트레이션 한 줄로 만들기 | [Ex19_02_Orchestrations.cs](ch19-agent-workflows/Ex19_02_Orchestrations.cs) | Ollama |
| 19-3 | 251 | 동시 오케스트레이션 결과 받기 | [Ex19_03_ConcurrentResult.cs](ch19-agent-workflows/Ex19_03_ConcurrentResult.cs) | Ollama |
| 19-4 | 252 | 실행 결과(예시 — 답변 내용은 모델에 따라 다릅니다) | [Ex19_03_ConcurrentResult.cs](ch19-agent-workflows/Ex19_03_ConcurrentResult.cs) | 19-3의 실행 결과 |
| 19-5 | 253 | 접수 → 담당 상담 핸드오프 | [Ex19_05_HandoffDesk.cs](ch19-agent-workflows/Ex19_05_HandoffDesk.cs) | Ollama(도구 호출을 지원하는 모델) |
| 19-6 | 255 | 작성자와 검토자의 그룹 채팅 | [Ex19_06_WriterReviewer.cs](ch19-agent-workflows/Ex19_06_WriterReviewer.cs) | Ollama |
| 19-7 | 255 | Magentic 팀 구성 | [Ex19_07_MagenticTeam.cs](ch19-agent-workflows/Ex19_07_MagenticTeam.cs) | Ollama(도구 호출을 지원하는 모델) |
| 19-8 | 258 | 워크플로를 에이전트처럼 쓰기 | [Ex19_08_WorkflowAsAgent.cs](ch19-agent-workflows/Ex19_08_WorkflowAsAgent.cs) | Ollama |

## 20장. 사람이 참여하는 장기 실행 워크플로

폴더: [ch20-human-in-the-loop](ch20-human-in-the-loop/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 20-1 | 263 | 담당자 확인 단계가 있는 워크플로 | [Ex20_01_ReviewWorkflow.cs](ch20-human-in-the-loop/Ex20_01_ReviewWorkflow.cs) | 20-2와 함께 실행 |
| 20-2 | 263 | 요청을 받아 담당자에게 묻고 응답 돌려주기 | [Ex20_02_ReviewLoop.cs](ch20-human-in-the-loop/Ex20_02_ReviewLoop.cs) | **없음** |
| 20-3 | 266 | 파일에 검사점을 남기며 실행하기 | [Ex20_03_CheckpointRun.cs](ch20-human-in-the-loop/Ex20_03_CheckpointRun.cs) | **없음** |
| 20-4 | 267 | 저장 지점에서 이어 가기 | [Ex20_04_ResumeRun.cs](ch20-human-in-the-loop/Ex20_04_ResumeRun.cs) | 20-3을 먼저 실행 |
| 20-5 | 267 | 실행기 필드를 검사점에 담기 | [Ex20_05_RetryCounter.cs](ch20-human-in-the-loop/Ex20_05_RetryCounter.cs) | **없음** |
| 20-6 | 270 | 문서 변환을 하위 워크플로로 묶기 | [Ex20_06_SubWorkflow.cs](ch20-human-in-the-loop/Ex20_06_SubWorkflow.cs) | **없음** |

## 21장. 하네스 에이전트

폴더: [ch21-harness](ch21-harness/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 21-1 | 274 | 사내 AI로 만든 하네스 에이전트 | [Ex21_01_FinanceHarness.cs](ch21-harness/Ex21_01_FinanceHarness.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-2 | 277 | 에이전트의 할 일 목록을 화면에 보여 주기 | [Ex21_02_TodoView.cs](ch21-harness/Ex21_02_TodoView.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-3 | 277 | 실행 결과(예시 — 내용은 모델에 따라 다릅니다) | [Ex21_02_TodoView.cs](ch21-harness/Ex21_02_TodoView.cs) | 21-2의 실행 결과 |
| 21-4 | 279 | 일을 맡을 에이전트를 붙인 주 에이전트 | [Ex21_04_DelegatingLead.cs](ch21-harness/Ex21_04_DelegatingLead.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-5 | 281 | 세 가지 평가기로 반복하기 | [Ex21_05_LoopPatterns.cs](ch21-harness/Ex21_05_LoopPatterns.cs) | Ollama(도구 호출을 지원하는 모델) |
| 21-6 | 283 | 지출결의 점검 스킬 | [SKILL.md](ch21-harness/skills/expense-check/SKILL.md) | 21-7이 읽는 스킬 |
| 21-7 | 285 | 스킬 폴더를 에이전트에 연결하기 | [Ex21_07_SkillsAgent.cs](ch21-harness/Ex21_07_SkillsAgent.cs) | Ollama(도구 호출을 지원하는 모델), 파이썬 |
| 21-8 | 285 | 코드로 정의한 스킬 | [Ex21_08_InlineSkill.cs](ch21-harness/Ex21_08_InlineSkill.cs) | Ollama(도구 호출을 지원하는 모델) |

## 22장. 호스팅과 배포

폴더: [ch22-hosting](ch22-hosting/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 22-1 | 294 | 에이전트를 등록하고 채팅 API 열기 | [Ex22_01_ChatApi.cs](ch22-hosting/web-api/Ex22_01_ChatApi.cs) | Ollama |
| 22-2 | 295 | 답변을 글자 조각으로 흘려보내기 | [Ex22_02_StreamEndpoint.cs](ch22-hosting/web-api/Ex22_02_StreamEndpoint.cs) | 22-1과 함께 실행 |
| 22-3 | 297 | Azure Functions에 지속성 에이전트 올리기 | [Program.cs](ch22-hosting/functions/Program.cs) | Ollama, Azure Functions 도구, 작업 스케줄러 |
| 22-4 | 299 | 오케스트레이션 안에서 에이전트 부르기 | [Orchestration.cs](ch22-hosting/functions/Orchestration.cs) | 22-3과 함께 실행 |
| 22-5 | 301 | AG-UI 엔드포인트 열기 | [Ex22_05_AguiServer.cs](ch22-hosting/web-api/Ex22_05_AguiServer.cs) | Ollama |
| 22-6 | 302 | AG-UI 서버를 에이전트처럼 부르기 | [Ex22_06_AguiClient.cs](ch22-hosting/clients/Ex22_06_AguiClient.cs) | 22-5를 먼저 실행 |
| 22-7 | 303 | 다른 부서의 A2A 에이전트 부르기 | [Ex22_07_A2AClient.cs](ch22-hosting/clients/Ex22_07_A2AClient.cs) | A2A로 공개된 에이전트 |

## 23장. 보안과 권한

폴더: [ch23-security](ch23-security/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 23-1 | 310 | 승인을 받아야 실행되는 도구 | [Ex23_01_ApprovalFlow.cs](ch23-security/console/Ex23_01_ApprovalFlow.cs) | Ollama(도구 호출을 지원하는 모델) |
| 23-2 | 313 | 윈도 인증과 정책으로 채팅 API 보호하기 | [Program.cs](ch23-security/web-auth/Program.cs) | IIS Express, Ollama |
| 23-3 | 314 | 도구 안에서 사용자 권한 확인하기 | [Ex23_03_ExpenseTools.cs](ch23-security/console/Ex23_03_ExpenseTools.cs) | **없음** |
| 23-4 | 316 | 외부 AI 앞에 세운 전송 관문 | [Ex23_04_EgressGate.cs](ch23-security/console/Ex23_04_EgressGate.cs) | **없음** |
| 23-5 | 317 | 채팅 클라이언트에 Purview 정책 검사 붙이기 | [Ex23_05_PurviewChat.cs](ch23-security/console/Ex23_05_PurviewChat.cs) | Microsoft Purview, 외부 AI |

## 24장. 관찰 가능성

폴더: [ch24-observability](ch24-observability/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 24-1 | 321 | 에이전트와 채팅 클라이언트에 추적 붙이기 | [Ex24_01_Telemetry.cs](ch24-observability/console/Ex24_01_Telemetry.cs) | Ollama(도구 호출을 지원하는 모델) |
| 24-2 | 323 | Aspire 대시보드 띄우기 (개발 PC) | [24-02-aspire-dashboard.ps1](ch24-observability/commands/24-02-aspire-dashboard.ps1) | Docker. 명령 모음. 한 줄씩 읽어 보며 쓴다 |
| 24-3 | 325 | DevUI로 에이전트 시험하기 | [Program.cs](ch24-observability/AgentLab/Program.cs) | Ollama |
| 24-4 | 327 | 워크플로에 추적 붙이기 | [Ex24_04_WorkflowTelemetry.cs](ch24-observability/console/Ex24_04_WorkflowTelemetry.cs) | **없음** |
| 24-5 | 329 | 호출마다 토큰 사용량 남기기 | [Ex24_05_UsageLog.cs](ch24-observability/console/Ex24_05_UsageLog.cs) | Ollama |
| 24-6 | 330 | 캐시 토큰을 나눠 비용 계산하기 | [Ex24_06_TokenCost.cs](ch24-observability/console/Ex24_06_TokenCost.cs) | **없음** |
| 24-7 | 333 | 세션마다 경로를 기억하는 라우팅 | [Ex24_07_ModelRouting.cs](ch24-observability/console/Ex24_07_ModelRouting.cs) | **없음** |

## 25장. 평가와 품질 관리

폴더: [ch25-evaluation](ch25-evaluation/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| 25-1 | 338 | 로컬 평가기로 질문 목록 점검하기 | [Ex25_01_LocalEval.cs](ch25-evaluation/Ex25_01_LocalEval.cs) | Ollama |
| 25-2 | 339 | 실행 결과(예시) | [Ex25_01_LocalEval.cs](ch25-evaluation/Ex25_01_LocalEval.cs) | 25-1의 실행 결과 |
| 25-3 | 339 | 지어낸 숫자 점검 — 답의 숫자는 모두 자료에 있어야 한다 | [Ex25_03_NumberCheck.cs](ch25-evaluation/Ex25_03_NumberCheck.cs) | **없음** |
| 25-4 | 341 | 기대 출력과 함께 회귀 시험 돌리기 | [Ex25_04_Regression.cs](ch25-evaluation/Ex25_04_Regression.cs) | Ollama |
| 25-5 | 344 | Foundry 평가기로 심사하기 | [Ex25_05_FoundryEval.cs](ch25-evaluation/Ex25_05_FoundryEval.cs) | Microsoft Foundry |

## 부록 1. 버전 노트

폴더: [chA-appendix](chA-appendix/README.md)

| 예제 | 쪽 | 제목 | 파일 | 준비할 것 |
|---|---:|---|---|---|
| A-1 | 363 | 실험 경고는 필요한 파일에서만 끈다 | [Ex21_01_FinanceHarness.cs](ch21-harness/Ex21_01_FinanceHarness.cs) | 21-1과 함께 실행 |
| A-2 | 364 | 오프라인 패키지 폴더 만들기 (예시) | [A-02-offline-packages.ps1](chA-appendix/commands/A-02-offline-packages.ps1) | 명령 모음. 한 줄씩 읽어 보며 쓴다 |
