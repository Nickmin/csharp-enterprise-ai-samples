# 예제 A-2 · 오프라인 패키지 폴더 만들기 (예시)
# 책: 부록 1. 버전 노트

# ── 인터넷 PC ──
dotnet new console -o fetch ; cd fetch
dotnet add package Microsoft.Agents.AI --version 1.29.0      # 필요한 패키지를 모두 추가
dotnet restore --packages D:\nuget-offline                   # 의존성까지 이 폴더로 받는다

# ── (정해진 절차에 따라 D:\nuget-offline 폴더를 옮긴다) ──

# ── 인터넷이 안 되는 PC ──
dotnet nuget add source D:\nuget-offline -n offline
dotnet restore --source offline
