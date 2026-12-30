-- 예제 10-3에 쓰는 대화 기록 테이블 (SQL Server)
-- 책: 10-03. 대화 기록을 DB에 저장하기
IF OBJECT_ID(N'dbo.AgentChatMessage', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AgentChatMessage (
        Seq        BIGINT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        SessionKey CHAR(32)              NOT NULL,   -- 세션 상태에 보관하는 열쇠
        Role       NVARCHAR(20)          NOT NULL,   -- user, assistant, tool
        Content    NVARCHAR(MAX)         NOT NULL,   -- 메시지 하나를 JSON으로
        UseDb      BIT                   NULL,       -- DB 조회를 켠 대화인지(모르면 NULL)
        CreatedAt  DATETIME2             NOT NULL
    );
    CREATE INDEX IX_AgentChatMessage_Session ON dbo.AgentChatMessage (SessionKey, Seq);
END
