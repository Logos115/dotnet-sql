IF NOT EXISTS (
    SELECT 1
    FROM sys.schemas s
    INNER JOIN sys.tables t ON t.schema_id = s.schema_id
    WHERE s.name = 'dbo' AND t.name = 'SessionCache'
)
BEGIN
    CREATE TABLE [dbo].[SessionCache](
        [Id] NVARCHAR(449) NOT NULL PRIMARY KEY,
        [Value] VARBINARY(MAX) NOT NULL,
        [ExpiresAtTime] DATETIMEOFFSET NOT NULL,
        [SlidingExpirationInSeconds] BIGINT NULL,
        [AbsoluteExpiration] DATETIMEOFFSET NULL
    );

    CREATE NONCLUSTERED INDEX [Index_ExpiresAtTime]
        ON [dbo].[SessionCache]([ExpiresAtTime]);
END
