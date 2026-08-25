using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Application.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountHeadTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SequenceId = table.Column<int>(type: "int", nullable: true),
                    AccountHeadTypeName = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountHeadTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AppFeatures",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppFeatures", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AppModules",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ModuleType = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    Path = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    ParentModuleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsMenuItem = table.Column<bool>(type: "bit", nullable: false),
                    Icon = table.Column<string>(
                        type: "nvarchar(40)",
                        maxLength: 40,
                        nullable: true
                    ),
                    IconType = table.Column<string>(
                        type: "nvarchar(40)",
                        maxLength: 40,
                        nullable: true
                    ),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppModules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppModules_AppModules_ParentModuleId",
                        column: x => x.ParentModuleId,
                        principalTable: "AppModules",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ApprovalHierarchyUsersView",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NodeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NodeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityType = table.Column<short>(type: "smallint", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentNodeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NodeLevel = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalHierarchyUsersView", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "BlobFiles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Directory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileStream = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StorageType = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlobFiles", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "EntitySubscriptionSettings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubscriberId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubscriberType = table.Column<int>(type: "int", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityType = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntitySubscriptionSettings", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "FileUploads",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityType = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileStream = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileUploads", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "FinancialYears",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SequenceId = table.Column<int>(type: "int", nullable: false),
                    FinancialYearName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialYears", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "GlobalIDs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ObjectId = table.Column<string>(type: "varchar(50)", nullable: true),
                    ItemId = table.Column<string>(type: "varchar(50)", nullable: true),
                    IdForYear = table.Column<int>(type: "int", nullable: true),
                    IdForMonth = table.Column<int>(type: "int", nullable: true),
                    IdForDate = table.Column<int>(type: "int", nullable: true),
                    CurrentId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalIDs", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "IdGenSchemes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ModuleID = table.Column<string>(type: "varchar(50)", nullable: false),
                    ObjectID = table.Column<string>(type: "varchar(50)", nullable: true),
                    ItemID = table.Column<string>(type: "varchar(50)", nullable: true),
                    Prefix = table.Column<string>(type: "varchar(20)", nullable: true),
                    Separator = table.Column<string>(type: "varchar(2)", nullable: true),
                    InheritedObject = table.Column<string>(type: "varchar(50)", nullable: true),
                    InheritedProperty = table.Column<string>(type: "varchar(50)", nullable: true),
                    InitializePeriod = table.Column<string>(type: "varchar(50)", nullable: false),
                    Postfix = table.Column<string>(type: "varchar(20)", nullable: true),
                    SerialFormat = table.Column<string>(type: "varchar(20)", nullable: true),
                    NotGenSerialNo = table.Column<bool>(type: "bit", nullable: false),
                    DateFormat = table.Column<string>(type: "varchar(20)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdGenSchemes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Organizations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizations", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "OrganizationUsageStatistics",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldCount = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationUsageStatistics", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Jwt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AccountSubHeadTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccountHeadTypeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountSubHeadTypeName = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountSubHeadTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountSubHeadTypes_AccountHeadTypes_AccountHeadTypeId",
                        column: x => x.AccountHeadTypeId,
                        principalTable: "AccountHeadTypes",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "FeatureEndpointMaps",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeatureId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Controller = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResourcePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureEndpointMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatureEndpointMaps_AppFeatures_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "AppFeatures",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "FeatureModuleMaps",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeatureId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ModuleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureModuleMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatureModuleMaps_AppFeatures_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "AppFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_FeatureModuleMaps_AppModules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "AppModules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ActionGroup",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    EntityType = table.Column<short>(type: "SMALLINT", nullable: false),
                    Entities = table.Column<string>(
                        type: "nvarchar(400)",
                        maxLength: 400,
                        nullable: false
                    ),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActionGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActionGroup_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Adjustments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SequenceId = table.Column<int>(type: "int", nullable: false),
                    AdjustmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Adjustments_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    NormalizedName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoles_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Dashboards",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    YearMonth = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dashboards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dashboards_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Deposits",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SequenceId = table.Column<int>(type: "int", nullable: false),
                    DepositDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepositType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deposits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Deposits_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "HierarchyNodes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    HierarchyGroup = table.Column<short>(type: "smallint", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HierarchyNodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HierarchyNodes_HierarchyNodes_ParentId",
                        column: x => x.ParentId,
                        principalTable: "HierarchyNodes",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_HierarchyNodes_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameBangla = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeMobileNumber = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    NomineeAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipWithNominee = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassportNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TIN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrganizationFeatureMaps",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FeatureId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationFeatureMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationFeatureMaps_AppFeatures_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "AppFeatures",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_OrganizationFeatureMaps_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrganizationPaymentRules",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ScheduleType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    NumberOfDaysToPay = table.Column<int>(type: "int", nullable: false),
                    PenaltyAmount = table.Column<int>(type: "int", nullable: false),
                    PenaltyRecurrence = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationPaymentRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationPaymentRules_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrganizationSettings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ScheduleGenerationMode = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationSettings_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkFlow",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    ModuleId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubModuleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkFlow_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkFlowStatus",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    ModuleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubModuleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlowStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkFlowStatus_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkFlowTransactions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ModuleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubModuleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkFlowId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkFlowStepId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkFlowActionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkFlowStatusId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssignDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActorType = table.Column<short>(type: "smallint", nullable: false),
                    ActorTypeId = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WorkFlowTranStatus = table.Column<short>(type: "smallint", nullable: false),
                    CycleNo = table.Column<short>(type: "smallint", nullable: false),
                    WorkFlowEventId = table.Column<int>(type: "int", nullable: true),
                    SpecialInstruction = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    RejectReason = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    Remarks = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlowTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkFlowTransactions_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "TransactionHeads",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SequenceId = table.Column<int>(type: "int", nullable: true),
                    AccountHeadTypeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountSubHeadTypeId = table.Column<string>(
                        type: "nvarchar(450)",
                        nullable: true
                    ),
                    TransactionHeadName = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionHeads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionHeads_AccountHeadTypes_AccountHeadTypeId",
                        column: x => x.AccountHeadTypeId,
                        principalTable: "AccountHeadTypes",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_TransactionHeads_AccountSubHeadTypes_AccountSubHeadTypeId",
                        column: x => x.AccountSubHeadTypeId,
                        principalTable: "AccountSubHeadTypes",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "FeatureRoleMaps",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FeatureId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureRoleMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatureRoleMaps_AppFeatures_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "AppFeatures",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_FeatureRoleMaps_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "DashboardDetails",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DashboardId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DashboardDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DashboardDetails_Dashboards_DashboardId",
                        column: x => x.DashboardId,
                        principalTable: "Dashboards",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ApprovalHierarchies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NodeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReferenceId = table.Column<string>(type: "NVARCHAR(256)", nullable: true),
                    EntityType = table.Column<short>(type: "SMALLINT", nullable: false),
                    EntityId = table.Column<string>(type: "NVARCHAR(256)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalHierarchies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalHierarchies_HierarchyNodes_NodeId",
                        column: x => x.NodeId,
                        principalTable: "HierarchyNodes",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_ApprovalHierarchies_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Accounts_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UserName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    NormalizedUserName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    Email = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    NormalizedEmail = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(
                        type: "datetimeoffset",
                        nullable: true
                    ),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkFlowSteps",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkFlowId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    StepNo = table.Column<int>(type: "int", nullable: false),
                    ActorType = table.Column<short>(type: "smallint", nullable: false),
                    ActorTypeId = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    ActionPendingToType = table.Column<short>(type: "smallint", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlowSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkFlowSteps_WorkFlow_WorkFlowId",
                        column: x => x.WorkFlowId,
                        principalTable: "WorkFlow",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AdjustmentItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AdjustmentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdjustmentItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdjustmentItems_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_AdjustmentItems_Adjustments_AdjustmentId",
                        column: x => x.AdjustmentId,
                        principalTable: "Adjustments",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_AdjustmentItems_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "DepositItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DepositId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositItems_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_DepositItems_Deposits_DepositId",
                        column: x => x.DepositId,
                        principalTable: "Deposits",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_DepositItems_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PaymentSchedules",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PaymentMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ScheduleType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastPaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentScheduleStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserLogins",
                        x => new { x.LoginProvider, x.ProviderKey }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserTokens",
                        x => new
                        {
                            x.UserId,
                            x.LoginProvider,
                            x.Name,
                        }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkFlowActions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkFlowStepId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    WorkFlowId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    PreCondition = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    PreStatusId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PostCondition = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    PostStatusId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TranDirection = table.Column<short>(type: "smallint", nullable: false),
                    ReturnToType = table.Column<short>(type: "smallint", nullable: true),
                    ConfirmationMessage = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    SuccessMessage = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlowActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkFlowActions_WorkFlowStatus_PostStatusId",
                        column: x => x.PostStatusId,
                        principalTable: "WorkFlowStatus",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_WorkFlowActions_WorkFlowStatus_PreStatusId",
                        column: x => x.PreStatusId,
                        principalTable: "WorkFlowStatus",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_WorkFlowActions_WorkFlowSteps_WorkFlowStepId",
                        column: x => x.WorkFlowStepId,
                        principalTable: "WorkFlowSteps",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PaymentTransactions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionHeadId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentScheduleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SequenceNumber = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    TranSide = table.Column<int>(type: "int", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_PaymentSchedules_PaymentScheduleId",
                        column: x => x.PaymentScheduleId,
                        principalTable: "PaymentSchedules",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_TransactionHeads_TransactionHeadId",
                        column: x => x.TransactionHeadId,
                        principalTable: "TransactionHeads",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.InsertData(
                table: "AccountHeadTypes",
                columns: new[]
                {
                    "Id",
                    "AccountHeadTypeName",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "SequenceId",
                },
                values: new object[,]
                {
                    {
                        "0786511b-2032-4082-959d-1e11d9f240f6",
                        "Expenditure",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4354
                        ),
                        true,
                        null,
                        null,
                        4,
                    },
                    {
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "Asset",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4346
                        ),
                        true,
                        null,
                        null,
                        1,
                    },
                    {
                        "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                        "Liability",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4353
                        ),
                        true,
                        null,
                        null,
                        3,
                    },
                    {
                        "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                        "Income",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4351
                        ),
                        true,
                        null,
                        null,
                        2,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "ActionGroup",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "Entities",
                    "EntityType",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "Name",
                    "OrganizationId",
                },
                values: new object[,]
                {
                    {
                        "e1f3b1a4-2f4e-4d2b-8c8e-3f4d5a6b7c8d",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "e33e6fa1-0323-46ae-869a-105bd1753359,5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                        (short)2,
                        true,
                        null,
                        null,
                        "User Role group",
                        null,
                    },
                    {
                        "f8e7d6c5-b4a3-2b1c-0d9e-8f7a6b5c4d3e",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43,1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                        (short)2,
                        true,
                        null,
                        null,
                        "Admin Role group",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AppFeatures",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { "Accounts.AccountHead", "Accounts.AccountHead" },
                    { "Accounts.AccountHead/Add", "Accounts.AccountHead/Add" },
                    { "Accounts.AccountHead/Delete", "Accounts.AccountHead/Delete" },
                    { "Accounts.AccountHead/Edit", "Accounts.AccountHead/Edit" },
                    { "Accounts.AccountSubHead", "Accounts.AccountSubHead" },
                    { "Accounts.AccountSubHead/Add", "Accounts.AccountSubHead/Add" },
                    { "Accounts.AccountSubHead/Delete", "Accounts.AccountSubHead/Delete" },
                    { "Accounts.AccountSubHead/Edit", "Accounts.AccountSubHead/Edit" },
                    { "Accounts.CreditVoucher", "Accounts.CreditVoucher" },
                    { "Accounts.CreditVoucher/Add", "Accounts.CreditVoucher/Add" },
                    { "Accounts.CreditVoucher/Delete", "Accounts.CreditVoucher/Delete" },
                    { "Accounts.CreditVoucher/Edit", "Accounts.CreditVoucher/Edit" },
                    { "Accounts.DebitVoucher", "Accounts.DebitVoucher" },
                    { "Accounts.DebitVoucher/Add", "Accounts.DebitVoucher/Add" },
                    { "Accounts.DebitVoucher/Delete", "Accounts.DebitVoucher/Delete" },
                    { "Accounts.DebitVoucher/Edit", "Accounts.DebitVoucher/Edit" },
                    { "Accounts.FeeParticulars", "Accounts.FeeParticulars" },
                    { "Accounts.FeeParticulars/Add", "Accounts.FeeParticulars/Add" },
                    { "Accounts.FeeParticulars/Delete", "Accounts.FeeParticulars/Delete" },
                    { "Accounts.FeeParticulars/Edit", "Accounts.FeeParticulars/Edit" },
                    { "Accounts.FeesBook", "Accounts.FeesBook" },
                    { "Accounts.FeesBook/Add", "Accounts.FeesBook/Add" },
                    { "Accounts.FeesBook/Delete", "Accounts.FeesBook/Delete" },
                    { "Accounts.FeesBook/Edit", "Accounts.FeesBook/Edit" },
                    { "Accounts.FinancialYear", "Accounts.FinancialYear" },
                    { "Accounts.FinancialYear/Add", "Accounts.FinancialYear/Add" },
                    { "Accounts.FinancialYear/Delete", "Accounts.FinancialYear/Delete" },
                    { "Accounts.FinancialYear/Edit", "Accounts.FinancialYear/Edit" },
                    { "Accounts.JournalVoucher", "Accounts.JournalVoucher" },
                    { "Accounts.JournalVoucher/Add", "Accounts.JournalVoucher/Add" },
                    { "Accounts.JournalVoucher/Delete", "Accounts.JournalVoucher/Delete" },
                    { "Accounts.JournalVoucher/Edit", "Accounts.JournalVoucher/Edit" },
                    { "Accounts.MenuGroup", "Accounts.MenuGroup" },
                    { "Accounts.TransactionHead", "Accounts.TransactionHead" },
                    { "Accounts.TransactionHead/Add", "Accounts.TransactionHead/Add" },
                    { "Accounts.TransactionHead/Delete", "Accounts.TransactionHead/Delete" },
                    { "Accounts.TransactionHead/Edit", "Accounts.TransactionHead/Edit" },
                    { "Accounts.Voucher.MenuGroup", "Accounts.Voucher.MenuGroup" },
                    { "Dashboard", "Dashboard" },
                    { "Dashboard.MenuGroup", "Dashboard.MenuGroup" },
                    { "Registration.Account", "Registration.Account" },
                    { "Registration.Account/Add", "Registration.Account/Add" },
                    { "Registration.Account/Delete", "Registration.Account/Delete" },
                    { "Registration.Account/Edit", "Registration.Account/Edit" },
                    { "Registration.Member", "Registration.Member" },
                    { "Registration.Member/Add", "Registration.Member/Add" },
                    { "Registration.Member/Delete", "Registration.Member/Delete" },
                    { "Registration.Member/Edit", "Registration.Member/Edit" },
                    { "Registration.MenuGroup", "Registration.MenuGroup" },
                    { "Transactions.Adjustment", "Transactions.Adjustment" },
                    { "Transactions.Adjustment/Add", "Transactions.Adjustment/Add" },
                    { "Transactions.Adjustment/Delete", "Transactions.Adjustment/Delete" },
                    { "Transactions.Adjustment/Edit", "Transactions.Adjustment/Edit" },
                    { "Transactions.Deposit", "Transactions.Deposit" },
                    { "Transactions.Deposit/Add", "Transactions.Deposit/Add" },
                    { "Transactions.Deposit/Delete", "Transactions.Deposit/Delete" },
                    { "Transactions.Deposit/Edit", "Transactions.Deposit/Edit" },
                    { "Transactions.MenuGroup", "Transactions.MenuGroup" },
                    { "Transactions.PaymentSchedule", "Transactions.PaymentSchedule" },
                    { "UserManagement.MenuGroup", "UserManagement.MenuGroup" },
                    { "UserManagement.Organization", "UserManagement.Organization" },
                    { "UserManagement.Organization/Add", "UserManagement.Organization/Add" },
                    { "UserManagement.Organization/Delete", "UserManagement.Organization/Delete" },
                    { "UserManagement.Organization/Edit", "UserManagement.Organization/Edit" },
                    { "UserManagement.OrganizationSetting", "UserManagement.OrganizationSetting" },
                    {
                        "UserManagement.OrganizationSetting/Add",
                        "UserManagement.OrganizationSetting/Add",
                    },
                    { "UserManagement.Role", "UserManagement.Role" },
                    { "UserManagement.Role/Add", "UserManagement.Role/Add" },
                    { "UserManagement.Role/Delete", "UserManagement.Role/Delete" },
                    { "UserManagement.Role/Edit", "UserManagement.Role/Edit" },
                    { "UserManagement.User", "UserManagement.User" },
                    { "UserManagement.User/Add", "UserManagement.User/Add" },
                    { "UserManagement.User/Delete", "UserManagement.User/Delete" },
                    { "UserManagement.User/Edit", "UserManagement.User/Edit" },
                }
            );

            migrationBuilder.InsertData(
                table: "AppModules",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "Icon",
                    "IconType",
                    "IsActive",
                    "IsMenuItem",
                    "ModifiedBy",
                    "ModifiedDate",
                    "ModuleType",
                    "Order",
                    "ParentModuleId",
                    "Path",
                    "Title",
                },
                values: new object[,]
                {
                    {
                        "Accounts.MenuGroup",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1679
                        ),
                        "account_balance",
                        "material-icons-two-tone",
                        true,
                        true,
                        null,
                        null,
                        0,
                        (short)9,
                        null,
                        "",
                        "Accounting",
                    },
                    {
                        "Dashboard.MenuGroup",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1478
                        ),
                        "home",
                        "material-icons-two-tone",
                        true,
                        true,
                        null,
                        null,
                        0,
                        (short)1,
                        null,
                        "",
                        "Dashboard",
                    },
                    {
                        "Registration.MenuGroup",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1587
                        ),
                        "person_add",
                        "material-icons-two-tone",
                        true,
                        true,
                        null,
                        null,
                        0,
                        (short)7,
                        null,
                        "",
                        "Registration",
                    },
                    {
                        "Transactions.MenuGroup",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1630
                        ),
                        "account_balance",
                        "material-icons-two-tone",
                        true,
                        true,
                        null,
                        null,
                        0,
                        (short)8,
                        null,
                        "",
                        "Transaction",
                    },
                    {
                        "UserManagement.MenuGroup",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1510
                        ),
                        "account_circle",
                        "material-icons-two-tone",
                        true,
                        true,
                        null,
                        null,
                        0,
                        (short)2,
                        null,
                        "",
                        "User Management",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "EntitySubscriptionSettings",
                columns: new[] { "Id", "EntityId", "EntityType", "SubscriberId", "SubscriberType" },
                values: new object[]
                {
                    "1807c20b-5b16-400b-902b-4121ec73286f",
                    "84d9de27-8127-422f-8eef-40630b304681",
                    4,
                    "c7c72adf-e0e7-4e8b-9d05-86674ad81584",
                    3,
                }
            );

            migrationBuilder.InsertData(
                table: "FinancialYears",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "EndDate",
                    "FinancialYearName",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "SequenceId",
                    "StartDate",
                },
                values: new object[]
                {
                    "4aaf9c77-a9fd-497f-b10f-4550c46399b7",
                    "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                    new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(4183),
                    new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    "2024-2025",
                    true,
                    null,
                    null,
                    1,
                    new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                }
            );

            migrationBuilder.InsertData(
                table: "HierarchyNodes",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "HierarchyGroup",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "Name",
                    "OrganizationId",
                    "ParentId",
                },
                values: new object[]
                {
                    "Admin",
                    "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                    new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                    (short)1,
                    true,
                    null,
                    null,
                    "Admin",
                    null,
                    null,
                }
            );

            migrationBuilder.InsertData(
                table: "IdGenSchemes",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "DateFormat",
                    "InheritedObject",
                    "InheritedProperty",
                    "InitializePeriod",
                    "IsActive",
                    "ItemID",
                    "ModifiedBy",
                    "ModifiedDate",
                    "ModuleID",
                    "NotGenSerialNo",
                    "ObjectID",
                    "Postfix",
                    "Prefix",
                    "Separator",
                    "SerialFormat",
                },
                values: new object[,]
                {
                    {
                        "ba41f06c-3df3-4c8c-b319-78a094213632",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1407
                        ),
                        null,
                        null,
                        null,
                        "Never",
                        true,
                        "AccountNo",
                        null,
                        null,
                        "Registration_Account",
                        false,
                        "Registration_Account",
                        null,
                        "ACC",
                        "-",
                        "000",
                    },
                    {
                        "d091e54d-b4ad-4ded-adb7-9400f1a89333",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1399
                        ),
                        null,
                        null,
                        null,
                        "Never",
                        true,
                        "MemberCode",
                        null,
                        null,
                        "Registration_Member",
                        false,
                        "Registration_Member",
                        null,
                        "EMP",
                        "-",
                        "000",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "Organizations",
                columns: new[]
                {
                    "Id",
                    "Address",
                    "Avatar",
                    "CreatedBy",
                    "CreatedDate",
                    "EffectiveDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "Name",
                },
                values: new object[,]
                {
                    {
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        "Rayer bag, Dhaka-1200",
                        "",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Friend zone cooperative fund",
                    },
                    {
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                        "Mithapukur, Rangpur",
                        "",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Insaf (Rangpur)",
                    },
                    {
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                        "Rangpur",
                        "",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Dream city project",
                    },
                    {
                        "super-organization",
                        "Dhaka-1200",
                        "",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Super organization",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "WorkFlow",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "ModuleId",
                    "Name",
                    "OrganizationId",
                    "SubModuleId",
                },
                values: new object[,]
                {
                    {
                        "1",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Transactions.Deposit",
                        "Deposit approval path",
                        null,
                        null,
                    },
                    {
                        "2",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Transactions.Adjustment",
                        "Adjustment approval path",
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AccountSubHeadTypes",
                columns: new[]
                {
                    "Id",
                    "AccountHeadTypeId",
                    "AccountSubHeadTypeName",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                },
                values: new object[,]
                {
                    {
                        "0f67a713-44ab-44bc-8ffc-46c6c5351e85",
                        "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                        "Customer Deposit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4442
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "0ffb7118-c11f-4e7d-bc4d-b218b73bbfae",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "Current Asset",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4396
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "47dd523d-8475-4fdd-b144-075a9bac6f31",
                        "0786511b-2032-4082-959d-1e11d9f240f6",
                        "Cost of goods sold",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4444
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "6aaf5ab6-80ca-4e3a-9650-3ce7f7cab17b",
                        "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                        "Penalty Income",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4435
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "973631c2-638f-493c-9d19-ddb829d908e1",
                        "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                        "Non-current liabilities",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4441
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "b74edf09-f843-4b3f-85eb-d5f7085dc68c",
                        "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                        "Non Operating Income",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4401
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "bdaad283-c388-45af-95ca-60606a4c19c0",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "Fixed Asset",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4393
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "de7a3281-7288-4100-aa64-3f1caa03e9d4",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "Cash & Bank Balance",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4447
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "e502d7dc-ed1f-43a8-bcf6-ad55d0605dd4",
                        "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                        "Revenue",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4397
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "e8313ac9-5f15-412c-8117-64f14cdd7bf1",
                        "0786511b-2032-4082-959d-1e11d9f240f6",
                        "Operating Cost/Expenses",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4446
                        ),
                        true,
                        null,
                        null,
                    },
                    {
                        "f5b4a023-73a3-4b19-9528-cfb714b71825",
                        "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                        "Current Liabilities",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4439
                        ),
                        true,
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AppModules",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "Icon",
                    "IconType",
                    "IsActive",
                    "IsMenuItem",
                    "ModifiedBy",
                    "ModifiedDate",
                    "ModuleType",
                    "Order",
                    "ParentModuleId",
                    "Path",
                    "Title",
                },
                values: new object[,]
                {
                    {
                        "Accounts.AccountHead",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1704
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        6,
                        (short)4,
                        "Accounts.MenuGroup",
                        "/accounting/accounts-head-type/list",
                        "Accounts Head",
                    },
                    {
                        "Accounts.AccountHead/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1710
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        6,
                        (short)5,
                        "Accounts.MenuGroup",
                        "/accounting/accounts-head-type/add",
                        "Add Accounts Head",
                    },
                    {
                        "Accounts.AccountHead/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1752
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        6,
                        (short)6,
                        "Accounts.MenuGroup",
                        "/accounting/accounts-head-type/edit",
                        "Edit Accounts Head",
                    },
                    {
                        "Accounts.AccountSubHead",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1759
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        7,
                        (short)7,
                        "Accounts.MenuGroup",
                        "/accounting/accounts-sub-head-type/list",
                        "Accounts Sub Head",
                    },
                    {
                        "Accounts.AccountSubHead/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1766
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        7,
                        (short)8,
                        "Accounts.MenuGroup",
                        "/accounting/accounts-sub-head-type/add",
                        "Add Accounts Sub Head",
                    },
                    {
                        "Accounts.AccountSubHead/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1772
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        7,
                        (short)9,
                        "Accounts.MenuGroup",
                        "/accounting/accounts-sub-head-type/edit",
                        "Edit Accounts Sub Head",
                    },
                    {
                        "Accounts.FinancialYear",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1685
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        5,
                        (short)1,
                        "Accounts.MenuGroup",
                        "/accounting/financial-year/list",
                        "Financial Year",
                    },
                    {
                        "Accounts.FinancialYear/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1691
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        5,
                        (short)2,
                        "Accounts.MenuGroup",
                        "/accounting/financial-year/add",
                        "Add Financial Year",
                    },
                    {
                        "Accounts.FinancialYear/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1698
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        5,
                        (short)3,
                        "Accounts.MenuGroup",
                        "/accounting/financial-year/edit",
                        "Edit Financial Year",
                    },
                    {
                        "Accounts.TransactionHead",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1778
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        11,
                        (short)10,
                        "Accounts.MenuGroup",
                        "/accounting/transaction-head/list",
                        "Transaction Head",
                    },
                    {
                        "Accounts.TransactionHead/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1784
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        11,
                        (short)11,
                        "Accounts.MenuGroup",
                        "/accounting/transaction-head/add",
                        "Add Transaction Head",
                    },
                    {
                        "Accounts.TransactionHead/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1790
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        11,
                        (short)12,
                        "Accounts.MenuGroup",
                        "/accounting/transaction-head/edit",
                        "Edit Transaction Head",
                    },
                    {
                        "Accounts.Voucher.MenuGroup",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1796
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        0,
                        (short)1,
                        "Accounts.MenuGroup",
                        "/",
                        "Vouchers",
                    },
                    {
                        "Dashboard",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1502
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        1,
                        (short)1,
                        "Dashboard.MenuGroup",
                        "/dashboard",
                        "Admin",
                    },
                    {
                        "Registration.Account",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1612
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        4,
                        (short)4,
                        "Registration.MenuGroup",
                        "/registration/account/list",
                        "Account",
                    },
                    {
                        "Registration.Account/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1618
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        4,
                        (short)5,
                        "Registration.MenuGroup",
                        "/registration/account/add",
                        "Add account",
                    },
                    {
                        "Registration.Account/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1624
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        4,
                        (short)6,
                        "Registration.MenuGroup",
                        "/registration/account/edit",
                        "Edit account",
                    },
                    {
                        "Registration.Member",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1593
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        3,
                        (short)1,
                        "Registration.MenuGroup",
                        "/registration/member/list",
                        "Members",
                    },
                    {
                        "Registration.Member/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1599
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        3,
                        (short)2,
                        "Registration.MenuGroup",
                        "/registration/member/add",
                        "Add member",
                    },
                    {
                        "Registration.Member/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1606
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        3,
                        (short)3,
                        "Registration.MenuGroup",
                        "/registration/member/edit",
                        "Edit member",
                    },
                    {
                        "Transactions.Adjustment",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1661
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        14,
                        (short)3,
                        "Transactions.MenuGroup",
                        "/transaction/adjustment/list",
                        "Adjustment",
                    },
                    {
                        "Transactions.Adjustment/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1666
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        14,
                        (short)3,
                        "Transactions.MenuGroup",
                        "/transaction/adjustment/add",
                        "Add Adjustment",
                    },
                    {
                        "Transactions.Adjustment/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1673
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        14,
                        (short)3,
                        "Transactions.MenuGroup",
                        "/transaction/adjustment/edit",
                        "Edit Adjustment",
                    },
                    {
                        "Transactions.Deposit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1643
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        13,
                        (short)2,
                        "Transactions.MenuGroup",
                        "/transaction/deposit/list",
                        "Deposit",
                    },
                    {
                        "Transactions.Deposit/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1649
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        13,
                        (short)2,
                        "Transactions.MenuGroup",
                        "/transaction/deposit/add",
                        "Add Deposit",
                    },
                    {
                        "Transactions.Deposit/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1655
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        13,
                        (short)2,
                        "Transactions.MenuGroup",
                        "/transaction/deposit/edit",
                        "Edit Deposit",
                    },
                    {
                        "Transactions.PaymentSchedule",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1636
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        12,
                        (short)1,
                        "Transactions.MenuGroup",
                        "/transaction/payment-schedule/list",
                        "Payment schedules",
                    },
                    {
                        "UserManagement.Organization",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1517
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        2,
                        (short)1,
                        "UserManagement.MenuGroup",
                        "/uam/organization",
                        "Organization",
                    },
                    {
                        "UserManagement.Organization/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1523
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)1,
                        "UserManagement.MenuGroup",
                        "/uam/organization/add",
                        "",
                    },
                    {
                        "UserManagement.Organization/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1538
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)1,
                        "UserManagement.MenuGroup",
                        "/uam/organization/edit",
                        "",
                    },
                    {
                        "UserManagement.OrganizationSetting",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1544
                        ),
                        null,
                        "",
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)2,
                        "UserManagement.MenuGroup",
                        "/uam/organization-setting",
                        "Organization settings",
                    },
                    {
                        "UserManagement.Role",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1551
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        2,
                        (short)3,
                        "UserManagement.MenuGroup",
                        "/uam/role",
                        "Role",
                    },
                    {
                        "UserManagement.Role/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1557
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)3,
                        "UserManagement.MenuGroup",
                        "/uam/role/add",
                        "",
                    },
                    {
                        "UserManagement.Role/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1563
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)3,
                        "UserManagement.MenuGroup",
                        "/uam/role/edit",
                        "",
                    },
                    {
                        "UserManagement.User",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1569
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        2,
                        (short)4,
                        "UserManagement.MenuGroup",
                        "/uam/user",
                        "User",
                    },
                    {
                        "UserManagement.User/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1575
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)4,
                        "UserManagement.MenuGroup",
                        "/uam/user/add",
                        "",
                    },
                    {
                        "UserManagement.User/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1581
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        2,
                        (short)4,
                        "UserManagement.MenuGroup",
                        "/uam/user/edit",
                        "",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "ApprovalHierarchies",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "EntityId",
                    "EntityType",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "NodeId",
                    "OrganizationId",
                    "ReferenceId",
                },
                values: new object[,]
                {
                    {
                        "136ea835-32c7-4ebc-a470-ffd5a17e4f59",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                        (short)2,
                        true,
                        null,
                        null,
                        "Admin",
                        null,
                        null,
                    },
                    {
                        "a4b72655-632a-40a1-be08-5d58d7410e8c",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                        (short)2,
                        true,
                        null,
                        null,
                        "Admin",
                        null,
                        null,
                    },
                    {
                        "c879227d-287a-48db-a720-60121fabd1e3",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                        (short)2,
                        true,
                        null,
                        null,
                        "Admin",
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[]
                {
                    "Id",
                    "ConcurrencyStamp",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "Name",
                    "NormalizedName",
                    "OrganizationId",
                },
                values: new object[,]
                {
                    {
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Admin",
                        "ADMIN_A29CA5B6-EE86-477B-A684-49992B7F8410",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Admin",
                        "ADMIN_15AF6262-6C61-458D-BF97-1FDC126929A8",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "User",
                        "USER_7887F7F5-CDBF-475F-B316-8A9664783959",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "User",
                        "USER_15AF6262-6C61-458D-BF97-1FDC126929A8",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Admin",
                        "ADMIN_7887F7F5-CDBF-475F-B316-8A9664783959",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "User",
                        "USER_A29CA5B6-EE86-477B-A684-49992B7F8410",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "super_admin",
                        null,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        "Super Admin",
                        "SUPER ADMIN",
                        "super-organization",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[]
                {
                    "Id",
                    "AccessFailedCount",
                    "ConcurrencyStamp",
                    "CreatedBy",
                    "CreatedDate",
                    "DisplayName",
                    "Email",
                    "EmailConfirmed",
                    "FirstName",
                    "IsActive",
                    "LastName",
                    "LockoutEnabled",
                    "LockoutEnd",
                    "MemberId",
                    "ModifiedBy",
                    "ModifiedDate",
                    "NormalizedEmail",
                    "NormalizedUserName",
                    "OrganizationId",
                    "PasswordHash",
                    "PhoneNumber",
                    "PhoneNumberConfirmed",
                    "ProfileImageUrl",
                    "SecurityStamp",
                    "TwoFactorEnabled",
                    "UserName",
                    "UserType",
                },
                values: new object[,]
                {
                    {
                        "149fa584-2075-48a5-9b00-e608773d0cf7",
                        0,
                        "a46f6307-41ed-44b8-ad56-82a5bed44561",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Admin DC",
                        "admin-dc@gmail.com",
                        true,
                        "Admin",
                        true,
                        "DC",
                        false,
                        null,
                        null,
                        null,
                        null,
                        "ADMIN-DC@GMAIL.COM",
                        "ADMIN-DC",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                        "AQAAAAIAAYagAAAAEOOhNZrEpAvibANAWJ2mjpwur1vSyS7wwmZYxTS7LEBRxi5g6eQl3WGE2qlNOaiKbQ==",
                        "01775641416",
                        true,
                        null,
                        null,
                        false,
                        "admin-dc",
                        1,
                    },
                    {
                        "7c62852f-659a-409d-a715-2be118e153c4",
                        0,
                        "30edd603-a9f3-45e5-a9d0-fa90248d529d",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "User INS",
                        "user-ins@gmail.com",
                        true,
                        "User",
                        true,
                        "INS",
                        false,
                        null,
                        null,
                        null,
                        null,
                        "USER-INS@GMAIL.COM",
                        "USER-INS",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                        "AQAAAAIAAYagAAAAEOjimlk3QSyk8/l5zB/iMtg8XJCAq3wQh1hh0krXJc2o/B+jkTMYn3h5ODFshxBPtQ==",
                        "01775641416",
                        true,
                        null,
                        null,
                        false,
                        "user-ins",
                        0,
                    },
                    {
                        "9cc30b17-8454-4afd-9dc3-c0b2885df895",
                        0,
                        "347b7299-2f44-4790-82ac-b676c05add0f",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Admin INS",
                        "admin-ins@gmail.com",
                        true,
                        "Admin",
                        true,
                        "INS",
                        false,
                        null,
                        null,
                        null,
                        null,
                        "ADMIN-INS@GMAIL.COM",
                        "ADMIN-INS",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                        "AQAAAAIAAYagAAAAEEFTGDRU5Y5ZDnVaS6atdbKpIb75jabKwK1aXroURFXQbPhp/29dd0FmYyckY1HsxQ==",
                        "01775641416",
                        true,
                        null,
                        null,
                        false,
                        "admin-ins",
                        1,
                    },
                    {
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        0,
                        "7325bdfd-7c96-418b-8b77-ffee94cdc2e0",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Super Admin",
                        "super.admin@gmail.com",
                        true,
                        "Super",
                        true,
                        "Admin",
                        false,
                        null,
                        null,
                        null,
                        null,
                        "SUPER_ADMIN@GMAIL.COM",
                        "SUPER.ADMIN",
                        "super-organization",
                        "AQAAAAIAAYagAAAAEDKkzpOQaNLb0uHjd+/LHwaeKIvXlw4NktPHYF18JLXukULbifVB3awPebBsffiiYQ==",
                        "01770037300",
                        true,
                        null,
                        null,
                        false,
                        "super.admin",
                        2,
                    },
                    {
                        "b9095060-2867-49f9-ae58-e868a7843603",
                        0,
                        "84c5619c-25fc-4e68-8719-650bc44901ad",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Admin FZ",
                        "admin-fz@gmail.com",
                        true,
                        "Admin",
                        true,
                        "FZ",
                        false,
                        null,
                        null,
                        null,
                        null,
                        "ADMIN-FZ@GMAIL.COM",
                        "ADMIN-FZ",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        "AQAAAAIAAYagAAAAEBt8KOLtTsSsrdywEHRj+KEPqvNvLiHDtXfBOh49KjuRsBgj/NIU0ibbnCQfzJM7hw==",
                        "01775641416",
                        true,
                        null,
                        null,
                        false,
                        "admin-fz",
                        1,
                    },
                    {
                        "ed4c47ac-fbc0-4eb6-a110-79e3d2785159",
                        0,
                        "c4d6c60c-2d52-41e6-ae6f-dc6b54f861a9",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "User DC",
                        "user-dc@gmail.com",
                        true,
                        "User",
                        true,
                        "DC",
                        false,
                        null,
                        null,
                        null,
                        null,
                        "USER-DC@GMAIL.COM",
                        "USER-DC",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                        "AQAAAAIAAYagAAAAEJPNo9+ZDBJDaQ+wD2E7rngSb4qpUw81+ml3npWm2yElyXIBLuT2bV0SsWVHdcYV2g==",
                        "01775641416",
                        true,
                        null,
                        null,
                        false,
                        "user-dc",
                        0,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "FeatureEndpointMaps",
                columns: new[] { "Id", "Action", "Controller", "FeatureId", "ResourcePath" },
                values: new object[]
                {
                    "de3c84aa-3cbc-4803-bc35-43b758cadfcf",
                    "get",
                    "Dashboard",
                    "Dashboard",
                    "dashboard/get",
                }
            );

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    {
                        "3753d4c9-8dc4-4b6b-8a50-77dfbf6c7a75",
                        "UserManagement.MenuGroup",
                        "UserManagement.MenuGroup",
                    },
                    {
                        "3ef253c4-a05e-4009-bd2c-20f571d1280b",
                        "Transactions.MenuGroup",
                        "Transactions.MenuGroup",
                    },
                    {
                        "6bc45720-076e-4c8a-a7c0-fdf24b35ec0c",
                        "Accounts.MenuGroup",
                        "Accounts.MenuGroup",
                    },
                    {
                        "74457a5f-8d39-4983-aeeb-49b8d792d73d",
                        "Dashboard.MenuGroup",
                        "Dashboard.MenuGroup",
                    },
                    {
                        "b902b8c6-68a2-4ffc-8267-2dae1d77b7d7",
                        "Registration.MenuGroup",
                        "Registration.MenuGroup",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "HierarchyNodes",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "HierarchyGroup",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "Name",
                    "OrganizationId",
                    "ParentId",
                },
                values: new object[]
                {
                    "User",
                    "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                    new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                    (short)1,
                    true,
                    null,
                    null,
                    "User",
                    null,
                    "Admin",
                }
            );

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[]
                {
                    "Id",
                    "BloodGroup",
                    "Code",
                    "CreatedBy",
                    "CreatedDate",
                    "DOB",
                    "Email",
                    "FatherName",
                    "Gender",
                    "IsActive",
                    "JoiningDate",
                    "MemberId",
                    "ModifiedBy",
                    "ModifiedDate",
                    "MotherName",
                    "NID",
                    "Name",
                    "NameBangla",
                    "NomineeAddress",
                    "NomineeMobileNumber",
                    "NomineeName",
                    "OrganizationId",
                    "PassportNo",
                    "PermanentAddress",
                    "PhoneNumber",
                    "PresentAddress",
                    "ProfileImageUrl",
                    "RelationshipWithNominee",
                    "Religion",
                    "ShortName",
                    "TIN",
                },
                values: new object[]
                {
                    "84d9de27-8127-422f-8eef-40630b304681",
                    "B+",
                    "E-0001",
                    "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                    new DateTime(2026, 2, 28, 14, 56, 3, 619, DateTimeKind.Local).AddTicks(98),
                    new DateTime(2026, 2, 28, 14, 56, 3, 619, DateTimeKind.Local).AddTicks(108),
                    "mehedi@yahoo.com",
                    null,
                    "Male",
                    true,
                    new DateTime(2026, 2, 28, 14, 56, 3, 619, DateTimeKind.Local).AddTicks(112),
                    "84d9de27-8127-422f-8eef-40630b304681",
                    null,
                    null,
                    null,
                    null,
                    "Md. Mahedi Hasan",
                    null,
                    null,
                    null,
                    null,
                    "15af6262-6c61-458d-bf97-1fdc126929a8",
                    null,
                    null,
                    "01686900000",
                    null,
                    null,
                    null,
                    "Islam",
                    "Mahedi",
                    null,
                }
            );

            migrationBuilder.InsertData(
                table: "OrganizationFeatureMaps",
                columns: new[] { "Id", "FeatureId", "OrganizationId" },
                values: new object[,]
                {
                    {
                        "008e6297-f5b8-4ce6-9c01-a233c8fa3248",
                        "Accounts.AccountSubHead",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "013cde57-8a29-4975-b3d5-c34033e02dc4",
                        "Accounts.JournalVoucher/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "017999aa-cb7a-4aa5-a5a9-dee7a2d2010c",
                        "Accounts.JournalVoucher/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "08a4d1d4-927d-4a87-92e8-d6aef9bf32c3",
                        "Registration.MenuGroup",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "0a656626-a2cf-448b-8caa-7ece312d82d5",
                        "Accounts.AccountHead/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "0bf02e58-15da-453e-be5b-17ac4297c7da",
                        "UserManagement.User/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "0c38f4cf-a7dd-45b6-baf2-7fc18b43c75f",
                        "Transactions.Deposit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "12451376-da0c-4ac9-8954-745bcf57c7d7",
                        "Accounts.AccountHead/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "12b3cc42-efca-483e-b196-7e3cdc996ef3",
                        "Transactions.PaymentSchedule",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "12f1c657-f209-4032-b891-625756736eec",
                        "UserManagement.Role/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "12fa8714-7159-4e52-a309-de7aba85ab9c",
                        "UserManagement.User",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "1386bc08-3dd6-4171-a180-1e5d3a33cf92",
                        "Transactions.Adjustment/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "153992e4-d5ec-4f30-a6a3-94a7631a330f",
                        "Accounts.TransactionHead/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "164b668d-8b9a-443a-b81b-2950bc8472b2",
                        "Accounts.FeesBook/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "16bb79f8-9760-47df-96bf-5fc5559efacd",
                        "Accounts.CreditVoucher/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "17d06aed-ae22-4a59-974d-6cbcc893a9fc",
                        "Dashboard.MenuGroup",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "18c1e5be-a8bb-46d9-8bfe-6679260dd0c9",
                        "UserManagement.User/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "1b2fe336-029e-498c-b13f-ccfa67275dad",
                        "Accounts.AccountSubHead/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "1cf6e062-4fc8-441c-a1fe-217bc7103c99",
                        "Accounts.FinancialYear/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "1d4e335b-d844-4bd3-a0fb-57005320e2a2",
                        "UserManagement.User/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "1f0e0606-0165-4d75-ac13-25c72ee802ad",
                        "Transactions.Deposit/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "20a4db39-4d23-43b5-8d42-12514ede3c12",
                        "Registration.Account/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "20c730e2-78b7-4ca4-a3d7-0adf57345919",
                        "Accounts.TransactionHead/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "210c5db3-c106-45bb-8b30-296ca3d3d56e",
                        "Accounts.AccountSubHead",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "240f4bca-c70e-4935-9dae-7fbf0c3ed114",
                        "UserManagement.Role/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "242626aa-ba5a-496d-9306-c9c8401e5d49",
                        "Transactions.Adjustment",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "258a5485-86c0-44b5-81fb-cd3e03b543eb",
                        "Transactions.Deposit/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "25a34f06-1498-4da3-9174-709675b4f895",
                        "Accounts.FeeParticulars/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "281fe193-b4ed-4755-94e7-3be48301a2d3",
                        "Transactions.Adjustment/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "28744335-105f-4751-aacf-a9c715bb4ea5",
                        "Accounts.AccountHead/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "2bf0ce0a-0427-457b-af9d-bcff336ebd0d",
                        "Accounts.Voucher.MenuGroup",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "2c7e6d28-261b-4482-a5cd-7afaf64e91c0",
                        "Registration.Member/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "2c8b7805-b5c7-4afe-8d84-51cfe4f4cc17",
                        "Transactions.Deposit/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "2e97e395-1f3e-485b-bc5c-8915f7e1036b",
                        "Accounts.FeesBook/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "2f9a2a0c-8eae-4511-ad4f-7231250f4099",
                        "Transactions.Adjustment/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "31d6fc58-6c89-47eb-9568-ba4968c1ca17",
                        "Dashboard.MenuGroup",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "31e2bf5a-cc22-475d-9d02-dfbafcb26255",
                        "Accounts.TransactionHead/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "31e31833-56a6-4d28-824c-c16c6775a7e9",
                        "Dashboard.MenuGroup",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "3552a07f-1a44-4f2d-9fac-3e040e5a1acb",
                        "Accounts.FinancialYear/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "3553f57a-271a-41a4-a6e0-8b31b9148ed5",
                        "Transactions.MenuGroup",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "373189b1-7743-4f80-a462-8a378f2d3339",
                        "Accounts.JournalVoucher/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "38691901-98af-4b9e-ab47-5bc092a315bd",
                        "Accounts.AccountSubHead/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "3acd7094-73a5-413c-a22a-f058dc4f5599",
                        "Registration.Account/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "3b670e5d-25ad-4c2f-97d2-ea3f56310009",
                        "Accounts.AccountHead/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "3cee77e9-39cc-4680-96b8-52f2b3763287",
                        "Accounts.CreditVoucher",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "3f997779-e848-4d7e-aa28-e699dfe23de2",
                        "UserManagement.User/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "3fc47373-df9d-40cd-9130-8476f6ff1993",
                        "Accounts.FeesBook/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "41b7bca4-4572-483a-a93d-9ac34ce569da",
                        "Registration.Account/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "43a24126-dd1b-4ccb-8cf4-c3883ec5d4cf",
                        "Accounts.FeesBook/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "43ce58ab-0495-4f76-87b6-9ff3628088b3",
                        "UserManagement.Role/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "44e62e4d-39c3-4fd8-9828-5c91f5c52e4d",
                        "Accounts.FinancialYear",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "47589222-69b4-4db1-98f4-8cd8d94d5c1b",
                        "Accounts.FinancialYear/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "4845f0fc-3998-4683-8470-488d4134d81b",
                        "Accounts.FeeParticulars/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "48e118e7-2030-471e-a2a6-7b6a454685b4",
                        "UserManagement.Role/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "49036457-3729-4e22-9e2b-608a97adaacd",
                        "Accounts.FeesBook/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "4c99d5be-f37e-40ae-93ce-5d8103f9cdcf",
                        "Accounts.TransactionHead",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "4cd2023d-0070-4a99-bf88-c4ae6ab5c063",
                        "Accounts.TransactionHead/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "4d3c0849-3f1e-4d78-9b77-fd42836736fb",
                        "Accounts.FeeParticulars",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "4e4ee61a-cd2c-43dd-b82e-bc3130dd1d20",
                        "Accounts.CreditVoucher/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "534d627a-356e-4484-b7f3-38dbf6acfeb9",
                        "Accounts.DebitVoucher",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "53d574fb-86cc-426f-8bda-0d10c5562f2c",
                        "Registration.Member/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "55659e86-8795-40da-a22e-c86a67312c18",
                        "Registration.Account/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "55eac641-d547-4081-a865-491eae3ad95f",
                        "Accounts.FeeParticulars",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "56b49b43-db22-41ca-964c-b4bf4a0be559",
                        "UserManagement.Role",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "5702f16c-9f2a-4996-9f46-5bb304f7a123",
                        "Registration.Account",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "58bd884d-4ef9-43ab-b8fa-8a5f93947a54",
                        "Accounts.AccountHead",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "595f97cd-55fc-4968-8266-628c63d3d817",
                        "Accounts.AccountHead",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "5b7f25d3-5636-48c0-a540-fe4b1f07b144",
                        "Accounts.FeesBook/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "5d956123-baba-4fb6-a55f-d6dc781f9d9c",
                        "Dashboard",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "6239e543-7fa8-4423-a403-00d42688e812",
                        "Registration.Member",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "636eeebe-b449-468d-b2fe-5ef47d4914a0",
                        "Accounts.JournalVoucher",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "639e53d4-8853-46cb-aa72-4c76797723ed",
                        "Accounts.AccountHead/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "654c5457-84b2-447b-8a76-790b32364343",
                        "Accounts.TransactionHead/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "659791a3-94ed-4113-9139-69553ecc7c32",
                        "Accounts.JournalVoucher",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "65ba4d67-b83e-4c42-9f72-48bb4bef4ad5",
                        "Accounts.FeesBook",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "670e8bde-541d-4954-a871-dd3986f54f8b",
                        "Registration.Account/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "680fab46-ee9f-4960-96a3-7ceeaaa36d81",
                        "Accounts.DebitVoucher/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "68875375-4212-4250-a63e-f35ce0f1cccc",
                        "Registration.Member/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "6935addf-cfac-4df5-83ae-e7bc748a1b67",
                        "Transactions.Adjustment/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "6be83988-80d8-407d-939a-a11ffd4c56b1",
                        "Accounts.TransactionHead/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "6f3487dc-7ee5-4f26-b82a-d947c327db6b",
                        "Accounts.TransactionHead",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "70c7018e-2c68-4bb4-9973-7a5204e35ebd",
                        "Accounts.DebitVoucher/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "70f3a4e7-c62d-4f6a-a04d-9ca3ecec3975",
                        "Accounts.MenuGroup",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "73198d60-8c28-4fee-8ab7-56527e4bfa3e",
                        "Accounts.AccountHead/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "747109f5-5fa1-44b5-8de1-0bfe48b33591",
                        "Accounts.JournalVoucher/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "74fa182d-4171-4f13-940a-8cddc4e050d2",
                        "Accounts.CreditVoucher/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "751e9946-52d1-4944-b459-a48439b80487",
                        "Accounts.Voucher.MenuGroup",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "76ffc715-555a-4b2f-87c2-d4b967972139",
                        "Transactions.Deposit/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "77d68665-e8d2-45f5-8b25-ccf9eb6fef22",
                        "Accounts.JournalVoucher/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "78629da9-004e-4ad3-8c9d-c2afe066c2d9",
                        "Accounts.AccountSubHead/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "7976b2f7-5fd4-41f4-851c-7e958962da44",
                        "Accounts.AccountSubHead/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "7977e5ab-4039-40b1-83f3-13843d0fc679",
                        "Accounts.FinancialYear/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "7b2a073c-c42d-4c58-86c7-c1f8b26d1198",
                        "Accounts.FeeParticulars/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "7bc2013f-e1be-4dd1-a4aa-26e61a3d29f1",
                        "Accounts.MenuGroup",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "7da958e8-1fbc-49da-be54-0ae8ff75262b",
                        "Accounts.AccountSubHead/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "7e347ea0-aea9-42bc-a773-817338ba0939",
                        "UserManagement.User/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "7e7ae771-64a6-4ca0-b211-6c5b13762ba1",
                        "UserManagement.User/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "803f08b3-3ac4-4fa6-a8ed-5673170690c2",
                        "Registration.Member/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "820e5f71-1f7c-4827-a9a2-4d8f0b5ad2f4",
                        "Accounts.AccountSubHead/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "822f3ec3-13fc-4140-aeb3-aa2320b01503",
                        "Accounts.FinancialYear/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "840f3bd4-e5a5-4374-bb0e-5268db96ddc9",
                        "Accounts.TransactionHead",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "872a0586-425b-4644-9cb3-9b1a2608f7f7",
                        "UserManagement.MenuGroup",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "891a42b3-a57b-490a-80bd-6560851fe4f2",
                        "Transactions.MenuGroup",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "89bc8c9f-4e89-4d24-a507-2db3f6582606",
                        "Registration.Account/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "8dc87424-ce9e-4974-8476-1578c90cd3bf",
                        "UserManagement.User",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "901c6ff4-8f19-4835-9b85-ecb2f1697ede",
                        "UserManagement.User",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "9084a2d2-459f-4cc8-8ab3-00fd2e95980f",
                        "Accounts.FeeParticulars/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "911e17a7-3d24-4cc2-95cf-3c4c015ab46a",
                        "Accounts.FinancialYear",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "94c43e53-9bb3-4225-9a26-eac0ea6706a5",
                        "Accounts.DebitVoucher/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "94f0e661-3033-4e86-bab8-e30cf19e484e",
                        "Accounts.TransactionHead/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "963e15bf-3d9e-4745-9aa5-89b2f7240c66",
                        "Accounts.FeesBook",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "96dc6d21-a363-42ad-8552-70f8256f50c1",
                        "Accounts.FeeParticulars/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "97a3e285-6359-4d1b-9ada-24e2c222e59e",
                        "Accounts.FinancialYear",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "97abde68-bf49-4c42-ad99-2f55e24da40c",
                        "Registration.Account",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "9d20cc20-c5ae-43af-a9a0-1137176afaa3",
                        "UserManagement.User",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "9e0900f4-375a-42c2-a4f6-c26160231d2f",
                        "Registration.Member/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "9e386a0b-1771-4e0e-bbba-1e4eac752fb1",
                        "Accounts.CreditVoucher/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "a3021242-6f77-4c30-b291-cfae8af7359c",
                        "Accounts.FeesBook/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "a490d33d-5509-4914-9a12-99238fbfc8d8",
                        "UserManagement.Role",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "a4bd9e2c-7259-407b-949f-b1fc9e5a6a17",
                        "Transactions.PaymentSchedule",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "a5081e42-5322-450f-baa3-9d6c0cfc758a",
                        "Accounts.AccountSubHead/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "a59b55b0-3754-42f8-8f10-40c3fdd935df",
                        "Accounts.AccountHead/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "a6698c24-3df0-49af-b825-29bda75b439a",
                        "UserManagement.User",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "a724b36b-cd08-49c1-996c-42227ead062b",
                        "Accounts.MenuGroup",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "a93f5764-8e22-4ed0-bdb3-28f732ea5c59",
                        "Transactions.Adjustment/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "a9b48509-c1f3-45f5-ad37-436ea4affe22",
                        "Transactions.Adjustment/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "ae86b79e-8ace-482a-b396-03838dc94151",
                        "Accounts.FeesBook/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "b095cc4e-684b-44c8-b40c-b2a5d233d382",
                        "Accounts.DebitVoucher/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "b0b59df0-cfad-42bc-be0e-56bf2c7acdce",
                        "Transactions.Adjustment/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "b221f744-3020-4eca-97f6-ef82e9c54ec0",
                        "Accounts.FinancialYear/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "b35353fd-8cfd-4f78-bae9-3a4879a23332",
                        "Accounts.TransactionHead/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "b73eca12-d922-4b50-a14b-a7a11f91d7b6",
                        "Accounts.FeeParticulars/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "b7929f3a-e26b-40db-a0c2-eebd580c8927",
                        "Registration.Account/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "b844db7c-ce41-44a4-aaca-928512d3ed3e",
                        "UserManagement.Role/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "b9e1e261-3be8-4b2c-a6fa-6bda1d15fa6b",
                        "Accounts.FeeParticulars/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "ba302f82-7274-4a26-9dcc-d7c10db9f521",
                        "Accounts.CreditVoucher/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "bafd6d84-495d-469f-857d-5b8e7b946b2e",
                        "Accounts.FeesBook/Add",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "bbbb2624-fae4-4d63-87b3-e180b3364d53",
                        "Registration.Member/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "bdc60ce9-5b23-40a1-99d6-8071e8b40465",
                        "Transactions.Adjustment/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "bea932d4-932a-4357-ade3-e044a2e0d5ce",
                        "Transactions.Deposit/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "bed157d2-47d9-4a7c-8f2f-f508aa4ae006",
                        "Accounts.FinancialYear/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "bf936c55-8856-40c3-b9d1-7256f832dabc",
                        "Accounts.JournalVoucher/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "c1856b21-0bc0-4cc2-a947-068f498f18c2",
                        "Accounts.FeeParticulars/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "c28fc669-5391-489d-9164-a9be4c4b0975",
                        "UserManagement.Role/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "c41426b6-3f51-40ad-9f36-9d26da5bfd9c",
                        "Accounts.DebitVoucher",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "c4a7a1ed-e17c-4a91-a5b8-6d1be99b3fc0",
                        "Accounts.DebitVoucher",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "c80c0df0-6020-453a-b974-3d7694667044",
                        "Dashboard",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "c855a594-855b-45a7-bafb-99e6cb8e472c",
                        "Accounts.AccountSubHead",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "c9b7da13-daeb-4f4e-b0ca-f5b2f980baba",
                        "UserManagement.User",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "ca870a00-1190-4f86-90a0-e2ef04f58b14",
                        "Registration.MenuGroup",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "cccb2813-b9c5-46d1-9081-2818438ef94b",
                        "UserManagement.User/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "cd930794-2909-4be4-bb1c-7c60a3ca3a17",
                        "Accounts.FinancialYear/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "ce212244-a2f5-4831-b7bf-93bc8ba400f1",
                        "UserManagement.Role/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "ce4be8ad-31cc-44d5-b24d-2646f19f4415",
                        "Registration.Account/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "cee25cc8-c093-43d6-8c3c-49df40bf9463",
                        "Accounts.CreditVoucher/Edit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "d07ac0fe-6aa7-4075-8825-5eb6f5b84f3d",
                        "Accounts.JournalVoucher/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "d0ecbfe4-64e5-4c10-9d91-ddb71fa623e2",
                        "Accounts.CreditVoucher/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "d13659ba-5273-4cce-ba6e-b2574a89be42",
                        "Registration.Member/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "d26e5269-f958-458a-ac66-ec66a327807d",
                        "UserManagement.Role",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "d2dd8cb9-7ca1-44f1-81f8-fa728d697966",
                        "Transactions.PaymentSchedule",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "d34910ae-5fcc-4981-b35e-766fb356a58c",
                        "UserManagement.User/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "d3e91fbb-730d-42ea-8928-0a91fcbb7813",
                        "Registration.Member",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "d568c971-afa4-44e6-b743-54e5099950d1",
                        "Accounts.TransactionHead/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "d5fcb5ce-2405-4065-b652-83b3a2b59faf",
                        "Accounts.CreditVoucher/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "d7ad942e-e9bb-45e0-adb0-aff839aca36b",
                        "Accounts.CreditVoucher",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "d8723cc6-719b-4e2a-9a83-9f2e949a96a8",
                        "Transactions.Deposit",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "d948b166-98aa-4bfa-9bcd-825a8dfd5dd6",
                        "Dashboard",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "da1ded02-9c1a-47f7-8372-b63fbb582dd1",
                        "Accounts.CreditVoucher",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "da4213ce-5eb7-4d41-9509-dce8184a956f",
                        "Accounts.JournalVoucher/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "dd4956cb-e472-4f5c-b06a-e41001cf8666",
                        "Accounts.FeesBook",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "def351ab-799e-4529-a4cb-6474a783abc5",
                        "Accounts.FeeParticulars/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "df0d31fc-328d-45f6-af91-28f8f194b87d",
                        "Accounts.AccountHead/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "df5b4bb9-b29c-4d10-8194-fae66917cb91",
                        "Transactions.Adjustment",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "e1555f74-9480-4ed2-8a1b-09cc3e57f35e",
                        "Accounts.CreditVoucher/Delete",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "e213c487-21bb-475b-a97c-20b4f6194fec",
                        "Transactions.Deposit/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "e23434e6-ff65-4ba2-8e70-c215b7f59346",
                        "Accounts.AccountSubHead/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "e317aca5-509c-476b-a41a-df2bb881ba77",
                        "Transactions.Adjustment/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "e33f9ebd-48a6-42d6-8835-dba1067ae017",
                        "Accounts.Voucher.MenuGroup",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "e40225a3-1732-42a7-8465-dbbf977e4061",
                        "Accounts.FinancialYear/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "e4f20887-3279-4f11-ab76-83005a6fcc4e",
                        "Accounts.JournalVoucher/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "e58b092f-c055-409f-87b0-48a1f5f7596e",
                        "Accounts.FeeParticulars",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "e7e39d06-e2b4-409f-ae43-3a324c616c8a",
                        "UserManagement.Role/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "e896f57a-3ba9-4d76-9b50-963f956f54c5",
                        "Registration.Account/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "e8fcd078-3bb9-4fa7-9932-75637b00ff1c",
                        "Registration.MenuGroup",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "e9103e81-8e36-473d-abd0-027466f3e577",
                        "Registration.Member/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "e9c5500b-be12-4f13-824d-bb17bb06af31",
                        "Registration.Member/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "ecbdf53d-206f-46a2-a3e3-e3633be1a953",
                        "Accounts.DebitVoucher/Add",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "ef37dfdf-a997-4add-a381-b53c01f5ac4f",
                        "UserManagement.User/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "f05cf0d5-089b-432b-82b6-49a7093b4630",
                        "Transactions.MenuGroup",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "f1c0ced6-068e-4795-9603-679a5b63049e",
                        "UserManagement.MenuGroup",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "f2b6371f-779a-47e5-8905-e7cb533e9a62",
                        "Accounts.DebitVoucher/Edit",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "f36cff42-d0ac-40f1-a2ea-8211b86f0e59",
                        "Accounts.DebitVoucher/Delete",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "f54e82a1-b983-496b-8ef3-53565d33c9a0",
                        "Accounts.JournalVoucher",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "f57bddbc-34de-492f-9afb-6b641cbb644f",
                        "Accounts.DebitVoucher/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "f5c9ae22-6360-4444-b41d-7866afec0845",
                        "Transactions.Adjustment",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "f6421588-902c-47b1-b3eb-cfc430688c4b",
                        "Registration.Account",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "f7f38b94-f616-40ff-85c7-bf40f6c52241",
                        "Accounts.AccountHead",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "f8892a40-f6c5-4d62-bfcc-7c29af891b6d",
                        "Accounts.DebitVoucher/Edit",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                    },
                    {
                        "f8e22fb9-9730-4cff-bd5a-51d4f1851548",
                        "UserManagement.MenuGroup",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "fa6fb6ad-7c4d-46d9-919e-b81247e19232",
                        "Registration.Member",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "fe1d1985-a8f2-47e6-8e47-22127cb747ce",
                        "Accounts.AccountSubHead/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                    {
                        "feff90d0-823c-41f7-b8fc-b3c87e08803c",
                        "Accounts.AccountHead/Add",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                    },
                    {
                        "ff89464e-55c4-4458-a91c-82eec676d2ce",
                        "UserManagement.Role/Delete",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "OrganizationPaymentRules",
                columns: new[]
                {
                    "Id",
                    "Amount",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "NumberOfDaysToPay",
                    "OrganizationId",
                    "PenaltyAmount",
                    "PenaltyRecurrence",
                    "ScheduleType",
                },
                values: new object[,]
                {
                    {
                        "14f91d2b-edc2-49e9-ac2c-a2503728c076",
                        5000,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        20,
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        500,
                        0,
                        1,
                    },
                    {
                        "49ed75a8-afd3-45c3-bf34-f7a6b42e3a47",
                        20000,
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        30,
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        2000,
                        0,
                        2,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "OrganizationSettings",
                columns: new[] { "Id", "OrganizationId", "ScheduleGenerationMode" },
                values: new object[,]
                {
                    {
                        "1073e832-cf9b-4422-bf7f-0ddf8875dbaa",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        1,
                    },
                    {
                        "38750c90-bbac-41e0-b3ec-08a0d869c446",
                        "a29ca5b6-ee86-477b-a684-49992b7f8410",
                        2,
                    },
                    {
                        "e0244620-7117-43b7-9083-9c45d0bb557c",
                        "7887f7f5-cdbf-475f-b316-8a9664783959",
                        0,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "WorkFlowStatus",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "ModuleId",
                    "Name",
                    "OrganizationId",
                    "SubModuleId",
                },
                values: new object[,]
                {
                    {
                        "1",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        null,
                        "Draft",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        null,
                    },
                    {
                        "2",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        null,
                        "Initiated",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        null,
                    },
                    {
                        "3",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        null,
                        "Authorized",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        null,
                    },
                    {
                        "4",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        null,
                        "Approved",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        null,
                    },
                    {
                        "5",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        true,
                        null,
                        null,
                        null,
                        "Returned",
                        "15af6262-6c61-458d-bf97-1fdc126929a8",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "WorkFlowSteps",
                columns: new[]
                {
                    "Id",
                    "ActionPendingToType",
                    "ActorType",
                    "ActorTypeId",
                    "Name",
                    "StepNo",
                    "WorkFlowId",
                },
                values: new object[,]
                {
                    { "1", (short)2, (short)4, "User", "Initiate step", 1, "1" },
                    { "2", (short)2, (short)4, "Admin", "Approval step", 2, "1" },
                    { "3", (short)2, (short)4, "User", "Initiate step", 1, "2" },
                    { "4", (short)2, (short)4, "Admin", "Approval step", 2, "2" },
                }
            );

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[]
                {
                    "Id",
                    "AccountNumber",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "MemberId",
                    "ModifiedBy",
                    "ModifiedDate",
                    "OrganizationId",
                },
                values: new object[]
                {
                    "d7a49101-b24d-4476-bb7b-56faf55b33e2",
                    "Acc001",
                    "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                    new DateTime(2026, 2, 28, 14, 56, 3, 619, DateTimeKind.Local).AddTicks(183),
                    true,
                    "84d9de27-8127-422f-8eef-40630b304681",
                    null,
                    null,
                    "15af6262-6c61-458d-bf97-1fdc126929a8",
                }
            );

            migrationBuilder.InsertData(
                table: "AppModules",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "Icon",
                    "IconType",
                    "IsActive",
                    "IsMenuItem",
                    "ModifiedBy",
                    "ModifiedDate",
                    "ModuleType",
                    "Order",
                    "ParentModuleId",
                    "Path",
                    "Title",
                },
                values: new object[,]
                {
                    {
                        "Accounts.CreditVoucher",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1802
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        10,
                        (short)1,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/creditVoucher/list",
                        "Credit Voucher",
                    },
                    {
                        "Accounts.CreditVoucher/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1807
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        10,
                        (short)2,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/creditVoucher/add",
                        "Add Credit Voucher",
                    },
                    {
                        "Accounts.CreditVoucher/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1813
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        10,
                        (short)3,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/creditVoucher/edit",
                        "Edit Credit Voucher",
                    },
                    {
                        "Accounts.DebitVoucher",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1820
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        10,
                        (short)4,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/debitVoucher/list",
                        "Debit Voucher",
                    },
                    {
                        "Accounts.DebitVoucher/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1826
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        10,
                        (short)5,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/debitVoucher/add",
                        "Add Debit Voucher",
                    },
                    {
                        "Accounts.DebitVoucher/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1832
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        10,
                        (short)6,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/debitVoucher/edit",
                        "Edit Debit Voucher",
                    },
                    {
                        "Accounts.JournalVoucher",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1838
                        ),
                        "",
                        "",
                        true,
                        true,
                        null,
                        null,
                        10,
                        (short)7,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/journalVoucher-list",
                        "Journal Voucher",
                    },
                    {
                        "Accounts.JournalVoucher/Add",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1844
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        10,
                        (short)8,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/journalVoucher/add",
                        "Add Journal Voucher",
                    },
                    {
                        "Accounts.JournalVoucher/Edit",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 326, DateTimeKind.Local).AddTicks(
                            1849
                        ),
                        null,
                        null,
                        true,
                        false,
                        null,
                        null,
                        10,
                        (short)9,
                        "Accounts.Voucher.MenuGroup",
                        "/accounting/journalVoucher/edit",
                        "Edit Journal Voucher",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "ApprovalHierarchies",
                columns: new[]
                {
                    "Id",
                    "CreatedBy",
                    "CreatedDate",
                    "EntityId",
                    "EntityType",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "NodeId",
                    "OrganizationId",
                    "ReferenceId",
                },
                values: new object[,]
                {
                    {
                        "1dc05e5b-7610-4259-a458-efa91f50d872",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                        (short)2,
                        true,
                        null,
                        null,
                        "User",
                        null,
                        null,
                    },
                    {
                        "54606759-7630-48fe-b12d-2571ef98fb5e",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                        (short)2,
                        true,
                        null,
                        null,
                        "User",
                        null,
                        null,
                    },
                    {
                        "8d492eb9-7d90-40f8-a31e-ccc057551a84",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                        (short)2,
                        true,
                        null,
                        null,
                        "User",
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    {
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                        "149fa584-2075-48a5-9b00-e608773d0cf7",
                    },
                    {
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                        "7c62852f-659a-409d-a715-2be118e153c4",
                    },
                    {
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                        "9cc30b17-8454-4afd-9dc3-c0b2885df895",
                    },
                    { "super_admin", "a23ca0fb-b814-420e-927e-3a57e84d4eb4" },
                    {
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                        "b9095060-2867-49f9-ae58-e868a7843603",
                    },
                    {
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                        "ed4c47ac-fbc0-4eb6-a110-79e3d2785159",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[]
                {
                    "Id",
                    "AccessFailedCount",
                    "ConcurrencyStamp",
                    "CreatedBy",
                    "CreatedDate",
                    "DisplayName",
                    "Email",
                    "EmailConfirmed",
                    "FirstName",
                    "IsActive",
                    "LastName",
                    "LockoutEnabled",
                    "LockoutEnd",
                    "MemberId",
                    "ModifiedBy",
                    "ModifiedDate",
                    "NormalizedEmail",
                    "NormalizedUserName",
                    "OrganizationId",
                    "PasswordHash",
                    "PhoneNumber",
                    "PhoneNumberConfirmed",
                    "ProfileImageUrl",
                    "SecurityStamp",
                    "TwoFactorEnabled",
                    "UserName",
                    "UserType",
                },
                values: new object[]
                {
                    "c7c72adf-e0e7-4e8b-9d05-86674ad81584",
                    0,
                    "bcd56498-9033-48a6-979d-26e1ecf41f7a",
                    "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                    new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                    "User FZ",
                    "user-fz@gmail.com",
                    true,
                    "User",
                    true,
                    "FZ",
                    false,
                    null,
                    "84d9de27-8127-422f-8eef-40630b304681",
                    null,
                    null,
                    "USER-FZ@GMAIL.COM",
                    "USER-FZ",
                    "15af6262-6c61-458d-bf97-1fdc126929a8",
                    "AQAAAAIAAYagAAAAEKqFDzFsNmbq7RyyWNdggg5uB4mjSy6+ONRRqeh1DcOFITaY35SRdJMuoiU6x4qp+A==",
                    "01775641416",
                    true,
                    null,
                    null,
                    false,
                    "user-fz",
                    0,
                }
            );

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    {
                        "000df0e8-6c32-4616-ac8c-2066e5a394fd",
                        "Accounts.FinancialYear/Add",
                        "Accounts.FinancialYear",
                    },
                    {
                        "0a3bf352-29be-4d50-9b8e-f5c986df8adc",
                        "Transactions.Adjustment/Edit",
                        "Transactions.Adjustment/Edit",
                    },
                    {
                        "1346c375-b11d-4893-b19e-7b99c575d32c",
                        "Accounts.TransactionHead/Add",
                        "Accounts.TransactionHead/Add",
                    },
                    {
                        "16e68e7f-e2f8-4b3a-8ffc-fc6c6639336e",
                        "Accounts.TransactionHead/Delete",
                        "Accounts.TransactionHead",
                    },
                    {
                        "1971e45b-ea92-41d7-b503-8ec5309ea24b",
                        "Registration.Account/Add",
                        "Registration.Account/Add",
                    },
                    {
                        "1c3593a0-a1fd-456b-9363-75c97ba1b665",
                        "Registration.Member/Add",
                        "Registration.Member",
                    },
                    {
                        "1ddcdf19-c6e8-4b02-9685-dcad66f645d9",
                        "Accounts.FinancialYear/Edit",
                        "Accounts.FinancialYear",
                    },
                    {
                        "1f9e9818-72ea-4695-90ed-c7f936e203df",
                        "Accounts.TransactionHead/Edit",
                        "Accounts.TransactionHead",
                    },
                    {
                        "2381603e-bc21-48d3-aaf6-d2b43d3d47c3",
                        "Transactions.Deposit",
                        "Transactions.Deposit",
                    },
                    {
                        "2a6e7abd-dbfe-4f5a-b9a6-97db9c91bdf9",
                        "Accounts.AccountHead",
                        "Accounts.AccountHead",
                    },
                    {
                        "328639a5-c79e-48e1-a14a-f00c0eb369ea",
                        "Accounts.AccountSubHead",
                        "Accounts.AccountSubHead",
                    },
                    {
                        "3481a0f3-f7b7-4daa-8b25-677a0d368256",
                        "Accounts.FinancialYear/Edit",
                        "Accounts.FinancialYear/Edit",
                    },
                    {
                        "356d6913-8135-4df4-9631-300876f6f223",
                        "UserManagement.Organization/Edit",
                        "UserManagement.Organization",
                    },
                    {
                        "39849785-4ecd-4fe7-9689-db5cbcf14b9d",
                        "Accounts.AccountHead/Add",
                        "Accounts.AccountHead/Add",
                    },
                    {
                        "3a93b91c-e1b0-42bb-8b05-204f02a877bc",
                        "Transactions.Deposit/Edit",
                        "Transactions.Deposit",
                    },
                    {
                        "3d357d9c-84b3-40d9-bc57-93679095b305",
                        "Registration.Account/Edit",
                        "Registration.Account/Edit",
                    },
                    {
                        "3f138be1-26a0-4a2e-a28f-a8ca9fe255c0",
                        "Transactions.Adjustment/Delete",
                        "Transactions.Adjustment",
                    },
                    {
                        "423d0d46-684e-41da-96f8-b6a73ba306dd",
                        "UserManagement.User/Edit",
                        "UserManagement.User",
                    },
                    {
                        "4568b404-1618-4fd7-ac82-174e9d44dcc4",
                        "UserManagement.User/Add",
                        "UserManagement.User",
                    },
                    {
                        "475b07fb-aee0-4b56-abdb-d6d4801a25d9",
                        "Accounts.AccountSubHead/Add",
                        "Accounts.AccountSubHead/Add",
                    },
                    {
                        "478ec30e-d78a-4e5c-b9b1-eeaf4721b747",
                        "Accounts.AccountHead/Edit",
                        "Accounts.AccountHead/Edit",
                    },
                    {
                        "48819a27-f68f-4957-a51d-af81ef1238e7",
                        "Accounts.TransactionHead",
                        "Accounts.TransactionHead",
                    },
                    {
                        "495d4fcf-eba5-49f2-92a1-e1f94c2592de",
                        "Transactions.Adjustment/Edit",
                        "Transactions.Adjustment",
                    },
                    {
                        "4d5d5cf1-4e23-4cb0-92ec-18518da0990e",
                        "UserManagement.Role/Add",
                        "UserManagement.Role",
                    },
                    {
                        "4e41dd16-d013-4d46-9f50-6caa1bdcc1a1",
                        "Accounts.AccountSubHead/Add",
                        "Accounts.AccountSubHead",
                    },
                    {
                        "597e23c2-028f-4473-b398-60f59f4eb70f",
                        "Transactions.Adjustment/Add",
                        "Transactions.Adjustment/Add",
                    },
                    {
                        "5ae4fb49-c03e-4cc0-b9d3-1c24b1fa0ef0",
                        "Registration.Account/Delete",
                        "Registration.Account",
                    },
                    {
                        "5ee04bd5-2d5b-4e55-b20e-b2d185eb6076",
                        "Registration.Account/Add",
                        "Registration.Account",
                    },
                    {
                        "5f00e1ca-5778-4547-b86e-57c37157e426",
                        "UserManagement.User/Add",
                        "UserManagement.User/Add",
                    },
                    {
                        "662399fe-a179-4e9e-abd7-117656a501c8",
                        "UserManagement.Role",
                        "UserManagement.Role",
                    },
                    {
                        "66c02412-17be-4010-b28c-6998979b2ba5",
                        "Accounts.AccountSubHead/Edit",
                        "Accounts.AccountSubHead",
                    },
                    {
                        "69bc005c-4bca-4ce6-b92f-62079de27396",
                        "Registration.Account/Edit",
                        "Registration.Account",
                    },
                    {
                        "69cf7506-80c8-416d-819c-dcb700e63f6e",
                        "UserManagement.Role/Add",
                        "UserManagement.Role/Add",
                    },
                    {
                        "6d19935a-3261-4baa-bb85-b93dfd11f3ba",
                        "UserManagement.Role/Edit",
                        "UserManagement.Role",
                    },
                    {
                        "81c90d9e-9fc8-49a1-bded-cc04e5c867f5",
                        "Accounts.TransactionHead/Edit",
                        "Accounts.TransactionHead/Edit",
                    },
                    {
                        "82e2cfe6-36c9-4038-84cc-14791d468dae",
                        "Transactions.Deposit/Delete",
                        "Transactions.Deposit",
                    },
                    {
                        "89ae7c2c-89c9-41f1-a87f-5c05d3d013d2",
                        "UserManagement.User",
                        "UserManagement.User",
                    },
                    {
                        "904b06b3-9a28-4518-b33b-1074ac70c3a8",
                        "Registration.Account",
                        "Registration.Account",
                    },
                    {
                        "92953517-e614-4093-a030-649cecb8ec1f",
                        "Registration.Member/Add",
                        "Registration.Member/Add",
                    },
                    {
                        "973991a0-c46f-4408-b985-9f112c59a588",
                        "UserManagement.User/Delete",
                        "UserManagement.User",
                    },
                    {
                        "9b436fe2-0e96-40ac-b6d9-ee271066063e",
                        "UserManagement.Organization/Delete",
                        "UserManagement.Organization",
                    },
                    {
                        "a08df43f-954e-482c-9bfe-e8c53403793d",
                        "Transactions.Adjustment",
                        "Transactions.Adjustment",
                    },
                    {
                        "a0c74958-7c95-4fd8-84b0-376e94d2dd43",
                        "Accounts.AccountHead/Add",
                        "Accounts.AccountHead",
                    },
                    { "a7f43dbf-0fa2-46a8-999e-16e26ae7cd77", "Dashboard", "Dashboard" },
                    {
                        "a8e0f5c8-c5ef-456f-a275-6657c06e33c3",
                        "UserManagement.Role/Delete",
                        "UserManagement.Role",
                    },
                    {
                        "a996616f-55a8-4525-a536-9c799c0f45fb",
                        "Accounts.AccountHead/Delete",
                        "Accounts.AccountHead",
                    },
                    {
                        "a9a2a2de-c3cd-4332-8851-63a3fde6b946",
                        "UserManagement.Organization",
                        "UserManagement.Organization",
                    },
                    {
                        "ae80d7b5-a1f9-4eaa-bf65-ab7e32882da9",
                        "Transactions.Deposit/Add",
                        "Transactions.Deposit",
                    },
                    {
                        "b66cba87-d3ce-4cbb-a41d-d863d413cd9b",
                        "Accounts.TransactionHead/Add",
                        "Accounts.TransactionHead",
                    },
                    {
                        "c95ae74e-539f-4fc2-a473-c5741068dffb",
                        "Transactions.Deposit/Edit",
                        "Transactions.Deposit/Edit",
                    },
                    {
                        "c9a9088c-21e8-460c-87bf-45428ec9ae16",
                        "Accounts.AccountSubHead/Edit",
                        "Accounts.AccountSubHead/Edit",
                    },
                    {
                        "ca937a72-bcd5-4996-9b3e-78ca8adb910e",
                        "Accounts.Voucher.MenuGroup",
                        "Accounts.Voucher.MenuGroup",
                    },
                    {
                        "ce413af9-6da6-446b-8ee7-cba787b86700",
                        "Transactions.Deposit/Add",
                        "Transactions.Deposit/Add",
                    },
                    {
                        "d1f6e57b-2f3f-4c45-816c-5452556b0d7b",
                        "Registration.Member/Edit",
                        "Registration.Member",
                    },
                    {
                        "d30062d7-651c-4013-874f-d6a1b57af179",
                        "Registration.Member/Edit",
                        "Registration.Member/Edit",
                    },
                    {
                        "d635a3a4-2622-4be5-8f21-b11ecf6ca8b5",
                        "Accounts.FinancialYear",
                        "Accounts.FinancialYear",
                    },
                    {
                        "d6b337d4-d02d-4a4f-9abc-83d618031ae4",
                        "Accounts.AccountHead/Edit",
                        "Accounts.AccountHead",
                    },
                    {
                        "d9d0f32f-69c6-492a-b1b8-c7b1b344826e",
                        "UserManagement.OrganizationSetting/Add",
                        "UserManagement.OrganizationSetting",
                    },
                    {
                        "ddff3c47-20d4-49e4-bb62-c6c5af9efc79",
                        "Registration.Member/Delete",
                        "Registration.Member",
                    },
                    {
                        "e0fec8cf-ac95-4db9-9e66-46307e7871e5",
                        "Registration.Member",
                        "Registration.Member",
                    },
                    {
                        "e3e6dffa-adb6-47f8-a4f9-ddef88b7bf0a",
                        "UserManagement.Organization/Add",
                        "UserManagement.Organization/Add",
                    },
                    {
                        "e6f3d554-50e0-4996-b93d-a3f9a90499d2",
                        "UserManagement.Organization/Add",
                        "UserManagement.Organization",
                    },
                    {
                        "eabe1891-5832-4907-bd08-2ca0e6a48f6d",
                        "UserManagement.User/Edit",
                        "UserManagement.User/Edit",
                    },
                    {
                        "eb560d82-3e2d-4bc1-8079-af075b278ab9",
                        "Transactions.Adjustment/Add",
                        "Transactions.Adjustment",
                    },
                    {
                        "f2080692-b43a-42b4-a579-109a8b7bc22d",
                        "Accounts.FinancialYear/Add",
                        "Accounts.FinancialYear/Add",
                    },
                    {
                        "f569470b-2850-484f-853d-8d7f74a0796d",
                        "Accounts.FinancialYear/Delete",
                        "Accounts.FinancialYear",
                    },
                    {
                        "f644c74a-d0ad-4fe6-9c00-7be98c4049f4",
                        "Accounts.AccountSubHead/Delete",
                        "Accounts.AccountSubHead",
                    },
                    {
                        "f9547485-4908-4a96-bd8e-815354aa563b",
                        "UserManagement.Role/Edit",
                        "UserManagement.Role/Edit",
                    },
                    {
                        "f95f3fed-4d84-4438-91d8-5a6aab77d27e",
                        "UserManagement.Organization/Edit",
                        "UserManagement.Organization/Edit",
                    },
                    {
                        "fafd6dfa-df54-4de6-a841-15feac77fa76",
                        "UserManagement.OrganizationSetting",
                        "UserManagement.OrganizationSetting",
                    },
                    {
                        "fdbc6b05-39dd-4c05-a4e2-cfb6139c2e64",
                        "Transactions.PaymentSchedule",
                        "Transactions.PaymentSchedule",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "FeatureRoleMaps",
                columns: new[] { "Id", "FeatureId", "RoleId" },
                values: new object[,]
                {
                    {
                        "01a07a65-cc20-4ab2-93c4-e1c822435026",
                        "Accounts.FinancialYear/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "037914dd-c7fa-4c61-8a99-b41bf6f26e2c",
                        "Accounts.AccountHead",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "044022a1-58ac-4c1b-b90b-fe007a1a79bc",
                        "UserManagement.User/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "0498a6ff-5ca0-409b-b95c-257fba06eb98",
                        "Accounts.DebitVoucher/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "06678b89-2142-4779-91c8-82a5d719a10b",
                        "Transactions.Adjustment/Add",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "06bc9639-2d4d-42dc-978e-9aec561a71e3",
                        "Registration.Member",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "0c21ddc6-121b-4f01-8368-2f5a4b002ea7",
                        "UserManagement.User/Add",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "0cf0e687-4697-4584-b435-2d0a367f2de7",
                        "Accounts.CreditVoucher/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "0dc5f49e-bf3b-48f5-b4a8-3dba099e1256",
                        "Accounts.CreditVoucher/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "0e48ed64-0f0a-4da0-8744-a484c991f4c4",
                        "Accounts.TransactionHead/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "120c7c25-db67-4ece-a5ff-2ca07f6368fb",
                        "Accounts.TransactionHead",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "12c41f68-c527-4c02-b6a5-caeab2a745b5",
                        "Registration.Account/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "13188419-7850-4411-a6f7-81309bc77feb",
                        "Accounts.DebitVoucher",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "136b4391-d057-4553-b9a7-3a913716264a",
                        "Registration.Member",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "155dc52e-9bb1-4b78-899c-871065132853",
                        "Registration.Account/Add",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "1855a9ac-c363-4d77-8d3d-5e61013bdd8f",
                        "Accounts.CreditVoucher/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "188f9434-e1fc-475c-b7cd-3f73fbdda0d2",
                        "Registration.Member/Add",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "18e3e468-92be-4c5f-bee8-aa08ade5c607",
                        "Accounts.Voucher.MenuGroup",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "1bcfee85-3649-40da-962d-1cd18c5f83d8",
                        "UserManagement.Role",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "1c70db32-6edd-40d5-8438-5a133e1a9470",
                        "Registration.Account/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "2054c31b-f1a0-4c61-8d52-e43996dfed51",
                        "Dashboard",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "2080c182-f592-4015-bcc9-38c49e8ccbb5",
                        "Transactions.PaymentSchedule",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "2112c829-1a2c-4e07-95b9-3e4827921e8b",
                        "Registration.Account/Edit",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "22c97546-3cf8-40bc-8e9a-f8566ef3765f",
                        "Dashboard.MenuGroup",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "22eeddea-2fec-4f59-b5fd-66dd16b3687b",
                        "Registration.Account/Add",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "23be0da7-db50-4b88-9a02-d418a6c48998",
                        "Accounts.Voucher.MenuGroup",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "23dc9b9b-0202-45cc-946a-43e9cb89669b",
                        "Accounts.JournalVoucher/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "269cd9a9-0a9a-456e-b29b-2783270c97b9",
                        "UserManagement.MenuGroup",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "286856a8-4454-4ca7-86f8-48ef5c24ec11",
                        "Accounts.AccountSubHead/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "293bdfb4-cc3b-4a07-ae98-726729ca5303",
                        "Accounts.CreditVoucher/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "2acd4c37-3818-43b6-aaf5-49274630fbc0",
                        "UserManagement.User",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "2af64d53-e34f-483e-b0d6-6787982fae78",
                        "Accounts.FinancialYear/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "2b62f791-9c63-4f59-bb30-e25bc6621c0e",
                        "UserManagement.Role/Delete",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "2dbc79d9-402b-4d13-8a40-fdf5fbf83ce6",
                        "Registration.Member/Delete",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "301ae18b-d4a2-46ee-9de7-fa065ebc2a6b",
                        "Accounts.FeeParticulars/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "31e39e7a-614d-42a1-90c3-952cdb0a98d6",
                        "UserManagement.User",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "3268f4fa-2475-4cdd-bb23-857eb829e29c",
                        "Accounts.JournalVoucher/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "33844414-66dd-4d94-9714-e15eb42b54d1",
                        "Transactions.PaymentSchedule",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "34591630-2d1d-4b1e-9dc2-8c592cccb698",
                        "UserManagement.Role",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "35ce2283-68f3-47ae-b9dc-4f36244551d4",
                        "Transactions.Deposit/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "3622017d-11e9-4ff0-822d-1968ca3f3c21",
                        "UserManagement.Role/Add",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "3665eb07-6a63-44e7-a237-d2b1c892c249",
                        "Registration.Account/Add",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "367d3b58-f791-4004-a345-c3f824e59484",
                        "Transactions.Adjustment",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "3706f777-8441-48c3-b0ea-b920ffe3972e",
                        "Transactions.Deposit/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "3748aded-ba07-4431-8f20-55c8efbd1a98",
                        "UserManagement.User",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "38c0e285-d623-4bb2-a4e0-56032fa27987",
                        "Dashboard",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "3a98679d-c87a-4ddc-a14a-de3e26d20eae",
                        "Accounts.DebitVoucher",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "3badfb6b-94bb-4383-881c-40456678e725",
                        "UserManagement.MenuGroup",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "3da7db51-5e44-495c-a040-280120417527",
                        "Registration.Account",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "3e9985c9-a9ff-4c66-a951-c2fc423a3c64",
                        "Registration.Account/Add",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "40e37ca5-7b94-404f-9393-6489325cbf83",
                        "Accounts.MenuGroup",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "4137569f-8670-4605-8e8e-4dcd93ff0dc9",
                        "Transactions.Adjustment/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "46a87b72-4bd5-4d2e-9153-9bf19a081915",
                        "Transactions.Deposit/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "47afc746-51eb-465e-b811-0010450876c9",
                        "Accounts.FeesBook/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "4ccf6a4c-c9d8-4316-82ba-3d9b3fa5ee7c",
                        "Registration.Account/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "4cfcc792-f53c-4e16-9e8d-d900c565c9a4",
                        "Transactions.Deposit/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "4df6e5ee-08c9-4484-af31-a3af0bb5bfa0",
                        "UserManagement.User/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "4e49072b-b96b-42dd-9d79-449f88c58050",
                        "Registration.Account/Edit",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "50fb3e5b-dfa9-486f-9ff5-b6185760593f",
                        "Dashboard.MenuGroup",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "51ae029e-af13-4e83-b4d0-47862c3e25a1",
                        "Registration.MenuGroup",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "51b0dc06-9ee1-4229-92f7-d073adb5d173",
                        "UserManagement.Role/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "53970229-d715-4c20-9526-6290915d7aad",
                        "Registration.Member/Add",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "586b5d33-bcb0-4608-9826-45efabc70fd9",
                        "Accounts.CreditVoucher",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "5b0abe10-5061-4985-bdc2-54282d16f26f",
                        "Transactions.Adjustment",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "5c2b27ec-e023-4acb-930f-1c069346313f",
                        "Accounts.FeesBook",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "5c8b2962-bb0b-48a6-b0e6-a29bbe37b326",
                        "Registration.Member/Edit",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "5d31d7ed-80af-4e3b-b3df-3bd39e04df80",
                        "Accounts.FeeParticulars/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "5fbf1e48-87c0-48a4-abb9-daf1cad27489",
                        "UserManagement.User/Delete",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "5fff374a-5abe-4842-a56e-e6df416eef18",
                        "Accounts.JournalVoucher/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "63b15c9c-d309-4185-b35a-1fea527724ff",
                        "Accounts.FinancialYear",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "65513e62-27dd-48b8-bcf9-2c7439194120",
                        "Transactions.Adjustment/Delete",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "680fa981-1b7d-4f9e-bb0f-e4fef709728d",
                        "Registration.Member/Edit",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "6bce1671-3306-4d88-99c8-7d20b9cb936d",
                        "Accounts.JournalVoucher/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "6ceeb4c3-1e61-4515-a95e-1ff1a50511ce",
                        "Accounts.TransactionHead/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "6d241528-ef9f-415c-9b0f-9438b628a205",
                        "Accounts.TransactionHead/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "6e762a6d-eed1-4654-b357-a1af0649e3dd",
                        "Accounts.JournalVoucher/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "710bb4aa-d2d6-4747-b76f-97bb01e7e66d",
                        "Accounts.FeesBook",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "712a0d07-aa26-407c-a951-513a67be1b08",
                        "Accounts.JournalVoucher",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "71361fef-945c-4fe9-b80a-49e40a072968",
                        "Accounts.FeeParticulars",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "7137c42b-396a-4975-9d5b-d894fa1932f7",
                        "Registration.Account",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "722291bd-2c3c-4f86-b2a7-61bfa45eeee5",
                        "Accounts.TransactionHead/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "725a04b5-d9fb-4ed9-8fec-883d09f4feaa",
                        "Accounts.AccountSubHead/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "75b8466a-7474-4415-9f99-9513ab7091d7",
                        "UserManagement.Role/Edit",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "7606f46f-a596-4f42-af9d-6c8a79754216",
                        "Accounts.TransactionHead/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "76e5c5bd-a945-4584-8efb-d2ab7e4fe100",
                        "Accounts.AccountSubHead/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "76fdd27d-03b8-4df2-af8d-a3d6ae70bbc8",
                        "Transactions.Adjustment/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "78b9309b-6979-4105-be5a-0397aefd5780",
                        "Registration.Account",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "78c9ada8-c250-4de0-8550-4f8ff8e25d7f",
                        "Registration.Account/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "7941b8e8-3d81-4f5e-ac26-b4cf57cdcc51",
                        "Accounts.DebitVoucher/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "7c77d9fd-78aa-4068-9cf5-0d7694a427ab",
                        "UserManagement.Role/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "80878efc-9dc7-44d2-9876-6badcad47eb1",
                        "Accounts.FinancialYear/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "808f24f0-f5ea-484b-a602-335866f976ef",
                        "Registration.Account",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "81e715ed-4af1-4209-9716-6a2b63cff6d4",
                        "Transactions.Deposit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "84c73692-fa33-4e32-8eec-74f4e3d284b0",
                        "Accounts.FeesBook/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "85233d02-b0b2-4e26-a695-2189cb86be68",
                        "Transactions.Adjustment/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "85a18d6a-cd4e-4c45-9f7a-00e9efe7a2f4",
                        "Transactions.PaymentSchedule",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "869d5d0b-0af3-4158-adc7-7f4c86776d5b",
                        "Accounts.AccountSubHead/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "86a627bd-b736-47e5-842e-e537f5f18c22",
                        "Transactions.Adjustment/Edit",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "877cda00-237b-4ec9-afae-8f05eecf711c",
                        "Accounts.FeesBook/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "87d151fb-f337-4d54-a5c0-67634a43ff10",
                        "UserManagement.User/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "8a888043-d87c-4194-b9c9-4e685892d63c",
                        "Accounts.CreditVoucher/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "8b9d5457-f8da-43fa-b0f9-0262f52601e5",
                        "Transactions.Adjustment/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "8bdde1bb-83a0-47d9-bd6e-1b10bbdfeada",
                        "Registration.Member/Add",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "8c1b5596-0e27-4cd6-b132-e1cb5aad3fc2",
                        "Registration.MenuGroup",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "8c1d8050-689f-4fff-8457-e36087c6c83c",
                        "Accounts.FeeParticulars/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "8d55723c-98a9-4e72-956b-54e7d8c6798b",
                        "Accounts.MenuGroup",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "8dae41f3-e8b8-43e7-9937-a070642b4a76",
                        "Transactions.Deposit/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "8e004b66-232c-43a7-9047-902cc1e4e8bf",
                        "UserManagement.User",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "8fe6b187-2f71-448f-87d6-756de0acdf42",
                        "Accounts.TransactionHead/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "914771af-a7f4-4475-b644-2b04b6d366e0",
                        "Accounts.FinancialYear/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "9335107d-6777-4500-89fe-e86f71128074",
                        "Accounts.FinancialYear/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "939b145a-0b63-4683-bb54-a80150c58054",
                        "Registration.Member",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "982f75d6-77ab-4c7c-9e2c-7ec20e3f839a",
                        "Transactions.MenuGroup",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "9a63d9ed-3fe6-40d6-a25d-a45d75f4b086",
                        "Accounts.DebitVoucher/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "9d735d62-9e11-4b74-9425-e8991d19bbb9",
                        "Accounts.FeesBook/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "9f882ab1-996b-4900-ba06-84fcb756d5a2",
                        "Registration.MenuGroup",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "a0b1b945-734f-4e7e-b64c-446f0333d1ad",
                        "UserManagement.User/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "a120d6fe-555a-4797-82a2-e0a04fefb4b3",
                        "Dashboard",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "a2d93e8e-5a2e-42dd-9e6c-59a57983018b",
                        "Accounts.DebitVoucher/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "a3a1cfd5-15ee-48b8-8232-d720dc69b31a",
                        "Accounts.FeesBook/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "a4072f79-4766-4619-beb1-718b93934d04",
                        "Accounts.AccountSubHead/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "a523cb91-99cf-4362-9b47-8bbfadd65098",
                        "Registration.Member",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "a5706523-6222-47cb-9265-30531797c6f3",
                        "Registration.MenuGroup",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "a584ac9f-7121-4d30-a298-221b26d1ea22",
                        "Transactions.MenuGroup",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "a75af87f-39ee-403c-880e-7e05c07a412c",
                        "Accounts.JournalVoucher/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "a901c1d1-2d23-4533-a62e-66c3ba90b5ba",
                        "Accounts.AccountSubHead",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "ab17dce5-ae8c-409e-8a7e-70057ff080b8",
                        "UserManagement.User/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "ac6fc6d2-a24d-49c8-b247-459994c9cdad",
                        "UserManagement.User",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "ad424c8b-d896-49d1-91e4-24e79706a58e",
                        "UserManagement.User/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "adb23074-f570-4c73-99f1-8d5d53433ce5",
                        "Registration.Member/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "b02ce3e0-0744-4989-8460-37f5284fce15",
                        "Accounts.FeeParticulars/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "b2d3a4e7-afb9-47ff-9bf3-1965b63fc2d8",
                        "Accounts.AccountHead/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "b36e937d-ae31-4c80-a5a7-6c360a59ae44",
                        "Registration.Account/Edit",
                        "e33e6fa1-0323-46ae-869a-105bd1753359",
                    },
                    {
                        "b3f66fc7-470b-4fb7-af88-978f67d8fa07",
                        "Registration.Member",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "b9b0f8d0-3a5a-425d-8175-973c9e957a3e",
                        "Accounts.FeeParticulars/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "ba21fe7e-fd91-4663-b632-f29a04ba29f7",
                        "UserManagement.Role/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "ba41710e-ec1f-447a-af58-dd9228571f97",
                        "Accounts.FeeParticulars/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "ba7044b4-6e8e-4e18-a0a7-2fc4bb58fb8a",
                        "Transactions.Adjustment/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "bc489810-e7d9-4f3b-ac12-accb4496ce72",
                        "UserManagement.Role/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "bdfbfd5b-d8ba-48e3-ad20-2229fe3b634d",
                        "UserManagement.Role/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "be4b731a-97a0-4a25-855e-01a3c1b6d397",
                        "Accounts.AccountSubHead",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "bf926ee3-04e6-44f5-b93b-f23eb1d5d163",
                        "Dashboard.MenuGroup",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "c3d1cce5-d480-40f3-a08f-62f40d8435cf",
                        "Registration.Account/Delete",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "c45e197f-4803-45d5-8262-f57f95afd62b",
                        "UserManagement.User/Edit",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "c4ad6b11-2747-4363-be81-a3192f5a0782",
                        "Transactions.MenuGroup",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "c558e72e-e79f-43fd-ac85-895e4198bfe3",
                        "Transactions.Deposit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "c5c14caa-b240-4322-8901-9582ba413718",
                        "Registration.Member/Add",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "cbd7f145-bada-4997-beb9-631a5df3ff46",
                        "Dashboard",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d037dcfe-db36-4de2-9f5c-10ae3feab9be",
                        "Transactions.Deposit/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "d0acf686-08a5-4019-a28e-e3f6d70f9338",
                        "Registration.Account/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d1ed98f4-b4a6-4b3f-ad1b-37457cbf7a9a",
                        "Transactions.Adjustment/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d204ec01-246a-4d6f-9e4d-329a99071255",
                        "Accounts.AccountHead/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "d22e3992-d200-4395-9cab-c8b996050041",
                        "Accounts.AccountHead",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d28e74d0-252e-408d-8fba-73bec47a6dc3",
                        "Registration.Account/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d395edfa-926a-46b7-b6f5-352ef074422e",
                        "UserManagement.Role",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d5aa84b9-8e3d-4adf-b530-6ae88be74537",
                        "Registration.Member/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d7b48f16-05dd-490a-a736-1b859e7e94e5",
                        "Accounts.AccountHead/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "d9bd0339-5533-4abb-9314-b9acb46917ff",
                        "Accounts.DebitVoucher/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "d9d83097-ffc1-4a8c-9fef-932a19cc367d",
                        "Transactions.Adjustment",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "da0cf661-cfba-49c5-a6c9-f5316a8672e6",
                        "Registration.Account",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "dca5ff12-5db0-497a-8a48-dcc2c9f2c160",
                        "Registration.Member/Edit",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "dfe6b270-f5c9-445d-be71-1fa1112d386b",
                        "Accounts.AccountHead/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "e23de0fb-fdbe-4494-b841-ea0633e2e1ca",
                        "Accounts.FeeParticulars",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "e5181df7-c846-435a-99cb-1e5a72b74883",
                        "Accounts.JournalVoucher",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "e5307243-c312-4386-80b0-8ea350379567",
                        "Registration.Member/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "e5bdda56-3ed6-406a-a41e-15745fa1247c",
                        "Accounts.FeesBook/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "e720af3d-e69f-4b56-b6fa-7139721b0824",
                        "Registration.Account/Edit",
                        "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    },
                    {
                        "e86a16a7-bdf9-4776-951a-4b6bb924eca0",
                        "Registration.Member/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "e9ce9a35-cb06-45d5-b830-693e9f42f33b",
                        "Registration.MenuGroup",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "e9ed6eac-a290-47e6-9f19-72306d2d5bd7",
                        "Accounts.FinancialYear/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "eaf5b12a-0178-41b7-a143-0ac698a4f11f",
                        "Accounts.DebitVoucher/Delete",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "eaf817d5-f8a3-4417-ad1b-952536fed79f",
                        "UserManagement.MenuGroup",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "eb772276-d4e2-41ca-8030-8b356f76cc5d",
                        "UserManagement.User",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "eb90cbc1-adbf-46c4-b1c5-fefca8bda0de",
                        "Registration.Member/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "ec6e5c5e-9380-4d72-9980-ea4c7271b62b",
                        "Dashboard",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "ec7ff40c-7dde-460d-8c43-69782d189ee5",
                        "Accounts.AccountSubHead/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "ee1bf4ad-a893-451c-ab35-3ad8001a27a0",
                        "Registration.Member/Add",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "f13bb1c7-aa7c-41c4-9df1-929a637837ea",
                        "Dashboard",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "f2692f59-3fa1-48bd-99d8-f5ffb1d53fe1",
                        "Accounts.CreditVoucher/Edit",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "f2a373d4-0b5f-4f20-98c0-3b8a58b38acb",
                        "Accounts.AccountHead/Edit",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "f2d84cd5-e88b-4640-a9e5-dd4d86a68142",
                        "Accounts.TransactionHead",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "f695a332-649a-402d-ada5-3dbb3d870cda",
                        "Registration.Member",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "f79aa92c-34fa-4519-969a-e16de9a991ae",
                        "UserManagement.Role/Add",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "f8b6ac9a-ca36-4702-8d33-c72893b00191",
                        "Registration.Member/Edit",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "f91cbc79-447e-4f2c-b2e5-c0791d97f83e",
                        "Registration.MenuGroup",
                        "b4a1c172-9fe1-47a5-9c07-276d0facd37d",
                    },
                    {
                        "f9f74ea4-be49-49cb-b72e-4f5cbb9ed9b4",
                        "Registration.Account",
                        "27f9be7e-9884-49ac-be45-a5191f1dd978",
                    },
                    {
                        "fd5eb119-0c65-476e-be30-379ef2bac04f",
                        "Accounts.CreditVoucher",
                        "1e4f853f-f596-4dc2-bf72-3f58c79a401f",
                    },
                    {
                        "ff2568aa-9b68-4e28-a2c3-c60a858c03cc",
                        "Accounts.AccountHead/Delete",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                    {
                        "ff6ee6f2-11ca-4df0-b4d3-f88721195e10",
                        "Accounts.FinancialYear",
                        "05085c3a-1dec-42ca-973b-9025b1fd0a43",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "TransactionHeads",
                columns: new[]
                {
                    "Id",
                    "AccountHeadTypeId",
                    "AccountSubHeadTypeId",
                    "CreatedBy",
                    "CreatedDate",
                    "IsActive",
                    "ModifiedBy",
                    "ModifiedDate",
                    "SequenceId",
                    "TransactionHeadName",
                },
                values: new object[,]
                {
                    {
                        "0840e4a9-32fc-4bcd-ba4d-7a84817f9734",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "bdaad283-c388-45af-95ca-60606a4c19c0",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4497
                        ),
                        true,
                        null,
                        null,
                        2,
                        "Laboratory & Library",
                    },
                    {
                        "555cf380-0b29-465e-b005-4b07a9c3f93a",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "bdaad283-c388-45af-95ca-60606a4c19c0",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4495
                        ),
                        true,
                        null,
                        null,
                        1,
                        "Office Equipment",
                    },
                    {
                        "56f22682-94e7-4fc3-992c-5bdad9d4711f",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "de7a3281-7288-4100-aa64-3f1caa03e9d4",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4503
                        ),
                        true,
                        null,
                        null,
                        4,
                        "Bank",
                    },
                    {
                        "a779e725-9d27-4f61-a3c7-06ce02a88e83",
                        "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                        "0f67a713-44ab-44bc-8ffc-46c6c5351e85",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4504
                        ),
                        true,
                        null,
                        null,
                        5,
                        "Customer Fund Deposit",
                    },
                    {
                        "e935ec45-3028-4885-8f29-2f004c59b14a",
                        "3a650e6f-643c-4ce1-960c-f475ed57b462",
                        "de7a3281-7288-4100-aa64-3f1caa03e9d4",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4501
                        ),
                        true,
                        null,
                        null,
                        3,
                        "Cash In Hand",
                    },
                    {
                        "fdf4e135-35ce-4c1d-aba1-2841c32efc86",
                        "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                        "6aaf5ab6-80ca-4e3a-9650-3ce7f7cab17b",
                        "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                        new DateTime(2026, 2, 28, 14, 56, 3, 621, DateTimeKind.Local).AddTicks(
                            4506
                        ),
                        true,
                        null,
                        null,
                        6,
                        "Customer Late Fee",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "WorkFlowActions",
                columns: new[]
                {
                    "Id",
                    "ConfirmationMessage",
                    "Name",
                    "PostCondition",
                    "PostStatusId",
                    "PreCondition",
                    "PreStatusId",
                    "ReturnToType",
                    "SuccessMessage",
                    "TranDirection",
                    "WorkFlowId",
                    "WorkFlowStepId",
                },
                values: new object[,]
                {
                    {
                        "1",
                        "Are you sure to submit the Deposit?",
                        "Submit",
                        null,
                        "2",
                        null,
                        "1",
                        null,
                        "Deposit submitted successfully",
                        (short)1,
                        "1",
                        "1",
                    },
                    {
                        "2",
                        "Are you sure to approve the Deposit?",
                        "Approve",
                        null,
                        "4",
                        null,
                        "2",
                        null,
                        "Deposit approved successfully",
                        (short)1,
                        "1",
                        "2",
                    },
                    {
                        "3",
                        "Are you sure to return the Deposit?",
                        "Return",
                        null,
                        "5",
                        null,
                        "2",
                        (short)3,
                        "Deposit returned successfully",
                        (short)2,
                        "1",
                        "2",
                    },
                    {
                        "4",
                        "Are you sure to submit the Adjustment?",
                        "Submit",
                        null,
                        "2",
                        null,
                        "1",
                        null,
                        "Adjustment submitted successfully",
                        (short)1,
                        "2",
                        "3",
                    },
                    {
                        "5",
                        "Are you sure to approve the Adjustment?",
                        "Approve",
                        null,
                        "4",
                        null,
                        "2",
                        null,
                        "Adjustment approved successfully",
                        (short)1,
                        "2",
                        "4",
                    },
                    {
                        "6",
                        "Are you sure to return the Adjustment?",
                        "Return",
                        null,
                        "5",
                        null,
                        "2",
                        (short)3,
                        "Adjustment returned successfully",
                        (short)2,
                        "2",
                        "4",
                    },
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[]
                {
                    "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041",
                    "c7c72adf-e0e7-4e8b-9d05-86674ad81584",
                }
            );

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    {
                        "2d2eb1ec-28b4-4ba0-a560-6c883b664dba",
                        "Accounts.CreditVoucher/Edit",
                        "Accounts.CreditVoucher/Edit",
                    },
                    {
                        "34377f64-394f-40b5-98f8-5115df38b003",
                        "Accounts.CreditVoucher/Delete",
                        "Accounts.CreditVoucher",
                    },
                    {
                        "438caad1-61c6-4875-8fad-5e98fe29c0d8",
                        "Accounts.JournalVoucher/Add",
                        "Accounts.JournalVoucher",
                    },
                    {
                        "48e6f858-89a2-406c-bec2-549e7c27e452",
                        "Accounts.DebitVoucher/Edit",
                        "Accounts.DebitVoucher",
                    },
                    {
                        "49e4d246-29a0-468a-93bf-ebc58ef3a4e7",
                        "Accounts.CreditVoucher",
                        "Accounts.CreditVoucher",
                    },
                    {
                        "6479dad6-43d5-4aa5-9ad9-c3d3a877f5a4",
                        "Accounts.JournalVoucher/Add",
                        "Accounts.JournalVoucher/Add",
                    },
                    {
                        "6d5c1646-6958-4f9d-8f9d-bbadbfc9c9e1",
                        "Accounts.JournalVoucher",
                        "Accounts.JournalVoucher",
                    },
                    {
                        "7623b90a-1b82-4ae9-a1ff-3e9e808ea7b0",
                        "Accounts.CreditVoucher/Add",
                        "Accounts.CreditVoucher/Add",
                    },
                    {
                        "9b39a898-fc79-4111-bcba-f518718c2cee",
                        "Accounts.DebitVoucher/Add",
                        "Accounts.DebitVoucher",
                    },
                    {
                        "afef169a-7697-457e-ab35-d2fdcc353327",
                        "Accounts.DebitVoucher/Delete",
                        "Accounts.DebitVoucher",
                    },
                    {
                        "bb42998b-0fe6-4f6e-88fd-d287350647c1",
                        "Accounts.JournalVoucher/Delete",
                        "Accounts.JournalVoucher",
                    },
                    {
                        "bca2eb59-704c-4541-84ef-7b05782eefd0",
                        "Accounts.CreditVoucher/Edit",
                        "Accounts.CreditVoucher",
                    },
                    {
                        "d9b8d8dd-8901-44ac-b746-e55ab7987304",
                        "Accounts.JournalVoucher/Edit",
                        "Accounts.JournalVoucher",
                    },
                    {
                        "e70bd9d9-7784-4cb5-b17a-bf3080b0737b",
                        "Accounts.DebitVoucher",
                        "Accounts.DebitVoucher",
                    },
                    {
                        "f1085b45-3954-4f2d-b42b-7d35f4728232",
                        "Accounts.DebitVoucher/Add",
                        "Accounts.DebitVoucher/Add",
                    },
                    {
                        "f3693c41-088a-4d2f-a1c0-86bac0e8a16f",
                        "Accounts.JournalVoucher/Edit",
                        "Accounts.JournalVoucher/Edit",
                    },
                    {
                        "f4104722-0e10-4bfb-b72a-6ed5765eb365",
                        "Accounts.DebitVoucher/Edit",
                        "Accounts.DebitVoucher/Edit",
                    },
                    {
                        "fa4e76f6-f552-4b7d-b2a2-f96cce72f8f1",
                        "Accounts.CreditVoucher/Add",
                        "Accounts.CreditVoucher",
                    },
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_AccountNumber",
                table: "Accounts",
                column: "AccountNumber",
                unique: true,
                filter: "[AccountNumber] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_MemberId",
                table: "Accounts",
                column: "MemberId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_OrganizationId",
                table: "Accounts",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AccountSubHeadTypes_AccountHeadTypeId",
                table: "AccountSubHeadTypes",
                column: "AccountHeadTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ActionGroup_OrganizationId",
                table: "ActionGroup",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AdjustmentItems_AccountId",
                table: "AdjustmentItems",
                column: "AccountId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AdjustmentItems_AdjustmentId",
                table: "AdjustmentItems",
                column: "AdjustmentId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AdjustmentItems_MemberId",
                table: "AdjustmentItems",
                column: "MemberId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Adjustments_OrganizationId",
                table: "Adjustments",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AppModules_ParentModuleId",
                table: "AppModules",
                column: "ParentModuleId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalHierarchies_NodeId",
                table: "ApprovalHierarchies",
                column: "NodeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalHierarchies_OrganizationId",
                table: "ApprovalHierarchies",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_OrganizationId",
                table: "AspNetRoles",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MemberId",
                table: "AspNetUsers",
                column: "MemberId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_OrganizationId",
                table: "AspNetUsers",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DashboardDetails_DashboardId",
                table: "DashboardDetails",
                column: "DashboardId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Dashboards_OrganizationId",
                table: "Dashboards",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DepositItems_AccountId",
                table: "DepositItems",
                column: "AccountId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DepositItems_DepositId",
                table: "DepositItems",
                column: "DepositId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DepositItems_MemberId",
                table: "DepositItems",
                column: "MemberId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Deposits_OrganizationId",
                table: "Deposits",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_FeatureEndpointMaps_FeatureId",
                table: "FeatureEndpointMaps",
                column: "FeatureId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_FeatureModuleMaps_FeatureId",
                table: "FeatureModuleMaps",
                column: "FeatureId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_FeatureModuleMaps_ModuleId",
                table: "FeatureModuleMaps",
                column: "ModuleId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_FeatureRoleMaps_FeatureId",
                table: "FeatureRoleMaps",
                column: "FeatureId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_FeatureRoleMaps_RoleId",
                table: "FeatureRoleMaps",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_HierarchyNodes_OrganizationId",
                table: "HierarchyNodes",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_HierarchyNodes_ParentId",
                table: "HierarchyNodes",
                column: "ParentId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Members_Code",
                table: "Members",
                column: "Code",
                unique: true,
                filter: "[Code] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Members_OrganizationId",
                table: "Members",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationFeatureMaps_FeatureId",
                table: "OrganizationFeatureMaps",
                column: "FeatureId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationFeatureMaps_OrganizationId",
                table: "OrganizationFeatureMaps",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationPaymentRules_OrganizationId",
                table: "OrganizationPaymentRules",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationSettings_OrganizationId",
                table: "OrganizationSettings",
                column: "OrganizationId",
                unique: true,
                filter: "[OrganizationId] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_AccountId",
                table: "PaymentSchedules",
                column: "AccountId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_MemberId",
                table: "PaymentSchedules",
                column: "MemberId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_OrganizationId",
                table: "PaymentSchedules",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_AccountId",
                table: "PaymentTransactions",
                column: "AccountId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_MemberId",
                table: "PaymentTransactions",
                column: "MemberId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_OrganizationId",
                table: "PaymentTransactions",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_PaymentScheduleId",
                table: "PaymentTransactions",
                column: "PaymentScheduleId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_TransactionHeadId",
                table: "PaymentTransactions",
                column: "TransactionHeadId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TransactionHeads_AccountHeadTypeId",
                table: "TransactionHeads",
                column: "AccountHeadTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TransactionHeads_AccountSubHeadTypeId",
                table: "TransactionHeads",
                column: "AccountSubHeadTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlow_OrganizationId",
                table: "WorkFlow",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlowActions_PostStatusId",
                table: "WorkFlowActions",
                column: "PostStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlowActions_PreStatusId",
                table: "WorkFlowActions",
                column: "PreStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlowActions_WorkFlowStepId",
                table: "WorkFlowActions",
                column: "WorkFlowStepId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlowStatus_OrganizationId",
                table: "WorkFlowStatus",
                column: "OrganizationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlowSteps_WorkFlowId",
                table: "WorkFlowSteps",
                column: "WorkFlowId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlowTransactions_OrganizationId",
                table: "WorkFlowTransactions",
                column: "OrganizationId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ActionGroup");

            migrationBuilder.DropTable(name: "AdjustmentItems");

            migrationBuilder.DropTable(name: "ApprovalHierarchies");

            migrationBuilder.DropTable(name: "ApprovalHierarchyUsersView");

            migrationBuilder.DropTable(name: "AspNetRoleClaims");

            migrationBuilder.DropTable(name: "AspNetUserClaims");

            migrationBuilder.DropTable(name: "AspNetUserLogins");

            migrationBuilder.DropTable(name: "AspNetUserRoles");

            migrationBuilder.DropTable(name: "AspNetUserTokens");

            migrationBuilder.DropTable(name: "BlobFiles");

            migrationBuilder.DropTable(name: "DashboardDetails");

            migrationBuilder.DropTable(name: "DepositItems");

            migrationBuilder.DropTable(name: "EntitySubscriptionSettings");

            migrationBuilder.DropTable(name: "FeatureEndpointMaps");

            migrationBuilder.DropTable(name: "FeatureModuleMaps");

            migrationBuilder.DropTable(name: "FeatureRoleMaps");

            migrationBuilder.DropTable(name: "FileUploads");

            migrationBuilder.DropTable(name: "FinancialYears");

            migrationBuilder.DropTable(name: "GlobalIDs");

            migrationBuilder.DropTable(name: "IdGenSchemes");

            migrationBuilder.DropTable(name: "OrganizationFeatureMaps");

            migrationBuilder.DropTable(name: "OrganizationPaymentRules");

            migrationBuilder.DropTable(name: "OrganizationSettings");

            migrationBuilder.DropTable(name: "OrganizationUsageStatistics");

            migrationBuilder.DropTable(name: "PaymentTransactions");

            migrationBuilder.DropTable(name: "RefreshTokens");

            migrationBuilder.DropTable(name: "WorkFlowActions");

            migrationBuilder.DropTable(name: "WorkFlowTransactions");

            migrationBuilder.DropTable(name: "Adjustments");

            migrationBuilder.DropTable(name: "HierarchyNodes");

            migrationBuilder.DropTable(name: "AspNetUsers");

            migrationBuilder.DropTable(name: "Dashboards");

            migrationBuilder.DropTable(name: "Deposits");

            migrationBuilder.DropTable(name: "AppModules");

            migrationBuilder.DropTable(name: "AspNetRoles");

            migrationBuilder.DropTable(name: "AppFeatures");

            migrationBuilder.DropTable(name: "PaymentSchedules");

            migrationBuilder.DropTable(name: "TransactionHeads");

            migrationBuilder.DropTable(name: "WorkFlowStatus");

            migrationBuilder.DropTable(name: "WorkFlowSteps");

            migrationBuilder.DropTable(name: "Accounts");

            migrationBuilder.DropTable(name: "AccountSubHeadTypes");

            migrationBuilder.DropTable(name: "WorkFlow");

            migrationBuilder.DropTable(name: "Members");

            migrationBuilder.DropTable(name: "AccountHeadTypes");

            migrationBuilder.DropTable(name: "Organizations");
        }
    }
}
