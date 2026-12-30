# 예제 5-1 · 설치 확인과 실습용 모델 준비
# 책: 05-01. 개발 환경 준비
# 책과 다른 점: Windows PowerShell에서도 같은 결과가 나오도록 curl 대신 curl.exe로 적었다
dotnet --list-sdks                   # 10.0.x 가 보이면 성공
ollama --version                     # Ollama 설치 확인
ollama pull qwen2.5:7b               # 노트북에서도 도는 작은 모델(약 5GB)
ollama run qwen2.5:7b "안녕? 한 문장으로 자기소개 해 줘"
curl.exe http://localhost:11434/api/tags # 설치된 모델 목록(JSON)이 나오면 연결 성공

# 11·15장: 임베딩 모델, 14장: 이미지를 읽는 모델
# ollama pull bge-m3
# ollama pull qwen2.5vl:7b
