# 예제 2-4 · 패키지 설치 명령
# 책: 02-04. 패키지 구성과 버전 정책
dotnet new console -n FinAgent
cd FinAgent
dotnet add package Microsoft.Agents.AI          # 정식
dotnet add package OllamaSharp                  # 사내 Ollama 연결
dotnet add package Microsoft.Agents.AI.Hosting.AspNetCore --prerelease   # 미리 보기
