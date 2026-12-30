# 예제 5-4 · 프로젝트 만들기와 패키지 추가
# 책: 05-03. 첫 번째 에이전트 만들기
dotnet new console -n FinAgent -f net10.0
cd FinAgent
dotnet add package Microsoft.Agents.AI --version 1.29.0
dotnet add package OllamaSharp --version 5.5.2
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.Configuration.UserSecrets
dotnet add package Microsoft.Extensions.Configuration.EnvironmentVariables
