CREATE FUNCTION dbo.fn_GetUserIdsByActionGroup
(
    @ActionGroupId NVARCHAR(250)
)
RETURNS TABLE
AS
RETURN
(
    -- User group (GroupType = 1)
    SELECT ag.Entities AS UserId
    FROM ActionGroup ag
    WHERE ag.Id = @ActionGroupId
      AND ag.EntityType = 1

    UNION ALL

    -- Role group (GroupType = 2)
    SELECT DISTINCT 
        ur.UserId
    FROM ActionGroup ag
    CROSS APPLY STRING_SPLIT(ag.Entities, ',') roles
    INNER JOIN AspNetUserRoles ur 
        ON ur.RoleId = roles.value
    WHERE ag.Id = @ActionGroupId
      AND ag.EntityType = 2
);

GO