CREATE PROCEDURE dbo.SP_GetWorkFlowStepUsers
@HierarchyGroup NVARCHAR(250),
@ApprovalHierarchyId NVARCHAR(250),
@RelativeApprovalHierarchyId NVARCHAR(250),
@ReferenceId NVARCHAR(250),
@UserId NVARCHAR(250)
AS
BEGIN
    IF @HierarchyGroup IS NOT NULL
    BEGIN
       SELECT ah.*, hn.Name AS NodeName, hn.ParentId AS ParentNodeId, 0 AS NodeLevel, anu.Id UserId, anu.UserName
       FROM HierarchyNodes hn
    	      INNER JOIN [dbo].[ApprovalHierarchies] ah on hn.Id = ah.NodeId
			      LEFT JOIN AspNetUserRoles anur ON anur.RoleId = ah.EntityId and ah.EntityType = 1
    	      INNER JOIN AspNetUsers anu ON anu.Id = (CASE WHEN ah.EntityType = 2 THEN ah.EntityId 
    											         WHEN ah.EntityType = 1 THEN anur.UserId ELSE null END)
       WHERE
            --hn.HierarchyType = @HierarchyGroup AND 
            anu.Id = ISNULL(@UserId, anu.Id)
            AND (ah.ReferenceId IS NULL OR ah.ReferenceId = ISNULL(@ReferenceId, ah.ReferenceId))
    END
    ELSE IF @ApprovalHierarchyId IS NOT NULL
    BEGIN
--         WITH HierarchyLevels AS (
--            SELECT ah.*, hs.Name AS NodeName, hs.ParentId AS ParentNodeId, 1 AS NodeLevel
--            FROM HierarchyNodes hs
--    	      INNER JOIN [dbo].[ApprovalHierarchies] ah on hs.Id = ah.NodeId
--            WHERE ah.NodeId = @ApprovalHierarchyId AND (ah.ReferenceId IS NULL OR ISNULL(@ReferenceId,'') = CASE WHEN @ReferenceId IS NULL THEN '' ELSE ISNULl(ah.ReferenceId,'') END)
--        )
--        SELECT ah.*, anu.Id UserId, anu.UserName
--        FROM HierarchyLevels ah
--    	    LEFT JOIN AspNetUserRoles anur ON anur.RoleId = ah.EntityId and ah.EntityType = 1
--    	    INNER JOIN AspNetUsers anu ON anu.Id = (CASE WHEN ah.EntityType = 2 THEN ah.EntityId 
--    											         WHEN ah.EntityType = 1 THEN anur.UserId ELSE null END)
--    
--        ORDER BY NodeLevel DESC;

       SELECT ah.*, hn.Name AS NodeName, hn.ParentId AS ParentNodeId, 0 AS NodeLevel, anu.Id UserId, anu.UserName
       FROM ApprovalHierarchies ah
    	      INNER JOIN HierarchyNodes hn on hn.Id = ah.NodeId
            CROSS APPLY dbo.fn_ResolveUsersFromType(ah.EntityType, ah.EntityId) ru
    	      INNER JOIN AspNetUsers anu ON anu.Id = ru.UserId
--              IN(
--              CASE WHEN ah.EntityType = 1 THEN ah.EntityId
--                   WHEN ah.EntityType = 2 THEN (SELECT UserId FROM AspNetUserRoles anur WHERE anur.RoleId = ah.EntityId)
--                   WHEN ah.EntityType = 3 THEN (SELECT * FROM dbo.fn_GetUserIdsByActionGroup(ah.EntityId))
--                   ELSE null END)
       WHERE ah.Id = @ApprovalHierarchyId 
            AND anu.Id = ISNULL(@UserId, anu.Id)
            AND (ah.ReferenceId IS NULL OR ah.ReferenceId = ISNULL(@ReferenceId, ah.ReferenceId))
    END
    ELSE IF @RelativeApprovalHierarchyId IS NOT NULL
    BEGIN
--        WITH HierarchyLevels AS (
--            SELECT hn.*, 1 AS NodeLevel
--            FROM HierarchyNodes hn
--            WHERE hn.Id = @RelativeNodeId
--    
--            UNION ALL
--    
--            SELECT hs2.*, HL.NodeLevel + 1
--            FROM HierarchyNodes hs2            
--            JOIN HierarchyLevels HL ON hs2.Id = HL.ParentId
--        )
--        SELECT ah.*, hl.Name AS NodeName, hl.ParentId AS ParentNodeId, 1 AS NodeLevel, anu.Id UserId, anu.UserName
--        FROM HierarchyLevels hl          
--            INNER JOIN [dbo].[ApprovalHierarchies] ah on hl.Id = ah.NodeId
--    	    LEFT JOIN AspNetUserRoles anur ON anur.RoleId = ah.EntityId and ah.EntityType = 1
--    	    INNER JOIN AspNetUsers anu ON anu.Id = (CASE WHEN ah.EntityType = 2 THEN ah.EntityId 
--    											         WHEN ah.EntityType = 1 THEN anur.UserId ELSE null END)
--        WHERE anu.Id = ISNULL(@UserId, anu.Id)
--            AND (ah.ReferenceId IS NULL OR ah.ReferenceId = ISNULL(@ReferenceId, ah.ReferenceId))
--        ORDER BY NodeLevel DESC;

        WITH HierarchyLevels AS (
            SELECT ah.*, hn.Name AS NodeName, hn.ParentId, 1 AS NodeLevel
            FROM HierarchyNodes hn
            INNER JOIN ApprovalHierarchies ah ON hn.Id = ah.NodeId
            WHERE ah.Id = @RelativeApprovalHierarchyId
    
            UNION ALL
    
            SELECT ah2.*, hn2.Name AS NodeName, hn2.ParentId, hl2.NodeLevel + 1
            FROM HierarchyNodes hn2
            INNER JOIN ApprovalHierarchies ah2 ON hn2.Id = ah2.NodeId
            INNER JOIN HierarchyLevels hl2 ON hn2.Id = hl2.ParentId
        )
        SELECT hl.Id, hl.NodeId, hl.ReferenceId, hl.EntityType, hl.EntityId, hl.CreatedBy, hl.CreatedDate, hl.ModifiedBy, 
          hl.ModifiedDate, hl.IsActive, hl.OrganizationId, hl.NodeName, hl.ParentId ParentNodeId, hl.NodeLevel, anu.Id UserId, anu.UserName
        FROM HierarchyLevels hl          
            CROSS APPLY dbo.fn_ResolveUsersFromType(hl.EntityType, hl.EntityId) ru
    	      INNER JOIN AspNetUsers anu ON anu.Id = ru.UserId
        WHERE anu.Id = ISNULL(@UserId, anu.Id)
            AND (hl.ReferenceId IS NULL OR hl.ReferenceId = ISNULL(@ReferenceId, hl.ReferenceId))
        ORDER BY NodeLevel DESC;
    END
END


GO