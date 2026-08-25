CREATE FUNCTION dbo.fn_ResolveUsersFromType
(
    @EntityType INT,
    @EntityId   NVARCHAR(450)
)
RETURNS TABLE
AS
RETURN
(
    -- =========================
    -- EntityType = 1 → User
    -- =========================
    SELECT @EntityId AS UserId
    WHERE @EntityType = 1

    UNION ALL

    -- =========================
    -- EntityType = 2 → Role
    -- =========================
    SELECT ur.UserId
    FROM AspNetUserRoles ur
    WHERE @EntityType = 2
      AND ur.RoleId = @EntityId

    UNION ALL

    -- =========================
    -- EntityType = 3 → ActionGroup
    -- =========================
    SELECT ag.UserId
    FROM dbo.fn_GetUserIdsByActionGroup(@EntityId) ag
    WHERE @EntityType = 3
);