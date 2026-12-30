# 다른 사람의 저작물과 라이선스

이 저장소에는 다른 사람이 만든 라이브러리의 파일이 들어 있지 않습니다. 라이브러리는 빌드할 때 NuGet에서 내려받습니다.
아래는 그 라이브러리와, 예제를 쓰면서 바탕으로 삼은 자료의 라이선스입니다.
각 라이브러리의 정확한 조건은 내려받은 패키지에 든 라이선스 글을 따릅니다.

## 직접 쓰는 패키지

| 패키지 | 버전 | 라이선스 | 저작권자 |
|---|---|---|---|
| Microsoft.Agents.AI | 1.29.0 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Harness | 1.29.0 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.OpenAI | 1.29.0 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Workflows | 1.29.0 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Workflows.Declarative | 1.29.0 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.A2A | 1.29.0-rc1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Purview | 1.29.0-rc1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.DevUI | 1.29.0-preview.261207.1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Foundry | 1.29.0-preview.261207.1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Hosting | 1.29.0-preview.261207.1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Hosting.AGUI.AspNetCore | 1.29.0-preview.261207.1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Hosting.AspNetCore | 1.29.0-preview.261207.1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Hosting.OpenAI | 1.29.0-alpha.261207.1 | MIT | Microsoft Corporation |
| Microsoft.Agents.AI.Hosting.AzureFunctions | 1.16.2-preview.261211.1 | MIT | Microsoft Corporation |
| Microsoft.Extensions.AI | 11.0.1 | MIT | .NET Foundation과 기여자 |
| Microsoft.Extensions.AI.OpenAI | 11.0.1 | MIT | .NET Foundation과 기여자 |
| Microsoft.Extensions.Hosting | 11.0.0 | MIT | .NET Foundation과 기여자 |
| Microsoft.Extensions.Configuration.UserSecrets | 11.0.0 | MIT | .NET Foundation과 기여자 |
| Microsoft.Extensions.Configuration.EnvironmentVariables | 11.0.0 | MIT | .NET Foundation과 기여자 |
| Microsoft.Extensions.Logging.Console | 11.0.0 | MIT | .NET Foundation과 기여자 |
| Microsoft.Data.Sqlite | 11.0.1 | MIT | .NET Foundation과 기여자 |
| System.Numerics.Tensors | 11.0.0 | MIT | .NET Foundation과 기여자 |
| System.Text.Json | 11.0.1 | MIT | .NET Foundation과 기여자 |
| System.Security.Cryptography.Pkcs | 10.0.16 | MIT | .NET Foundation과 기여자 |
| Azure.AI.Projects | 3.0.0 | MIT | Microsoft Corporation, .NET Foundation |
| Azure.Identity | 1.21.0 | MIT | Microsoft Corporation, .NET Foundation |
| Microsoft.Azure.Functions.Worker | 2.52.0 | MIT | Microsoft Corporation, .NET Foundation |
| Microsoft.Azure.Functions.Worker.Sdk | 2.1.0 | MIT | Microsoft Corporation, .NET Foundation |
| Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore | 2.1.1 | MIT | Microsoft Corporation, .NET Foundation |
| Microsoft.Azure.Functions.Worker.Extensions.DurableTask | 1.24.0 | MIT | Microsoft Corporation, .NET Foundation |
| Microsoft.Azure.Functions.Worker.Extensions.DurableTask.AzureManaged | 1.12.0 | MIT | Microsoft Corporation, .NET Foundation |
| Microsoft.Data.SqlClient | 7.1.2 | MIT(윈도용 부품은 아래 설명) | .NET Foundation |
| Microsoft.ML.OnnxRuntimeGenAI | 0.20.0 | MIT | Microsoft Corporation |
| CommunityToolkit.VectorData.InMemory | 1.0.1 | MIT | .NET Foundation과 기여자 |
| OllamaSharp | 5.5.2 | MIT | Andreas Wäscher |
| OpenAI | 2.15.0 | MIT | OpenAI |
| AGUI.Client | 1.0.1 | MIT | AG-UI 프로젝트 |
| ModelContextProtocol | 2.4.0 | Apache-2.0(예전에 쓰인 일부는 MIT) | MCP 프로젝트 기여자 |
| ModelContextProtocol.AspNetCore | 2.4.0 | Apache-2.0(예전에 쓰인 일부는 MIT) | MCP 프로젝트 기여자 |
| OpenTelemetry | 1.21.0 | Apache-2.0 | OpenTelemetry Authors |
| OpenTelemetry.Exporter.OpenTelemetryProtocol | 1.21.0 | Apache-2.0 | OpenTelemetry Authors |
| Dapper | 2.1.79 | Apache-2.0 | Dapper 기여자 |
| PdfPig | 0.1.16 | Apache-2.0 | PdfPig 기여자 |

## 따로 알아 둘 것

- **Microsoft.Data.SqlClient.SNI.runtime**: `Microsoft.Data.SqlClient`가 윈도에서 함께 내려받는 부품입니다. 오픈소스가 아니라 Microsoft의 소프트웨어 사용 조건을 따릅니다. 예제 10-3과 11-1에서만 쓰며, 이 저장소에는 그 파일이 들어 있지 않습니다. 프로그램을 만들어 배포할 때는 그 조건을 확인하세요.
- **SQLite**: `Microsoft.Data.Sqlite`가 함께 내려받는 데이터베이스 엔진입니다. SQLite 자체는 퍼블릭 도메인이고, .NET에서 부르는 부분(SQLitePCLRaw)은 Apache-2.0입니다.
- **A2A .NET SDK**: `Microsoft.Agents.AI.A2A`가 함께 내려받습니다. Apache-2.0입니다.
- **나눔고딕 글꼴**: `ch15-embeddings/data/여비규정.pdf`에 이 문서에 쓰인 글자만 들어 있습니다. Copyright (c) NAVER Corporation. SIL Open Font License 1.1에 따라 문서에 넣어 배포할 수 있습니다.
- **예시 자료**: 규정, 영수증, 공고문, 금액은 모두 이 책을 위해 지어낸 것입니다.

## 바탕으로 삼은 공식 예제

이 책의 예제는 Microsoft Agent Framework 공식 저장소의 예제를 바탕으로, 우리말 업무 상황에 맞게 고쳐 썼습니다.
그래서 공식 저장소의 고지문을 함께 싣습니다.

```text
MIT License

Copyright (c) Microsoft Corporation.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE
```
