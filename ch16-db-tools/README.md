# 16장. 업무 DB 조회 도구

AI가 업무 DB를 읽기만 하게 만듭니다. 검사하고, 틀에 맞추고, 조건만 채우게 합니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 16-1 | 16-01절 207쪽 | 읽기 전용 조회 도구 | [BizQueryTool.cs](BizQueryTool.cs) | **없음** |
| 16-2 | 16-02절 210쪽 | 실행 전에 SQL 검사하기 | [SqlRules.cs](SqlRules.cs) | **없음** |
| 16-3 | 16-03절 214쪽 | 검증된 SQL 틀 하나 — 부서별 예산 대비 집행 | [QueryTemplates.cs](QueryTemplates.cs) | **없음** |
| 16-4 | 16-04절 217쪽 | AI가 채울 조회 신청서 | [BudgetFilter.cs](BudgetFilter.cs) | Ollama |
| 16-5 | 16-04절 218쪽 | 조건을 확인하고 검증된 틀로 조회하기 | [BudgetQuery.cs](BudgetQuery.cs) | **없음** |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch16-db-tools -- 16-5
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 설치할 데이터베이스가 없습니다. 실행할 때마다 `data/sample-biz.sql`로 가상 업무 DB(SQLite 파일)를 새로 만듭니다. 부서와 금액은 지어낸 것입니다.
- 도구는 .NET 공통 부품인 `DbDataSource`로 DB를 받습니다. 기관의 DB에 붙일 때는 `SampleDb` 자리에 그 드라이버가 주는 `DbDataSource`를 넣고, `Support.cs`의 `LimitRows`와 틀 끝의 `LIMIT`을 그 DB의 문법으로 바꿉니다. 계정은 조회 권한만 있는 것을 씁니다.
- 돌려 보는 코드는 `Examples.cs`에 모여 있습니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
