# 예제 24-2 · Aspire 대시보드 띄우기 (개발 PC)
# 책: 24-02. Aspire 대시보드와 DevUI로 살펴보기
# 필요: Docker
# 책과 다른 점: 저장소에는 외부 주소를 적지 않으므로, 책에 실린 이미지 이름을 환경 변수로 받는다
#   $env:ASPIRE_DASHBOARD_IMAGE = "<책의 예제 24-2에 있는 이미지 이름>"
if (-not $env:ASPIRE_DASHBOARD_IMAGE) { throw "ASPIRE_DASHBOARD_IMAGE 값이 없습니다." }

docker run -d --name aspire-dashboard `
  -p 4318:18888 -p 4317:18889 `
  -e DOTNET_DASHBOARD_UNSECURED_ALLOW_ANONYMOUS=true `
  $env:ASPIRE_DASHBOARD_IMAGE

# 저장소 맨 위 폴더에서 추적을 보내는 예제를 돌리고, 브라우저에서 http://localhost:4318 을 연다
$env:OTEL_EXPORTER_OTLP_ENDPOINT = "http://localhost:4317"
dotnet run --project ch24-observability/console -- 24-4

# 다 보았으면 지운다
# docker rm -f aspire-dashboard
