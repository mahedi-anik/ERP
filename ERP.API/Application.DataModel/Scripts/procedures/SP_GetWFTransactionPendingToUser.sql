CREATE PROCEDURE dbo.SP_GetWFTransactionPendingToUser @ModuleId VARCHAR(50),
@SubModuleId VARCHAR(50),
@SourceId VARCHAR(50),
@UserId VARCHAR(50)

AS BEGIN DECLARE @RoleIds TABLE (Id VARCHAR(50));

INSERT INTO
    @RoleIds
SELECT
    RoleId
FROM
    AspNetUserRoles
WHERE
    UserId = @UserId;

SELECT
    TOP 1 wfTran.*
FROM
    WorkFlowTransactions wfTran
    LEFT JOIN ActionGroup ag ON wfTran.ActorType = 3
    AND CAST (ag.Id AS VARCHAR(50)) = wfTran.ActorTypeId
WHERE
    ModuleId = @ModuleId
    AND SubmoduleId = @SubmoduleId
    AND SourceId = @SourceId
    AND (
        (
            wfTran.ActorType = 1
            AND wfTran.ActorTypeId = @UserId
        )
        OR (
            wfTran.ActorType = 2
            AND wfTran.ActorTypeId IN (
                SELECT
                    Id
                FROM
                    @RoleIds
            )
        )
        OR (
            wfTran.ActorType = 3
            AND (
                ag.EntityType = 1
                AND ActorTypeId IN (
                    SELECT
                        *
                    FROM
                        STRING_SPLIT(ag.Entities, ',')
                )
            )
            OR (
                ag.EntityType = 2
                AND EXISTS (
                    SELECT
                        Id
                    FROM
                        @RoleIds
                    WHERE
                        Id IN (
                            SELECT
                                *
                            FROM
                                STRING_SPLIT(ag.Entities, ',')
                        )
                )
            )
        )
    )
END

GO