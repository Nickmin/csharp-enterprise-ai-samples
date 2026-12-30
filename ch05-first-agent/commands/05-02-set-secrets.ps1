# 예제 5-2 · user-secrets와 환경 변수에 키 넣기
# 책: 05-02. 비밀 정보 관리 — 환경 변수와 user-secrets
# 꺾쇠 자리에 내 값을 넣어 직접 입력한다. 값을 넣은 이 파일을 저장소에 올리지 않는다

# 개발 PC: 프로젝트 폴더에서
dotnet user-secrets init
dotnet user-secrets set "AI:External:ApiKey" "<여기에 키>"
dotnet user-secrets list             # 값이 들어갔는지 확인

# 서버: 콜론(:) 대신 밑줄 두 개(__)를 쓴다
[Environment]::SetEnvironmentVariable("AI__External__ApiKey", "<여기에 키>", "Machine")
