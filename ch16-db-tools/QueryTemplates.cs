// 예제 16-3 · 검증된 SQL 틀 — 부서별 예산 대비 집행(예제 16-5에서 쓰는 틀 둘도 함께)
// 책: 16-03. 자연어 질의와 SQL 생성의 위험
// 테이블·열 이름은 설명을 위한 가상의 이름이다. 구조는 data/sample-biz.sql에 있다
// 책과 다른 점: 예시 DB(SQLite)에 맞춰 마지막 줄의 FETCH FIRST … ROWS ONLY를 LIMIT으로 썼다
namespace BookSamples.Ch16;

public static class QueryTemplates
{
    // 예산과 집행을 '따로' 합계 낸 뒤 조인한다 → 금액 부풀림 방지
    public const string 부서별집행률 = """
        SELECT 예산.부서코드, 부서.부서명, 예산.예산금액,
               COALESCE(집행.집행금액, 0) AS 집행금액,
               ROUND(COALESCE(집행.집행금액, 0) * 100.0
                     / NULLIF(예산.예산금액, 0), 1) AS 집행률
          FROM (SELECT 부서코드, SUM(예산금액) AS 예산금액
                  FROM 예산내역
                 WHERE 회계연도 = :연도 GROUP BY 부서코드) 예산
          LEFT JOIN (SELECT 사용부서코드 AS 부서코드, SUM(집행금액) AS 집행금액
                       FROM 집행내역
                      WHERE 회계연도 = :연도 GROUP BY 사용부서코드) 집행
                 ON 집행.부서코드 = 예산.부서코드
          JOIN 부서정보 부서 ON 부서.부서코드 = 예산.부서코드
         WHERE (:부서 IS NULL OR 부서.부서명 = :부서)
         ORDER BY 집행률 DESC
         LIMIT {상위개수}
        """;

    // 책에는 이름만 나오는 틀. 여기서도 예산과 집행을 따로 합계 낸다
    public const string 비목별집행 = """
        WITH 대상 AS (SELECT 부서코드 FROM 부서정보 WHERE :부서 IS NULL OR 부서명 = :부서)
        SELECT 예산.비목, 예산.예산금액, COALESCE(집행.집행금액, 0) AS 집행금액
          FROM (SELECT 비목, SUM(예산금액) AS 예산금액 FROM 예산내역
                 WHERE 회계연도 = :연도 AND 부서코드 IN (SELECT 부서코드 FROM 대상)
                 GROUP BY 비목) 예산
          LEFT JOIN (SELECT 비목, SUM(집행금액) AS 집행금액 FROM 집행내역
                      WHERE 회계연도 = :연도 AND 사용부서코드 IN (SELECT 부서코드 FROM 대상)
                      GROUP BY 비목) 집행
                 ON 집행.비목 = 예산.비목
         ORDER BY 집행금액 DESC
         LIMIT {상위개수}
        """;

    // 책에는 이름만 나오는 틀. 날짜 앞 일곱 글자(예: 2026-08)가 집행한 달이다
    public const string 월별추이 = """
        SELECT SUBSTR(집행.집행일자, 1, 7) AS 집행월, COUNT(*) AS 건수, SUM(집행.집행금액) AS 집행금액
          FROM 집행내역 집행
          JOIN 부서정보 부서 ON 부서.부서코드 = 집행.사용부서코드
         WHERE 집행.회계연도 = :연도 AND (:부서 IS NULL OR 부서.부서명 = :부서)
         GROUP BY SUBSTR(집행.집행일자, 1, 7)
         ORDER BY 집행월
         LIMIT {상위개수}
        """;
}
