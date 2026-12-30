# 『C#, 기업AI 구축』 예제 소스

[![빌드와 실행 확인](../../actions/workflows/build.yml/badge.svg)](../../actions/workflows/build.yml)

책 『C#, 기업AI 구축 — Microsoft Agent Framework로 만드는 공공기관 재무 AI 이야기』(민홍규 지음, 작가와)의 예제를 장별로 모은 저장소입니다.
책을 읽다가 궁금한 코드를 바로 실행해 볼 수 있도록 .NET 10 프로젝트로 묶었습니다. Microsoft Agent Framework(MAF)는 책과 같은 1.29.0을 씁니다.

**예제 번호나 책의 쪽수로 찾으려면 [예제 찾아보기](EXAMPLES.md)를 보세요.**

## 처음 실행해 보기

AI 서버가 없어도 되는 예제부터 돌려 봅니다.

1. 이 화면 위쪽의 초록색 **Code** 단추를 누르고 **Download ZIP**으로 내려받아 압축을 풉니다. Git을 쓴다면 복제해도 됩니다.
2. .NET 10 SDK를 설치합니다(책 68쪽). 터미널에서 `dotnet --list-sdks`를 쳐서 `10.0`으로 시작하는 줄이 보이면 됩니다.
3. 압축을 푼 폴더에서 아래 명령을 실행합니다. 처음 한 번은 패키지를 내려받느라 시간이 걸립니다.

```powershell
dotnet run --project ch01-ai-agents -- 1-1
```

이렇게 나오면 준비가 끝난 것입니다.

```text
── 예제 1-1 · 에이전트 루프를 흉내 낸 개념 코드
모델 호출: 메시지 2개
도구 실행: IsLateNight(23:30)
모델 호출: 메시지 4개
최종 답: 도구로 확인해 보니 '심야 사용임'입니다. 사유를 적어 승인을 받으세요.
```

`--project` 뒤에는 장 폴더를, `--` 뒤에는 예제 번호를 적습니다. 번호를 빼면 그 장의 예제 목록이 나오고 번호를 묻습니다.

**Visual Studio 2026**에서는 `CSharpEnterpriseAIBook.slnx`를 엽니다. 솔루션 탐색기에서 장을 마우스 오른쪽 단추로 눌러 [시작 프로젝트로 설정]을 고르고, F5를 누른 뒤 예제 번호를 입력합니다.

## AI가 답하는 예제 실행하기

내 PC에 Ollama를 설치하고(책 68쪽) 모델을 받아 둡니다. 대부분의 예제는 첫 줄의 모델 하나면 됩니다.

```powershell
ollama pull qwen2.5:7b      # 대화 — 대부분의 예제
ollama pull bge-m3          # 임베딩 — 11-1, 11-3, 15-1, 15-3
ollama pull qwen2.5vl:7b    # 이미지 — 14-4
ollama pull qwen3.5:9b      # 생각 모드 — 6-5
```

```powershell
dotnet run --project ch05-first-agent -- 5-6
```

다른 PC에 있는 Ollama를 쓰려면 주소와 모델을 알려 줍니다.

```powershell
$env:OLLAMA_ENDPOINT = "http://<AI 서버 주소>:11434"
$env:OLLAMA_MODEL = "<쓸 모델>"
```

## 책의 순서대로 보기

### 1부. 기업 AI와 MAF 이해

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 1장. 기업 AI와 AI 에이전트 | 18 | [ch01-ai-agents](ch01-ai-agents/README.md) | 1-1 ~ 1-2 | 1-1, 1-2 |
| 2장. Microsoft Agent Framework 한눈에 보기 | 29 | [ch02-maf-overview](ch02-maf-overview/README.md) | 2-1 ~ 2-5 | 2-2 |
| 3장. 기업 AI 아키텍처 설계 | 44 | [ch03-architecture](ch03-architecture/README.md) | 3-1 ~ 3-3 | 3-3 |
| 4장. 사례로 보기 — 재무 AI 프로젝트 개요 | 56 | (예제 없음) | | |

### 2부. 에이전트 만들기

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 5장. 개발 환경과 첫 번째 에이전트 | 67 | [ch05-first-agent](ch05-first-agent/README.md) | 5-1 ~ 5-8 | 5-3 |
| 6장. 채팅 클라이언트와 모델 공급자 | 80 | [ch06-models](ch06-models/README.md) | 6-1 ~ 6-5 | — |
| 7장. 도구로 업무 기능 연결하기 | 96 | [ch07-tools](ch07-tools/README.md) | 7-1 ~ 7-4 | — |
| 8장. MCP로 도구 확장하기 | 108 | [ch08-mcp](ch08-mcp/README.md) | 8-1 ~ 8-10 | 8-7, 8-10 |
| 9장. 사례로 보기 — 재무 AI와 에이전트·도구 | 127 | [ch09-case-tools](ch09-case-tools/README.md) | 9-1 ~ 9-2 | — |

### 3부. 대화·상태·제어

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 10장. 에이전트 세션과 대화 기록 | 135 | [ch10-sessions](ch10-sessions/README.md) | 10-1 ~ 10-4 | — |
| 11장. 컨텍스트 공급자와 메모리 | 148 | [ch11-context](ch11-context/README.md) | 11-1 ~ 11-3 | — |
| 12장. 미들웨어로 에이전트 제어하기 | 157 | [ch12-middleware](ch12-middleware/README.md) | 12-1 ~ 12-10 | 12-4, 12-5 |
| 13장. 사례로 보기 — 재무 AI와 대화·통제 | 174 | [ch13-case-conversation](ch13-case-conversation/README.md) | 13-1 ~ 13-2 | 13-1, 13-2 |

### 4부. 사내 데이터 연결

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 14장. RAG로 사내 지식 연결하기 | 181 | [ch14-rag](ch14-rag/README.md) | 14-1 ~ 14-4 | — |
| 15장. 임베딩과 벡터 저장소 | 194 | [ch15-embeddings](ch15-embeddings/README.md) | 15-1 ~ 15-6 | 15-4, 15-5, 15-6 |
| 16장. 업무 DB 조회 도구 | 206 | [ch16-db-tools](ch16-db-tools/README.md) | 16-1 ~ 16-5 | 16-1, 16-2, 16-3, 16-5 |
| 17장. 사례로 보기 — 재무 AI와 사내 데이터 | 221 | (예제 없음) | | |

### 5부. 다단계 업무 자동화

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 18장. 워크플로 기초 | 226 | [ch18-workflows](ch18-workflows/README.md) | 18-1 ~ 18-11 | 18-2, 18-4, 18-7, 18-8, 18-9, 18-11 |
| 19장. 에이전트와 워크플로 결합 | 247 | [ch19-agent-workflows](ch19-agent-workflows/README.md) | 19-1 ~ 19-8 | — |
| 20장. 사람이 참여하는 장기 실행 워크플로 | 261 | [ch20-human-in-the-loop](ch20-human-in-the-loop/README.md) | 20-1 ~ 20-6 | 20-2, 20-3, 20-5, 20-6 |
| 21장. 하네스 에이전트 | 272 | [ch21-harness](ch21-harness/README.md) | 21-1 ~ 21-8 | — |

### 6부. 운영·보안·평가

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 22장. 호스팅과 배포 | 290 | [ch22-hosting](ch22-hosting/README.md) | 22-1 ~ 22-7 | — |
| 23장. 보안과 권한 | 306 | [ch23-security](ch23-security/README.md) | 23-1 ~ 23-5 | 23-3, 23-4 |
| 24장. 관찰 가능성 | 319 | [ch24-observability](ch24-observability/README.md) | 24-1 ~ 24-7 | 24-4, 24-6, 24-7 |
| 25장. 평가와 품질 관리 | 335 | [ch25-evaluation](ch25-evaluation/README.md) | 25-1 ~ 25-5 | 25-3 |

### 부록

| 장 | 쪽 | 폴더 | 예제 | AI 서버 없이 되는 예제 |
|---|---:|---|---|---|
| 부록 1. 버전 노트 | 362 | [chA-appendix](chA-appendix/README.md) | A-1 ~ A-2 | — |

7부 ‘마치며’(26~28장)에는 예제가 없습니다.

## 폴더와 파일

| 이름 | 들어 있는 것 |
|---|---|
| `ch01-…` ~ `ch25-…`, `chA-appendix` | 책의 장. 숫자가 장 번호이고, 폴더마다 실행하는 법을 적은 README가 있습니다. |
| `Ex05_06_….cs` | 예제 5-6. 책의 몇 절에 나오는지, 무엇이 필요한지를 맨 위에 적었습니다. |
| `Program.cs` | 번호를 받아 예제를 고르는 실행 메뉴 |
| `commands` | 책에 나오는 명령 모음. 통째로 실행하지 말고 한 줄씩 읽어 보며 씁니다. |
| `files` | 책에 나오는 설정 파일의 본보기 |
| `data`, `Prompts`, `skills`, `workflows` | 예제가 읽는 자료 |
| `common` | 여러 장이 함께 쓰는 코드. 실행 메뉴, 설정 읽기, 가짜 모델, 가상 규정, 가상 조회 도구입니다. |

## 책의 코드와 다른 점

책에 실린 코드는 이름과 순서를 그대로 두고, 번호마다 따로 실행되도록 앞뒤를 채웠습니다. 다른 곳은 다음과 같습니다.

- **주소, 키, 모델 이름은 설정에서 읽습니다.** 그래서 책에서 `new OllamaApiClient(...)`로 시작하는 자리에 `LocalAi.CreateChatClient()`가 나오기도 합니다. 하는 일은 같습니다.
- **기본 모델이 작습니다.** 책은 서버용 `qwen2.5:72b`로 설명하고, 여기서는 노트북에서도 도는 `qwen2.5:7b`를 씁니다.
- **자료는 실행 폴더에서 읽고 씁니다.** 책에 드라이브 경로나 파일 이름만 적힌 자리에는 `data`와 `work` 폴더를 썼습니다.
- **줄여 쓴 곳을 채웠습니다.** 책에 줄임표로 적었거나 이름만 나오는 부분에는 지어낸 예시를 넣었습니다.
- **16장은 SQLite로 돌립니다.** 데이터베이스를 설치하지 않아도 되도록 한 것입니다. 그래서 SQL 틀의 마지막 줄이 `FETCH FIRST` 대신 `LIMIT`입니다.

그 밖에 다르게 쓴 예제에는 파일 맨 위에 `책과 다른 점`을 적어 두었습니다.

## 설정값

이 저장소에는 접속 주소도 키도 들어 있지 않습니다. 필요한 값은 내 PC에만 저장합니다.

```powershell
dotnet user-secrets set EXTERNAL_AI_KEY "<키>" --id csharp-enterprise-ai-samples
```

환경 변수로 넣어도 됩니다. 둘 다 있으면 환경 변수를 씁니다. 값이 없으면 예제가 어떤 값이 필요한지 알려 주고 멈춥니다.

| 이름 | 넣을 값 | 쓰는 예제 |
|---|---|---|
| `OLLAMA_ENDPOINT` | Ollama 주소(기본값 `http://localhost:11434`) | AI가 답하는 예제 전부 |
| `OLLAMA_MODEL` | 대화 모델(기본값 `qwen2.5:7b`) | AI가 답하는 예제 전부 |
| `OLLAMA_EMBEDDING_MODEL` | 임베딩 모델(기본값 `bge-m3`) | 11-1, 11-3, 15-1, 15-3 |
| `OLLAMA_VISION_MODEL` | 이미지 모델(기본값 `qwen2.5vl:7b`) | 14-4 |
| `OLLAMA_THINKING_MODEL` | 생각 모드가 있는 모델(기본값 `qwen3.5:9b`) | 6-5 |
| `EXTERNAL_AI_ENDPOINT`<br>`EXTERNAL_AI_KEY`<br>`EXTERNAL_AI_MODEL` | OpenAI 호환 외부 AI의 주소, 키, 모델 | 3-2, 9-1, 23-5 |
| `GATEWAY_ENDPOINT`<br>`GATEWAY_API_KEY`<br>`GATEWAY_MODEL` | OpenAI 호환 게이트웨이의 주소, 키, 모델 | 6-2 |
| `OPENAI_API_KEY` | OpenAI 키 | 6-2 |
| `AZURE_OPENAI_ENDPOINT` | Azure OpenAI 주소 | 6-2, 8-3 |
| `AZURE_OPENAI_DEPLOYMENT_NAME` | Azure OpenAI의 배포 이름 | 6-2 |
| `AZURE_OPENAI_TOKEN_SCOPE` | 토큰 범위(책 84쪽 예제 6-2에 적힌 값) | 6-2, 8-3 |
| `FOUNDRY_PROJECT_ENDPOINT`<br>`FOUNDRY_MODEL` | Microsoft Foundry 프로젝트의 주소와 모델 | 6-3, 7-3, 25-5 |
| `VECTOR_STORE_ID` | Foundry에 만들어 둔 벡터 저장소 | 7-3 |
| `ONNX_MODEL_PATH` | 내려받은 ONNX 모델 폴더 | 6-4 |
| `REGULATION_DIR` | 규정 폴더(비우면 예제용 가상 규정) | 8-2 |
| `HOSTED_MCP_URL` | 공개 MCP 서버 주소(책 114쪽 예제 8-3에 적힌 값) | 8-3 |
| `INTERNAL_MCP_URL`<br>`MCP_API_KEY` | 키로 지키는 MCP 서버의 주소와 키 | 8-4 |
| `OAUTH_MCP_URL` | 로그인으로 지키는 MCP 서버의 주소 | 8-4 |
| `AGENT_DB` | SQL Server 연결 문자열 | 10-3, 11-1 |
| `AGUI_SERVER_URL` | AG-UI 서버 주소(비우면 22-5를 띄운 내 PC) | 22-6 |
| `CONTRACT_AGENT_HOST` | A2A로 공개된 에이전트의 주소 | 22-7 |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | 추적을 받을 주소(비우면 내 PC의 4317 포트) | 24-1, 24-4 |
| `ASPIRE_DASHBOARD_IMAGE` | 대시보드 이미지 이름(책 323쪽 예제 24-2에 적힌 값) | 24-2 |

## 자주 겪는 문제

| 이런 일이 생기면 | 이렇게 해 보세요 |
|---|---|
| .NET 10을 찾지 못한다고 나온다 | .NET 10 SDK를 설치하고 터미널을 새로 엽니다. |
| 패키지를 내려받지 못한다 | 인터넷이 되는 곳에서 먼저 빌드합니다. 인터넷이 안 되는 PC로 옮기는 법은 예제 A-2에 있습니다. |
| “서버에 연결하지 못했습니다” | Ollama가 켜져 있는지 봅니다. 다른 PC의 Ollama라면 `OLLAMA_ENDPOINT`를 확인합니다. |
| “모델이나 주소를 찾지 못했습니다(404)” | `ollama list`로 받아 둔 모델을 보고, 없으면 `ollama pull`로 받습니다. |
| 첫 답이 아주 늦다 | 모델을 메모리에 올리는 중입니다. 그래픽 카드가 없으면 더 오래 걸립니다. |
| 도구를 부르지 않거나 엉뚱한 답을 한다 | 작은 모델에서 생기는 일입니다. 다시 실행하거나 `OLLAMA_MODEL`에 더 큰 모델을 넣습니다. |
| 한글이 깨져 보인다 | 옛 명령 프롬프트 창 대신 Windows 터미널에서 실행합니다. |
| 그런 예제가 없다고 나온다 | 번호를 빼고 실행해 그 장의 목록을 봅니다. 실행 결과만 실은 번호(예: 5-7)는 바로 앞 예제를 실행하면 됩니다. |

## 확인한 범위

- **빌드와 실행**: 저장소에 올릴 때마다 윈도와 리눅스에서 전체를 빌드하고, AI 서버 없이 되는 예제 34개를 돌려 봅니다.
- **AI가 답하는 예제**: 끝까지 돌아가는지만 확인했습니다. 답의 내용은 쓰는 모델에 따라 달라집니다.
- **빌드만 확인**: 클라우드 계정이나 별도 서버가 있어야 하는 6-3, 7-3, 8-3, 22-3, 22-4, 23-2, 23-5, 25-5와 6-2의 OpenAI·Azure OpenAI, 6-4의 ONNX, 10-3과 11-1의 SQL Server 부분입니다.
- **문법만 확인**: `commands` 폴더의 명령입니다.

## 알아 두기

- 규정, 부서, 금액, 테이블 이름은 모두 예제를 위해 지어낸 것이며 실제 기관과 관계없습니다.
- 배우기 위한 예제입니다. 업무에 쓸 때는 인증, 권한, 기록, 오류 처리를 환경에 맞게 더하세요.
- 미리 보기 단계의 패키지가 섞여 있습니다. 버전은 `Directory.Packages.props` 한곳에 모아 고정했고, 버전을 올리면 코드를 고쳐야 할 수 있습니다.

## 고칠 곳을 찾았다면

예제가 책과 다르게 돌거나 고칠 곳이 보이면 이 화면 위쪽의 **Issues**에 예제 번호와 화면에 나온 글을 남겨 주세요. 고친 내용은 이 저장소에 반영합니다.

## 라이선스

예제 소스는 [MIT 라이선스](LICENSE)로 공개합니다. 책의 본문과 그림은 여기에 들어 있지 않으며, 지은이의 허락 없이 옮길 수 없습니다.
예제가 쓰는 패키지와 바탕으로 삼은 공식 예제의 라이선스는 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)에 정리했습니다.
