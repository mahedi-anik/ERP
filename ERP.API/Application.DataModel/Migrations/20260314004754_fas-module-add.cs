using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Application.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class fasmoduleadd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Members_MemberId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTransactions_Accounts_AccountId",
                table: "PaymentTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTransactions_Members_MemberId",
                table: "PaymentTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTransactions_PaymentSchedules_PaymentScheduleId",
                table: "PaymentTransactions");

            migrationBuilder.DropTable(
                name: "AdjustmentItems");

            migrationBuilder.DropTable(
                name: "DepositItems");

            migrationBuilder.DropTable(
                name: "PaymentSchedules");

            migrationBuilder.DropTable(
                name: "Adjustments");

            migrationBuilder.DropTable(
                name: "Deposits");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropIndex(
                name: "IX_PaymentTransactions_AccountId",
                table: "PaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PaymentTransactions_MemberId",
                table: "PaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PaymentTransactions_PaymentScheduleId",
                table: "PaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_MemberId",
                table: "AspNetUsers");

            migrationBuilder.DeleteData(
                table: "ApprovalHierarchies",
                keyColumn: "Id",
                keyValue: "54606759-7630-48fe-b12d-2571ef98fb5e");

            migrationBuilder.DeleteData(
                table: "ApprovalHierarchies",
                keyColumn: "Id",
                keyValue: "8d492eb9-7d90-40f8-a31e-ccc057551a84");

            migrationBuilder.DeleteData(
                table: "ApprovalHierarchies",
                keyColumn: "Id",
                keyValue: "a4b72655-632a-40a1-be08-5d58d7410e8c");

            migrationBuilder.DeleteData(
                table: "ApprovalHierarchies",
                keyColumn: "Id",
                keyValue: "c879227d-287a-48db-a720-60121fabd1e3");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "05085c3a-1dec-42ca-973b-9025b1fd0a43", "149fa584-2075-48a5-9b00-e608773d0cf7" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "27f9be7e-9884-49ac-be45-a5191f1dd978", "7c62852f-659a-409d-a715-2be118e153c4" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "b4a1c172-9fe1-47a5-9c07-276d0facd37d", "9cc30b17-8454-4afd-9dc3-c0b2885df895" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "e33e6fa1-0323-46ae-869a-105bd1753359", "ed4c47ac-fbc0-4eb6-a110-79e3d2785159" });

            migrationBuilder.DeleteData(
                table: "EntitySubscriptionSettings",
                keyColumn: "Id",
                keyValue: "48e25718-d5d0-4b8b-9386-c1e2ce9bd2a7");

            migrationBuilder.DeleteData(
                table: "FeatureEndpointMaps",
                keyColumn: "Id",
                keyValue: "a5fea59a-b78b-45e2-a527-8329093e5796");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "00d1c479-6a87-481f-a8bf-6b15f5578c12");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "02c3c9c5-bdc3-45c6-9c3a-9ee8f3b998ac");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "05900d49-ad4c-471d-98c1-6a72d3ffd48f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "062f8dea-ea67-485f-8211-3d90d819986b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "096c0e26-11c7-43fb-ac80-e08dc699acc7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0a822e21-d36d-4d2d-aab1-a50a99888e49");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0db4e2cc-e40f-488f-be92-4166880b0b70");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0dd46f6d-dfee-4b51-ad4c-17c0d1b34240");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0eec3e64-c362-4f6c-b221-7c9a5ea85336");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "13cd1e7c-5f5a-4a13-9375-c8007f7d29b2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "15010390-5e74-497b-b689-c7df66088ff7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "178765ab-6470-46d7-99df-051c26b2b8ea");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "18f25763-3c75-4924-9848-b9527597b1ec");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "19c02cec-f2a9-458d-a8ed-ce30e5270a00");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "19d7cf47-d34f-41ef-89b0-500c5a893b52");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1aa34fe6-503b-4b04-939f-7ba86674a196");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1c6aae60-fa9b-4eeb-89b4-11a544757d41");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1cdb9715-e793-4677-8542-a6ee7bbd858e");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1eb88165-66ba-4f2d-830d-8eda44e8ba90");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "20fa0183-32b5-4c54-bd07-1338c1907752");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "236045a2-e2e4-43d3-8f14-bafe2baac26b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "2632e58b-ac56-4e9a-bfb9-d7ffa3dbbdbb");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "26cbf880-5620-4ad1-b95b-2cf523548785");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "2e21203d-8f47-46d2-9bd6-34aef5f3ef41");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "2f5bf18c-7dbd-4ef7-b96f-0ff4614c31fe");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "320c29e7-cb7f-4697-8f6c-ba86fa070abc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3244e721-e95c-498a-8943-1352f81b46e1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "32588f96-f79d-4f86-bd49-988344c95a4c");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "35120875-14ad-410b-9b4c-7c276b86e661");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "35865800-bfe8-4496-a9fe-ac92e3ef946b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "366bd02c-109c-4c8d-b230-7871742df4b8");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3a376b41-7ef7-4724-bac5-43b9c84901c3");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3ac532bb-535f-4533-a4db-51ed67a35668");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3b885ca3-236e-47b5-9ceb-3151feb45cd2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3d71e0d9-ba22-47af-9161-dec8c2c4a61c");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3dc94339-644a-432c-96c4-8256d47af3d4");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3e7ae25c-116d-4eee-ac0f-7ed1b51472ff");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3e9963a3-4484-48e2-ad8e-9baf81e3c317");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "417a7b73-18a3-4a27-9180-eba65eda78ee");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "41cc1b69-658f-4161-a8f2-aaf0e77dff96");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "45e0055e-6ae3-4fb2-a981-de9fe0432d85");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "45ff1baa-5173-435b-8d59-6d4b467bee96");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "49200387-8c0e-4837-a5c5-3ae20bc29723");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "4e03f590-7072-4669-b36c-18898e3868c0");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "4fe0fe41-ac97-4b6c-ab48-42450cabc5e9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "53223a46-f070-4c09-9120-601ea4d16fc6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5540f3ca-3741-4fa6-bb72-e7ffd9f8ac4d");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "58b3ecb7-ade6-4327-af1b-0c18ec2adc99");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "59909da1-1dc2-41c7-91e3-a744ca967c9f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5cd0d31b-f0b4-4ba4-80c5-70c7fa8dffee");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5f7d1251-ea8a-472b-8b46-a33e30504b2f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5fd4a07b-4299-4cd3-8a24-4213834b69f6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "612dbec3-0d89-4f38-9d66-5f855a1bf516");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "619dcaaa-d271-4ec0-a03a-bdd98ce08aa7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "633fc69e-893b-45a5-95af-4d1500cfd57e");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "64105a93-5b8e-4fd1-a3db-b1685e926e37");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "658f4ab5-cd0e-445e-a435-487f954f7042");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "65a3687c-9bf1-4c96-8677-db5011e6cbf1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "675f6b4e-b099-46b6-a07d-78032077213a");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "678cab23-8e88-4cad-a483-aefdb2c20832");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6812bfe6-485b-4306-a360-3a6245061750");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "692440ae-b6b3-4be1-9c8b-45e46d0630bb");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6a27b7bf-4b5a-43b9-b221-053d1e4bba77");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6cd14771-ffa9-4970-82ba-a33d8af6aef9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6d2e9eec-8ef2-496b-9125-0257b86f5b1b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6f4a159e-bf9f-4603-93a7-19ced6898895");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "717619cd-58ff-4a7f-9d9a-c90c7156099f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "72d8ac3b-674e-4ea5-b91c-a021adffa6f2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "74514dd9-f4d6-4b5f-8807-3c3b6288f87d");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "758b35ae-9db2-43a0-a678-44b04c71f723");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "76905eb0-46c4-441a-a40f-c58865792ba0");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "76deff63-158e-4bdb-bd9f-b99be2707ba7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "78ca3190-86c3-47a5-a927-73b2e4749a12");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "7d8f8ba6-b315-41db-ac2f-c7f08fbc825a");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "7ea441e9-8cdb-4c97-bb01-6bc02ec6a439");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "7ff1ded8-d9eb-4d17-a06f-281759c71e2a");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "83ca90cc-b979-44da-8547-cc7a5b113251");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8ad0e7af-181a-4749-80d0-d7d07a1eab00");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8b345e37-1bf3-4217-8ceb-0fa9c9580b25");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8b792d58-7fd1-4199-b87e-16c75b224869");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8e9a6f68-91be-49f6-b613-12d7837b6b74");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8efbb914-9f79-48bf-bbe8-b2ba096d4503");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "90767bc7-9615-41d3-91e9-0ea1e35d2c03");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "91684176-762e-4688-858d-912af98e34de");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "92bc2ccf-2d4a-4953-8bab-9a11244d9277");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9c59701c-c276-4b17-bd58-ea1a3cb3269b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9d5bd5d8-4b66-4968-9c77-322a09d2f4ba");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9dcd7349-727c-4dfe-bd81-bead6e5e5057");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9f88c2d3-4375-4fff-9d89-aecee6167f26");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9ffe9092-022c-4181-91d2-9022924b70b9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a0b16d0c-c7e6-4ea8-bc9e-5e91ad9b3dc4");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a36894b5-a176-40c2-8582-1cd5a87852ed");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a4d4b159-b221-4c57-9baf-88734f564a5b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a5e364af-71f9-4110-8334-5be96a80abdf");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a72a3b5a-2162-44b0-9a93-ab7f948c12a4");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a9712b2f-e0be-4562-ad6e-20026ec45238");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a979aa08-4d30-4f84-a41a-57ec4bb7e5ed");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "aa95641f-ca67-4920-a35c-570d2dbdec5f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ac37a401-16c7-4dd3-96d9-294c3a40ee3a");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ac40c5bd-b104-4d4c-af7f-7d5372dd0e09");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ae3c7a38-8c4b-4cab-9787-6b1034d750be");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "aea75fac-10ab-479a-b4a7-44357318c67a");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b1da4dc7-f463-4065-a5de-ec821c794cf6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b36ec3bd-9aac-4bdc-b320-96a6c51234c1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b3875748-5de0-4379-9919-0f886b3b66b0");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b4e5ce5c-feae-4def-bf40-f6b98683de52");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b824d4ef-874b-4e78-8356-95b4c2639bb9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ba029e95-8a31-4df8-a163-c529f3df8ed3");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ba9031b7-74f6-4657-b7ec-b07b5db1eee3");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bb466f5a-5b0c-4749-b99d-1cf03cdd77f7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bb7ea1e4-efc4-4a74-81a2-87c1c80b9702");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bc4eac93-b564-4ff2-88ed-847c0b9ba21e");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bd91d769-4c41-45c3-8034-12c69cc6236b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "be965386-daa2-4d01-80ec-a84c2bbfc003");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c2dbe8ec-bad5-411a-83e5-0f2b44871d5d");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c489c8ad-5171-4f63-a404-c8e8ec8aa2b4");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c4f1b2c8-0aca-4409-8fa7-b6fa03492072");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c4fd6fb8-817d-4b7c-8f94-af6067d577c3");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c79857d6-6d03-4f90-8286-029c77f0ab02");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ca8ad232-452e-4166-9856-316e75d153f2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ccc43679-e709-46a2-a310-01629e8e3af1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "cd68a613-d17f-44a0-9784-70e94ab7a1f5");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d1e33389-6ce5-4b13-93b0-2a1215563568");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d345badb-f09a-4d44-bebe-99f91cb2e373");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d71d1143-618f-4b7a-a328-592f5dc96467");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d95ca898-64c6-41ed-96f6-4620930efc2f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d9f8b8d4-6f2d-4d5f-a988-811114e23ffc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "da70df04-0bc9-4b30-9ccf-1afdc84be7ea");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "db48c944-a72e-4fd1-bde5-e6824db1c1a6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ddb430a2-6666-497a-98bc-6c2abfca8121");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "deab8d25-9e13-4e90-942f-b200f8a2027c");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "dff3e33e-faad-4fe7-84a9-bcb8ce0ff07f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e029c578-22c6-4250-bd35-e61621ca3ff6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e0d48872-486c-4a3d-9d8f-01ba0cd2b232");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e17f9d06-e7a6-4e77-ba70-92e976a53a38");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e35a6129-5ce6-4044-80ea-32da275129e8");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e575d8f3-795a-45d5-bf3c-124c17c5ccbe");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e617679c-ec06-40aa-a1ca-01b842195c81");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e6d2f95f-5bb9-4444-ad78-ea7ffdab6281");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ebeaa6f5-7c21-4991-9106-d6b68b3d96f2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ee671c2d-eda6-4408-bdf8-91a7309fff40");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "eef4d58b-0ef5-4f9b-a7f4-4277abe61a13");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f02831ea-c3cb-4460-8565-1333eac1e068");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f0d72bf2-fad5-4ca3-b332-83a2235a078e");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f30097bc-7aca-4658-b939-8ecbbeb4b51b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f332d0c8-8ea8-489a-993e-61305b5350ef");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f3e4f92d-5599-428d-9dce-ed8915a411d1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f44eb222-cb04-4d74-ba16-7a72a6b74323");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f7aa4681-b896-463f-9502-b2ad6cefa431");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "fc5c7687-4088-4ec4-a9be-f521d85e9bd1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "0053b8a2-14e3-49a6-ba70-a0c13a3b1582");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "01035486-85de-4026-8c83-fcb5de8bbbf8");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "014e7c8b-8db7-45da-b5b6-dd7090d258fd");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "03433c4e-f0ce-4756-9084-1787261331da");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "034798c4-5182-4ee8-a7d3-ef649f6fb04d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "03b85616-0f75-4d12-8ff6-5f1aead0dbcc");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "04afadac-5b83-4717-9b32-14b175acb5c1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "0547c68b-8ed8-4da0-ad77-2e28fc49bca0");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "09f4170f-0337-4d7e-af70-1fae0d78ca5a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "0a6da60b-bf27-4aa0-9308-5c8e39e0cd3b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "0d6dbd80-7268-41f6-8198-0618fa30714b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "0e5f3f18-c8be-426a-9b1e-43a11d565338");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "0f92bb73-58a6-48fe-88a7-fd23c1f321f1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "13822826-ad7a-400f-8a13-968df2fee1d3");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "139694e2-7eb7-4651-823d-f22947d9d928");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "158d6df7-b00e-4e7e-8008-0d8610ae75f6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "163ecd43-ec1a-4874-a9d5-cec5d1c683b3");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "1793fcbe-8dad-46c3-91e7-7baef7706e96");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "1ea64cfe-a28e-46d0-9dee-771824f72740");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "1eafd152-bd6b-4e6d-933c-30d03ee7c49e");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "1f7689be-4bf0-4389-a3af-d4d876c4bec3");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "221cf505-2acf-4641-a028-b31c3a649706");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "22852d7d-fdaa-408e-9717-464085c0ae07");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "22933be7-cd3d-489b-9993-e7a3e206dbd1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "22a4a94b-fff8-4649-a098-99bac4200c5b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "22f0344f-f5b9-4c83-bff9-c5c7324d8c1a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2382c535-c90d-463b-9145-fd45c907dea7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "23f63dff-d6bf-4ac5-9433-2db0a1221f6e");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "24e7868f-a68c-4434-b065-7ad45e682750");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2528d00e-aee3-48d5-a47d-186e343c1b7a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "28df26be-0fdf-422f-a7b1-9d781ab4d9f5");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2a6ba3c5-a1bf-44d3-b814-0e4d9b98c423");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2ba47656-67a7-4971-b991-49375e2d55a0");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2d89912c-9f0a-47ea-ba96-ff9272373d52");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2de2f8bc-a234-4660-8d47-59a1e5713009");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2e54aa1a-fb7c-4ec6-828c-c03651bae91d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2eaef94b-09c5-49db-85b2-59b9bb70a9cb");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2fe5689a-855b-4bcf-934f-9c61cb0c37a2");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "3011a26f-7718-41a0-a763-214d38e88e6a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "314d5b2b-1fae-468f-a778-2420112be0d6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "31fe4bf5-c70e-492d-81f2-418a113ccf70");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "355d9856-54b3-4fa2-922d-0cc0805e329a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "391a9895-b0cf-4f1e-ae01-fef05c199726");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "3aef9f28-9bae-437f-9601-20f25e3c24c1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "3c7b4b97-6a03-40b3-be7f-c3db2598ce76");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "3cac9e47-f90e-4529-8e25-47ad97226446");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "402c3382-d71e-4084-aa60-9617a716f21b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "40ca7586-9d94-49ed-86d9-d758757ca97d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "42688757-0b23-4128-8476-8548ce017337");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "44d33ccf-10fc-4b7b-846a-e345913f3185");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "45ca970b-0564-46cb-9191-5ca16b73c23d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "48b0a9b3-24cd-4e63-87e2-5d2be06ea909");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "494c1c37-c962-48c7-930c-3f121cddaeb8");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "4a8ff118-8292-4303-a2dc-5e296bf901bd");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "4ad09883-0313-49b6-869b-fdbca4a06133");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5011882e-db0b-4606-96da-510c5c0590aa");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "507934a0-52ef-4ad4-9579-4966598e312c");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "50d034b4-c5aa-46b1-b984-ec97e1b5d5b1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "52ad3e8b-d486-45c4-9c37-65c1922a1196");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5348dd9b-ebbc-4d62-a3cd-21b3096bfd80");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "54ff7198-adb3-46f4-bb7c-9c0101b7ffe4");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "571771c1-4785-4646-ae24-5a2b441fd372");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "57387ce5-8a3d-4a6c-8d87-bdfe8d169758");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "577c747c-15e7-40ef-ad77-8bea626764e1");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "585ee34b-e495-46ed-9193-43bf862ce003");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "590d01c4-5498-41d0-97fe-b99fb88a4ff7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5935c01f-8378-45a1-a778-54d02bc49264");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5a66dd2c-d7e7-4b90-9275-7f18db5b0cad");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5b9b49a8-bc18-4b21-b773-bcaa92450f49");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5ced4a75-96fe-47d1-bced-2f4110953835");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5dc02477-0f8f-4307-88ac-c516b594aaa7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5e066eee-68ae-461c-8429-d22a009b87e2");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "62726858-6a0f-4f0b-b646-72e83f25934d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "62cb860b-09aa-47d8-b88b-1ccb6310d573");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "62e000a3-88a3-4d26-927c-7613302a46a2");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "64205f37-0306-470a-852c-d3b716b50c3d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6523623e-ae6e-4952-9314-a512cbe8a378");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6979aec1-0386-4cb0-ba10-8c0bd979a082");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6a7d660b-fcd7-40d1-a9bc-a64d0b070a10");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6b1429ab-a003-4d55-a2aa-f9fb11f0f04d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6b4b53e3-72bc-42e4-b2d8-cba76807760b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6d850b4a-9312-4d21-aab3-5f1496be22a7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6d8a683e-064d-43c9-8f8e-69c7304eee66");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "700906a9-1365-4003-bdb5-9b853b7d394f");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "712d820b-ad59-4411-9f3d-5689123bc169");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "72634e29-e42a-4e74-9dcf-d32822624639");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "72a241ec-e78a-4dd0-99c8-9024b5a7e6df");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "73695f44-aefb-4247-9190-25b894a21d40");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7540f448-fe61-4870-b0c2-d454a476a7dc");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "762b9c87-fdb3-4639-9840-e13beb909185");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "768d0102-cf44-483c-a00d-390e862b552b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7751af71-bf9a-4ade-8496-09df81644cc0");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "781c9613-ccb0-4d61-be30-01a988ae8ddf");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7870a531-1d64-422d-9811-229c11b44d0e");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7a142563-e168-4354-9c50-c6aa328b317e");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7cf77da5-fc49-4dcb-b7ae-333808eb36d5");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7d68c827-1a9c-4cd1-8ebf-e6023d0afc55");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7df62f4e-78d0-4d36-bbfe-917ceef32368");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7f704cee-cee2-4318-867d-0a5ff95c37ef");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "80ad0c5d-f580-4410-a7f1-63c0796ef086");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "813b10b9-ec64-48e6-b842-734b4807c3c7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "81d940a1-fbe9-4db1-9f0b-d45124144865");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8388246e-b065-441b-aed1-fb39b68cf127");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8408d992-4cb2-4726-873a-bb214e792bc6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "871be342-883d-4c76-93f8-9fdecedc6d31");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "895fa20e-d503-447c-8fb0-9a7aea752970");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8ad6d419-4ecd-48b6-981c-7daf0cfdb280");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8ae6bad4-dab4-4fe1-8142-77eb42062647");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8b3a4957-cc66-4b01-be2e-a27bb839903a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8d14ffad-deb6-4445-aa57-21901a4cc84a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8e31f1ac-2697-4e7f-a927-1c80567e4276");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8e6fd04b-dc79-438c-829e-87a6514b0f54");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8f4a3b0e-661b-4cd2-b8fc-4996a1e9b157");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "91151bfb-bbe9-4642-81a0-eecd4a9b9609");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "9260b7aa-4eab-4576-94a7-d2ac2bfc83c3");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "970c05db-c707-44e1-a21c-7d4ffcad19c8");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "99b88df2-0e47-416f-81d3-489de626ff40");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "9a2449e8-1f6c-401a-b813-940c4088f1ce");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "9d54a926-0a3b-4a8a-aff9-992f5de57e05");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "9dccf9ec-2e54-4745-8542-cee36074864a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a037014b-68a6-43ed-8ca1-dfc26556f447");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a070fb1d-a647-4491-b0bc-199bcaa28824");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a26baf84-bf81-42c4-9e6d-df97dd71b4f7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a512d735-ef36-4f2b-a802-2d33ce2edaee");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a576f4ac-90d7-46b6-abbf-24176834f501");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a5a9cbdc-c724-47ac-ae77-fde82716b45c");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a77778a8-6559-4a86-a8bb-75abc4d3b6d9");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a7b230b2-5878-4f57-a0b2-e838d4713313");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a7c8a88a-ab7d-443b-a08a-d309055195f6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a87efd22-932c-4f0e-bc9c-6eedcb6e6355");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a967eec4-168c-4f1a-84be-a02726bf475d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "aa3ba9fd-7008-4a34-b51e-3c81b90d29cd");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ab96ce68-a02e-4b63-ba83-73a7bdc332ef");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ac01d347-009b-4a85-bfca-24266082cd23");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "aea456d5-c1dc-426a-aec0-dadb5b243857");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "af0fa636-bb20-4fb6-a140-1d6c13747425");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b3a8b8f9-3ee6-49b2-9ca5-1e9879b4a686");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b4490fd9-e5b1-4b72-82f6-f4f7158e6abf");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b4d9f93e-a0b6-40fe-9b40-0a01f0b75992");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b54b865f-b243-43ec-a21e-bfcb2e59646f");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b6154821-1543-418c-8ccd-3ecad1f813ce");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b6aefb73-6582-4750-8fee-1b19849fcaf6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b748c88c-e43d-450c-899a-53b6d95cb486");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c1ed1415-fa36-4262-a97a-81db182e5dfd");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c211cd67-3e2e-455a-9593-21f839ac965d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c2b5426c-8bd7-4f3c-b478-1e4a64764533");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c493c268-2ea8-4aa8-a36d-c1dd224fbe0b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c6f4fb09-7174-41d2-adfc-cc30878174ec");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ca172bd3-1f11-4fab-9de3-6e99c22bb756");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "cb908833-932d-4084-8fa4-2fef98000ef7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "cc294cc8-e486-4126-aa64-c89ef62afe74");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ccbf296e-0803-4666-b00a-6cfbbc3f316c");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ccefcf01-ce0d-40ae-80e6-7e9788207329");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "cebf7edc-f676-47b1-844a-2a6ca96c16b8");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d0605dd9-af4e-40eb-9da9-4ff6009b045d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d157ecc9-22ee-4848-a9a0-f3b08a9bcdd5");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d168cc7c-62e5-4d36-b364-84a920ca093f");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d2750b82-f08e-4da0-84de-a822fd51bd97");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d2c64d9d-3b69-4797-9704-d77b16231443");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d4bd2286-d517-4d81-9c26-2707bcc210bf");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d4e14619-d610-4c61-8c05-2a9eea796e31");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d54a2807-8c58-42b0-9987-179d9c5b2d0b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d667398e-ffb8-46b2-8d19-8696b6d9813d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d76d98a7-d1d0-41b5-a8ca-8e335c2a3a26");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d93748ea-cf7d-4887-9674-3a746e01f0cf");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "dcbf9f65-d408-47a6-9312-fa859b0581bb");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "de369314-fea5-4b31-9141-8183f156de00");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "df539bbb-ac49-42a9-9282-7c38572d3d8a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "dfcc3558-7f6e-479a-b159-74bdae4f374a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e23d72a7-fb15-4c88-8abe-c78a911bdd65");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e2e06b7e-b856-4edd-b94a-4ac3cb4e89a4");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e665e6be-3023-4bb2-9cb3-d41f208ae8da");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e77736c5-f861-42ad-8233-7f457176d9fe");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e825a38a-0a5c-4f2e-97fe-80e2a115bff6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e8cf8ec1-7217-48be-9acd-48cef76f754d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e96f7ca4-62a2-44e5-bf7d-477f5e985f50");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "eae3a526-61c6-4158-b7dd-66e1230ac935");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ebe6e38d-d164-46c4-86d0-cdb2a72fce81");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ee38156f-3794-43f9-88c0-991452e77ede");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ee53a7e4-d003-4bdd-bd7c-e8385114135b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f05295d6-4a94-4def-b8e6-797105301627");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f22f0b9d-f619-4236-bd79-1d59f0a247ec");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f2323eed-34f8-4ae5-bb0a-dd402673c127");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f2d0769f-c8ef-4435-a1e7-49f6ab286ccd");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f43ac081-d3fa-4c93-bb56-3c4893ae9fc5");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f515a762-59fa-4ef6-bd83-f5d9359e93c9");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f822ad05-38eb-436f-87e9-9d43a1e67a74");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "fa72ce9b-836f-4424-91eb-ca96c6966a9a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "fd7acf2b-e2bb-480d-9034-e3801ddfed0f");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "01d1857a-140e-4d99-a489-045f33042dbd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "025c7b08-6d7e-42f7-bb7a-17b84c758a17");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "05a89d3b-b6dc-4132-bd28-c23b4f792685");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "073dbb9c-9e1d-4161-a87d-1479d4866ead");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "09bd85e8-df70-40e6-8d4c-b56c012edd4d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0a4b5d05-f196-4a82-b8c7-69fccdcd08be");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0bb444f5-aa44-4bbe-9f92-1227cabb173b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0ccf2f4e-e392-464e-b948-f6de4acd5600");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0d2ee294-2251-4a9a-9395-e50d6f091586");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0dc0caf9-5db1-4a81-9d64-6b390cf7364e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0e6e20e0-27e2-492b-931b-87797b4873b0");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0eb85098-4c88-49a9-9757-de095c15aa08");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0f0f6fa7-17ff-4948-8a44-58c9029bbe15");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0fb3abd8-2a9f-4e06-ab27-2c9058bacebc");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "107699a1-605a-4859-ba99-92e09b16732f");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1129de7a-d35e-4215-9485-8962a8c34154");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "14d1fb45-5792-4a63-8915-d7e8b839402c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1567e917-ec6f-40a6-a068-ab08bcf4a5fd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "16e1b253-83bb-4148-a972-1e5e9065fbc9");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1805bb40-633f-4f2a-a522-38366e24d70a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "191a5e09-214c-4feb-a897-67118771a4af");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "19c3e547-db0e-438c-90c9-5b8c843d6005");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1a5614a9-6fd4-4443-ac65-496fa599d866");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1b117952-7a99-4ffe-929d-3ce62423294b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1ce0f58e-2f7e-45a5-8c78-71ab9ad0d7cf");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "20423f7d-4333-49a2-ae4c-196077e6cd63");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2157ba3e-3aa5-411f-9a46-c6980b2d3cd4");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "236f6524-6573-4fb2-9a3f-10d6e36d33cd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "23e75d01-a6d2-42ea-ac9f-b0666bfa7db4");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2410ab9b-a56f-4604-9d3a-8daebaabaace");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2458a365-9ba3-4f32-8215-b160a4a85c50");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2551f9f0-7020-4413-951b-c2aa831c8b25");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "26159d81-0ff3-47f5-9d50-5aa3c4f4c25e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "26497a30-61fd-40e2-93c9-0901814759ed");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "26bd95c2-3e53-49ad-81c3-dd65f8bfbd84");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "28cac056-2ba1-4bf8-9745-fc2624bb4758");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "291e6dc7-d544-42b5-9e8b-9b6269e53c65");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "292076bc-f7b3-4654-8a43-99432d87f144");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2b92621e-6e20-41fd-94b2-c9d5aaff25f4");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2e2b9527-b80f-4928-91a7-298c154d0d30");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2f54453e-0633-4ad7-9dd5-ffc5dff0f41d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "318080fc-043b-42a3-8763-c553ca3d5937");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "33cad4cd-79f1-4b35-ba00-5a4cf5e43f47");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "345cbc6a-f3a8-4219-bb02-03a53e765c47");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "34d94315-4fa9-4a9d-b4c5-b2f50aa77771");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "36a52c2c-affc-4ab3-a094-443f141c92a2");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "376b5f27-ab7b-4399-bc40-3596710107c1");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "397ceba8-e8f2-43ee-879f-129c63105f83");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3b0788fb-1f87-4e75-96f3-b3555c612788");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3b1c8ddb-80b4-4c9a-9486-2a19be798368");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3c352d04-27ec-459b-aab8-0fa46349a3de");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3d3cd7fd-3a71-4e57-96c6-74592ed38942");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3d3df989-b50d-4e9d-8bee-a6a8e89a6f02");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3d82caaa-c155-43a2-9f96-43cab2d2fe2c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "40f02273-2283-4aa1-8a63-4cce72483510");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "41bd41da-dcf2-45bb-948d-155c84c81ca8");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "41cc7820-9377-4229-b461-dd871d16f301");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "41f93ba5-5d83-4d9a-9a2a-c4fe2b0a0f47");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "420e92be-287f-4653-9bba-60bfd94e11c8");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4225ea35-c695-46f3-8900-0c8a591fed25");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4360575a-6fd2-44aa-82dd-3ca6b189840d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "449fcda0-4624-4eba-9a5f-ec3ffa271489");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "44c0df4d-e4da-4216-ae02-d212738b2fba");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "457c4a18-1a6a-49e5-ac5c-afff9614aa90");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "45dc8b01-a96a-4d16-b002-9472844ebf87");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4704131b-8ce1-4dce-9c59-e1f7d5ab407b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "47100fc6-d773-45d5-a487-22268249d2d6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "48f9d933-929a-4d99-b22d-71df0e6fe78d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "49503cf6-c66e-4825-b3ce-788a66e66d20");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "49608877-7079-4ee1-92c8-311442a626d7");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "49b50baa-cb5e-4c37-a1bb-e4a7b7768858");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4bbe5be0-6a3d-437a-b7fe-01e20cd1c111");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4eab8fa9-af3c-4bed-9415-f4e2e2c7cb53");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4faf38e9-3815-40e1-8f69-6d2dc647702e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "555c93c4-edc2-43df-bc7a-4ed15965d939");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "585607f9-e534-4d57-83d9-20ec3a585306");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5953a63f-945d-477d-96d1-110abc1309d9");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5ae51ebe-7dbe-423e-bb38-33f49b5716e5");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5b586c94-f556-4343-9f38-da496c5b368c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5c13caa5-91ed-4554-90f7-c82e28d876bf");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5c156b98-7495-4296-a114-a5fa2ad45d50");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5c15fbcb-33b6-4dc2-ba8e-9e1189813f53");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "5d81aeb0-26e3-4679-9d2f-2102376aab11");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "60d034af-f0eb-4b18-a64a-4a0dbe35e7dc");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6192c110-d196-45e0-bb3d-f6d29cfaa37b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6272073a-fc74-44d1-8d89-c23e6a5fe8c8");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "64565f43-09f5-4df5-9629-da8d537d7c74");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "668205f2-19e8-490c-943a-6708847e5fba");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "68140eb2-4ba4-414f-ac5c-05eb44b81fee");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "68345a96-c651-4eec-9d4e-8ae57981976c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "68b3577e-7f05-4452-94ef-6aa1b9f0f843");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6989059d-2b96-4f73-b95b-5f0a8f2e1497");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6c211a17-dc3b-45c0-8efa-9a0c5af78940");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6e186673-6351-419a-ac48-a52bafbf3e52");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6e986ebb-6c74-4e68-8463-c703747b068a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6f2f6a59-40ab-4bac-b8d7-9ed05fb8272b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "70b1e38e-ced9-432b-9e4b-db6d5508f557");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "717200d9-d600-44e2-9dbe-6a29038610d0");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7396d07c-b328-4c0b-ad09-7865938c6762");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "75dbe36b-aea7-4b81-b17c-8b0050c7ff22");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "76d6e96d-cdf6-49cf-aa5f-0e7532922cff");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "778c435b-3053-4292-badb-374d33cb0b45");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7843e9ab-72ec-419c-8f57-ad549fc24880");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "78bbe637-c6de-4fb9-9329-7ffb9c554b2e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "78d771b2-ce12-461a-8800-575c5847c34b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "793c341d-f7b6-41c1-9e67-e122b8ae297c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7b05ac5c-cf45-4839-9a21-8074769f8b1d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7c08be4b-39c2-4fe1-b281-eae761327988");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7ea02dea-f7b7-495f-8904-075b30f42a9c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "8047ab51-7f2e-4cae-bce9-d9d4f0e9a9cd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "811e1854-a086-4751-be27-c6a3bac4a474");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "834b8e05-3a77-4e60-87b4-2e7889abba79");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "83728248-8bbf-48a0-b706-b511274ceac0");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "85411b38-f509-4cf7-bd64-c4f05840826b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "880bda8e-fb25-4bb6-b1c4-b6b4832113a5");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "88339fd6-af89-4e53-bb89-6ff1c7b1da51");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "8a01b3c1-f575-4c3c-8f81-49014528ff91");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "8d9757e3-4022-4fb2-b924-6a8002ac5b8f");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "8f98c9de-be7b-4805-a7f6-92622cf1c4dd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "90d901e8-2739-4888-a7f9-6da2a6d29f86");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "91c0e1b6-86ab-420f-a241-7006a19535d4");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "92ac3b3a-a109-4f08-845d-334d44508dea");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "935260f4-ef7c-4a29-b959-ca58f76ffd0d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "93960408-db99-401d-8181-8e61d3606567");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "95b37b5e-7535-435c-9f9f-17d09e6be7e5");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "998efa6b-2714-40dc-ad6c-2f176a4ac390");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "9a1cd96f-15a5-4a21-8d78-03bbde66124c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "9acedb48-9489-45b5-8a7e-6f1a720775f6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "9b80401a-87bf-4321-85f9-da3af495a97c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "9eaa1245-e30d-4100-8f9b-416b3bde2acd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "9faebf8d-18f4-42fa-a2fe-e07e8c65a75d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "9fbdfc40-51c1-422a-ab42-9f25277d1bfe");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a0058498-a9aa-47ac-9007-5ec1605ce001");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a13d5a4c-fb8f-46d4-9df1-746a3acbae78");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a1aede5c-3c0e-462c-aff4-d64d3286a0f9");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a34954fb-36f5-4963-89bf-f587776e3f46");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a41e0364-9ee4-4ccc-9551-ed596a656a8a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a7f7cc4f-ed67-4c05-8d0b-35af02c797c1");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a8186223-4b1d-4801-ae1c-fcde9314ce91");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "abf0d8dc-fde3-456f-b0aa-cedd4ce1dd42");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b266e808-45f4-410f-a4e4-73bd999e0d62");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b3352aba-91d3-4063-95ec-766a921fcacb");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b3e8426d-ee07-494c-be4d-0b685a43d3d0");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b3fc890d-97b8-4d3a-b0b3-a44c18a2a533");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b405d3de-4d0e-45be-b6c4-0d8f84b2dd5c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b4d281e7-189b-468b-9c73-787a051e8cd6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b5207b69-f1b1-491c-a87f-1df8e4a95572");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b59e84c4-0ec6-4643-ad42-b4f4e77756fd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b64cde89-bb28-479c-b819-5eea3850c3fe");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b660e9dc-a537-4351-8935-20bbb4aee88d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b665a661-fd97-4aad-8388-b2919aa694bf");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b77a2689-319e-4ccd-9d58-f5287a32fd6b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "bb1691e8-eafd-4576-a2bc-3b78f8c0d985");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "be786a6f-a392-4c9a-a8cd-f40a99a73857");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "bfcec39d-cb18-4700-85de-c410f53b3b08");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c17cb407-3ba3-4a7e-972e-efcf84d2e8d6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c4bcc7b0-0c0a-445a-bf63-67bec5527355");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c4f6f2d5-5f4b-45cc-9365-6951f4840066");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c8b5c119-2f0f-49ff-8124-be458f9e6443");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c9235bfc-62b0-4839-bada-7c8a38bc6519");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c97ac1c2-d53d-4089-9cfa-ed474ae6ce49");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c9814718-0418-4b8c-b0b4-65a9851d8029");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c9bfc862-b859-4d20-a6ca-85dd75da75aa");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c9fba4a4-efef-4a42-aa31-235e483d43e2");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "cb80c1e4-a038-481c-a6e6-09230d2a7c7c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "cbb2bcc8-64ea-428e-8f8b-d44c4df9317a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "cc738ba9-714a-46b3-87da-c1e5857349c1");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "cfcfcf2c-06f4-4e98-afd0-ca0e05de0d72");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d0c5aef9-549e-464b-80d6-6030415ce458");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d0ce4081-728f-484e-93de-1c209622ac1e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d27dd3d0-2eed-4e02-9315-534571fb15e3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d2cd14d9-a959-4a4a-8f61-9c2fa7cc0451");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d2f4a0f0-bccf-4dd8-b9bd-b297f619df03");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d3012881-c0f2-47e0-b916-3cc4480664ec");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d4386bde-24f0-4e82-9768-11137a456b99");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d53ae027-eecc-4a50-9c58-def31c84d10d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d8c4c3c8-6c69-4322-a85b-ce0a74a625c1");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "daa35cbc-89d3-41a7-b45f-ea7d9c000d99");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "db6bcce3-4abd-442f-b155-87ca7bd33b94");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "dd16650b-7878-448d-b5aa-8beb233b5045");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "ddfa3ec3-2e60-4f10-88f9-9927657fc31a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "dfd07cd8-325a-4699-ae15-0a0a5043a983");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e0d96485-a837-4a3d-ac0f-d047b0f55754");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e5e1f7d7-69f7-4224-85e0-40debc722c95");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e79f1105-227d-4a13-bec3-9f930e100314");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e8d06554-8b0e-4ecf-8469-4192ff82407c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "ea33cec7-5b09-48f4-b4a7-73a40f77011e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "eca52336-5b0f-430e-8ca7-657f42569fd7");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "ef069d9e-bcee-4dbe-8320-39da240bb94e");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "ef5e7eb6-d801-4545-9101-e2a514349db9");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "effb86a6-05f7-4f0a-8113-eb926934f624");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f0ac06b5-d907-4a5e-a730-f6c0596e9612");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f0bc4252-5a7d-4683-b9dd-cd7f0082164b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f357e06a-a1ba-440f-a8af-eeb9c71e1ca2");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f3d85e8c-3fd0-43fb-aef9-97b7fa08ec21");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f4465d10-afc1-40c2-9ff6-434c3cde9eb3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f62f8756-00ef-4b3e-b649-592c5b182702");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f7f6ea67-728e-4ce5-a725-933cbcb579a3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "fca5a843-c75e-4aab-b417-94f3c5be03f1");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "fcc61e33-92df-40ae-9b01-4c21b49ee753");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "fd065d8e-eeba-4d73-b70c-00c5132321b6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "fd8fffae-6aea-4d36-b51c-f20add9bb838");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "fdda550a-b0de-48e1-8f94-612b4d959f6e");

            migrationBuilder.DeleteData(
                table: "OrganizationSettings",
                keyColumn: "Id",
                keyValue: "38750c90-bbac-41e0-b3ec-08a0d869c446");

            migrationBuilder.DeleteData(
                table: "OrganizationSettings",
                keyColumn: "Id",
                keyValue: "e0244620-7117-43b7-9083-9c45d0bb557c");

            migrationBuilder.DeleteData(
                table: "WorkFlowActions",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "WorkFlowActions",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DeleteData(
                table: "WorkFlowActions",
                keyColumn: "Id",
                keyValue: "3");

            migrationBuilder.DeleteData(
                table: "WorkFlowActions",
                keyColumn: "Id",
                keyValue: "4");

            migrationBuilder.DeleteData(
                table: "WorkFlowActions",
                keyColumn: "Id",
                keyValue: "5");

            migrationBuilder.DeleteData(
                table: "WorkFlowActions",
                keyColumn: "Id",
                keyValue: "6");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Account");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Account/Add");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Account/Delete");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Account/Edit");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Member");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Member/Add");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Member/Delete");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.Member/Edit");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Registration.MenuGroup");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment/Add");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment/Delete");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment/Edit");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit/Add");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit/Delete");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit/Edit");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.MenuGroup");

            migrationBuilder.DeleteData(
                table: "AppFeatures",
                keyColumn: "Id",
                keyValue: "Transactions.PaymentSchedule");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.Account");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.Account/Add");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.Account/Edit");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.Member");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.Member/Add");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.Member/Edit");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment/Add");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.Adjustment/Edit");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit/Add");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.Deposit/Edit");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.PaymentSchedule");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "05085c3a-1dec-42ca-973b-9025b1fd0a43");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "27f9be7e-9884-49ac-be45-a5191f1dd978");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b4a1c172-9fe1-47a5-9c07-276d0facd37d");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e33e6fa1-0323-46ae-869a-105bd1753359");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "149fa584-2075-48a5-9b00-e608773d0cf7");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7c62852f-659a-409d-a715-2be118e153c4");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9cc30b17-8454-4afd-9dc3-c0b2885df895");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ed4c47ac-fbc0-4eb6-a110-79e3d2785159");

            migrationBuilder.DeleteData(
                table: "WorkFlowSteps",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "WorkFlowSteps",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DeleteData(
                table: "WorkFlowSteps",
                keyColumn: "Id",
                keyValue: "3");

            migrationBuilder.DeleteData(
                table: "WorkFlowSteps",
                keyColumn: "Id",
                keyValue: "4");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Registration.MenuGroup");

            migrationBuilder.DeleteData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Transactions.MenuGroup");

            migrationBuilder.DeleteData(
                table: "Organizations",
                keyColumn: "Id",
                keyValue: "7887f7f5-cdbf-475f-b316-8a9664783959");

            migrationBuilder.DeleteData(
                table: "Organizations",
                keyColumn: "Id",
                keyValue: "a29ca5b6-ee86-477b-a684-49992b7f8410");

            migrationBuilder.DeleteData(
                table: "WorkFlow",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "WorkFlow",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "PaymentTransactions");

            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "PaymentTransactions");

            migrationBuilder.DropColumn(
                name: "PaymentScheduleId",
                table: "PaymentTransactions");

            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "AspNetUsers");

            migrationBuilder.CreateTable(
                name: "Vouchers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VoucherNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountHeadTypeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountSubHeadTypeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PartyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChequeNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoucherType = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vouchers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vouchers_AccountHeadTypes_AccountHeadTypeId",
                        column: x => x.AccountHeadTypeId,
                        principalTable: "AccountHeadTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vouchers_AccountSubHeadTypes_AccountSubHeadTypeId",
                        column: x => x.AccountSubHeadTypeId,
                        principalTable: "AccountSubHeadTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VoucherItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VoucherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TransactionHeadId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CRAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DRAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoucherItems_Vouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "Vouchers",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "0786511b-2032-4082-959d-1e11d9f240f6",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(2967));

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "3a650e6f-643c-4ce1-960c-f475ed57b462",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(2946));

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(2961));

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(2955));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "0f67a713-44ab-44bc-8ffc-46c6c5351e85",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3068));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "0ffb7118-c11f-4e7d-bc4d-b218b73bbfae",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3008));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "47dd523d-8475-4fdd-b144-075a9bac6f31",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3073));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "6aaf5ab6-80ca-4e3a-9650-3ce7f7cab17b",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3050));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "973631c2-638f-493c-9d19-ddb829d908e1",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3062));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "b74edf09-f843-4b3f-85eb-d5f7085dc68c",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3045));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "bdaad283-c388-45af-95ca-60606a4c19c0",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(2999));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "de7a3281-7288-4100-aa64-3f1caa03e9d4",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3085));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "e502d7dc-ed1f-43a8-bcf6-ad55d0605dd4",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3039));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "e8313ac9-5f15-412c-8117-64f14cdd7bf1",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3079));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "f5b4a023-73a3-4b19-9528-cfb714b71825",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3056));

            migrationBuilder.UpdateData(
                table: "ActionGroup",
                keyColumn: "Id",
                keyValue: "e1f3b1a4-2f4e-4d2b-8c8e-3f4d5a6b7c8d",
                column: "Entities",
                value: "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041");

            migrationBuilder.UpdateData(
                table: "ActionGroup",
                keyColumn: "Id",
                keyValue: "f8e7d6c5-b4a3-2b1c-0d9e-8f7a6b5c4d3e",
                column: "Entities",
                value: "1e4f853f-f596-4dc2-bf72-3f58c79a401f");

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountHead",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9766));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountHead/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9772));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountHead/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9778));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountSubHead",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9784));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountSubHead/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9789));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountSubHead/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9795));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.CreditVoucher",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9825), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.CreditVoucher/Add",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9831), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.CreditVoucher/Edit",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9837), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.DebitVoucher",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9843), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.DebitVoucher/Add",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9849), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.DebitVoucher/Edit",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9855), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.FinancialYear",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9747));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.FinancialYear/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9754));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.FinancialYear/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.JournalVoucher",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9861), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.JournalVoucher/Add",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9867), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.JournalVoucher/Edit",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9873), 8 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9741));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.TransactionHead",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9801));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.TransactionHead/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9807));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.TransactionHead/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9813));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.Voucher.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9819));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Branch",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9903));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Branch/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9923));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Branch/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Company",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9884));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Company/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9891));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Company/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9897));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9878));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Dashboard",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9641));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Dashboard.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9628));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9936));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.Product",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(6));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.Product/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(12));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.Product/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(18));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductBrand",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9987));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductBrand/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9993));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductBrand/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductCategory",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9963));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductCategory/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9970));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductCategory/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9980));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.UnitOfMeasurement",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9942));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.UnitOfMeasurement/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9948));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.UnitOfMeasurement/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9955));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(24));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.ProductPurchase",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(66));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.ProductPurchase/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(71));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.ProductPurchase/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(77));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Supplier",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(48));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Supplier/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(54));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Supplier/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Warehouse",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(30));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Warehouse/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(36));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Warehouse/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 259, DateTimeKind.Local).AddTicks(42));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9650));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Organization",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9656));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Organization/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9662));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Organization/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9668));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.OrganizationSetting",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9674));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Role",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9704));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Role/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9710));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Role/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9716));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.User",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9722));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.User/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9729));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.User/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9735));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "ebee1df1-08d6-474d-89d3-0deb5f6fd73a", "AQAAAAIAAYagAAAAEJzH4QY7mHOBYTvABOIxTlTL6Ijq9ulLnTiItXvgAUTuJbxw+rku8jrJTvzkFniuMQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b9095060-2867-49f9-ae58-e868a7843603",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "0c61f3cb-c2b1-4b8c-88ab-1a989b919d6c", "AQAAAAIAAYagAAAAENlsHPXFb6cSeTw4r/ttQlal+fuZyViUX0koft3ZzeBsUSWrIado30Eauokb2KwMuw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c7c72adf-e0e7-4e8b-9d05-86674ad81584",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "aae9166d-74b8-46da-84f2-014b436a9d0d", "AQAAAAIAAYagAAAAEKdkhbnSz5/18BAWIJS2mMuwaWpq2FNA02SvwI5JoIZlpsfe0k5WYZrWHi54LZdTyQ==" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: "496f908b-8ca6-4fea-b1d3-e031bc04d4e4",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3223));

            migrationBuilder.UpdateData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: "e4cf48ff-b5a5-4f82-8d66-9f956cbe02f3",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3197));

            migrationBuilder.InsertData(
                table: "FeatureEndpointMaps",
                columns: new[] { "Id", "Action", "Controller", "FeatureId", "ResourcePath" },
                values: new object[] { "e35b00b5-6064-4fdc-bf57-7519b4f874ee", "get", "Dashboard", "Dashboard", "dashboard/get" });

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    { "00ab06ec-b7c7-4006-963e-50080cd98bb8", "Inventory.ProductBrand/Edit", "Inventory.ProductBrand" },
                    { "030b02b3-e8ae-4374-973e-a30cb0e2c1c9", "Inventory.UnitOfMeasurement", "Inventory.UnitOfMeasurement" },
                    { "0aaab875-cfb8-41ff-b011-c4fa8a3d116b", "Accounts.AccountSubHead/Add", "Accounts.AccountSubHead" },
                    { "0ca29afa-e6d2-4e8e-afac-66e2ba684e4b", "Purchase.Warehouse/Edit", "Purchase.Warehouse/Edit" },
                    { "0df28ba5-1c12-4587-b2a3-16e463d08913", "Inventory.Product/Edit", "Inventory.Product" },
                    { "0f45ca35-5319-4aa7-948e-96ef03c33bfb", "UserManagement.User/Add", "UserManagement.User" },
                    { "11a26769-8cb3-4a5f-89db-d062388b9def", "Company.Branch/Edit", "Company.Branch/Edit" },
                    { "15a6c9d4-7b64-47f0-b1fc-8a24a63f7b65", "Accounts.CreditVoucher/Edit", "Accounts.CreditVoucher" },
                    { "1b2c9de3-7728-40e1-a94b-d0916c1d60ce", "Purchase.Warehouse/Edit", "Purchase.Warehouse" },
                    { "1c5bf5d4-f173-45f4-95d8-59e095edac39", "Purchase.Supplier/Add", "Purchase.Supplier" },
                    { "1d7987fe-b51b-424b-b2c4-0afed9a7b0b7", "Inventory.Product/Edit", "Inventory.Product/Edit" },
                    { "20c8fdd8-2353-4946-8e55-d407fc7196d5", "Inventory.UnitOfMeasurement/Delete", "Inventory.UnitOfMeasurement" },
                    { "230a17ad-2a4e-4390-b9d2-2572a13a5cb7", "Accounts.JournalVoucher/Edit", "Accounts.JournalVoucher" },
                    { "23f73bd5-ddca-4b73-afba-ddb2009e66ec", "Purchase.Supplier/Edit", "Purchase.Supplier" },
                    { "248fa115-82c6-4f38-b76f-6577b0263bdc", "UserManagement.User/Add", "UserManagement.User/Add" },
                    { "26329568-ab79-4f91-b5aa-4b1364151dca", "Accounts.JournalVoucher/Delete", "Accounts.JournalVoucher" },
                    { "2ca38dae-1d95-4762-a4fe-54f7c96d2332", "Accounts.TransactionHead/Add", "Accounts.TransactionHead/Add" },
                    { "2d4df1e1-9539-4a40-b087-1e7dc4fa4cb2", "Accounts.DebitVoucher/Delete", "Accounts.DebitVoucher" },
                    { "2df2612d-74a4-471b-9b96-e6e4a7bc8a09", "Purchase.PurchaseOrder/Add", "Purchase.ProductPurchase/Add" },
                    { "322f6a25-1e2f-4969-bd12-def0313e3993", "UserManagement.User/Edit", "UserManagement.User" },
                    { "35b34a6b-264f-4186-87c9-e68fa84952ec", "Purchase.PurchaseOrder/Edit", "Purchase.ProductPurchase/Edit" },
                    { "35f50e92-db08-4059-9ca7-9f02312b8491", "Company.Company/Delete", "Company.Company" },
                    { "367e46e7-e007-45a7-8f60-b8e0c78c4b84", "Inventory.ProductBrand/Edit", "Inventory.ProductBrand/Edit" },
                    { "39bc4d60-e7ce-455a-a3df-bb2eca891554", "Inventory.ProductCategory/Edit", "Inventory.ProductCategory" },
                    { "3cb7b823-e504-4b6b-ad59-49d3963c8ccb", "UserManagement.MenuGroup", "UserManagement.MenuGroup" },
                    { "3d6eccfe-255e-4bd4-ac87-33a8b460bd40", "UserManagement.Role/Delete", "UserManagement.Role" },
                    { "3d826b7f-7514-47e6-9fad-d7ff1dca4677", "Dashboard.MenuGroup", "Dashboard.MenuGroup" },
                    { "40901027-fd77-4682-b6c7-89e4576ca5cc", "Inventory.UnitOfMeasurement/Add", "Inventory.UnitOfMeasurement" },
                    { "40c754eb-b9da-479b-9ef7-d45d80b08a04", "Purchase.PurchaseOrder/Delete", "Purchase.ProductPurchase" },
                    { "40c979dd-2cc7-4eb3-b23d-383e9d0e4766", "Accounts.FinancialYear/Delete", "Accounts.FinancialYear" },
                    { "43176cab-c487-4808-b63c-268421656aee", "Purchase.PurchaseOrder/Add", "Purchase.ProductPurchase" },
                    { "43823f3f-97cd-4a38-8c1c-2411482bc800", "Accounts.CreditVoucher/Add", "Accounts.CreditVoucher" },
                    { "45ecd1f0-582e-4a9e-a957-3ab1f0a0d705", "UserManagement.Role", "UserManagement.Role" },
                    { "5134ad7d-25b9-4259-8a79-05606cd5d0f7", "UserManagement.OrganizationSetting", "UserManagement.OrganizationSetting" },
                    { "527dfbf6-d9c6-4438-b7a6-d8ec522699d7", "Accounts.AccountSubHead/Edit", "Accounts.AccountSubHead" },
                    { "545afd8a-c96e-4add-b238-f3f02fcd935a", "Inventory.ProductBrand", "Inventory.ProductBrand" },
                    { "57602e63-49dc-49fb-8704-920cb1e6ef67", "Accounts.CreditVoucher/Add", "Accounts.CreditVoucher/Add" },
                    { "57ad5b04-4d58-49c3-b195-5d9652535f88", "Company.MenuGroup", "Company.MenuGroup" },
                    { "5b6ad463-e5b2-46b5-91f2-1463c4b127a7", "Purchase.PurchaseOrder", "Purchase.ProductPurchase" },
                    { "5e0a8b99-1452-4b2c-bd2a-66bce4486941", "UserManagement.OrganizationSetting/Add", "UserManagement.OrganizationSetting" },
                    { "5e6c69e9-dd7a-4cb3-9fa0-bc7ecdbf8411", "Accounts.AccountHead/Edit", "Accounts.AccountHead/Edit" },
                    { "5ff444ed-b7c2-459f-a6f0-e5a33c4756cb", "Accounts.DebitVoucher/Edit", "Accounts.DebitVoucher/Edit" },
                    { "657ffdf3-432a-44ec-a0bf-0c819dec17cd", "Accounts.FinancialYear/Add", "Accounts.FinancialYear/Add" },
                    { "65a8b9d0-1637-4059-995b-ceb9bfdcd780", "UserManagement.Role/Add", "UserManagement.Role/Add" },
                    { "65e3e067-2813-4c3d-a673-6116ad26b0d2", "UserManagement.Role/Edit", "UserManagement.Role/Edit" },
                    { "66ff13c4-1930-476e-b2fd-079d6d2cf83f", "Company.Branch", "Company.Branch" },
                    { "67f1624f-ca5f-42b4-8e34-c68f1667da97", "UserManagement.User", "UserManagement.User" },
                    { "6a9dbcc6-f0fd-497f-9327-cfda6155bbc1", "Accounts.DebitVoucher/Add", "Accounts.DebitVoucher/Add" },
                    { "6d51e474-4fc0-4e04-88e9-4d9225421a82", "Purchase.Supplier/Delete", "Purchase.Supplier" },
                    { "6f573243-f9ad-4e16-b09e-2734ab542e5e", "Accounts.TransactionHead/Edit", "Accounts.TransactionHead/Edit" },
                    { "74411225-3fda-4e93-8c5f-007dec35bd03", "Company.Branch/Edit", "Company.Branch" },
                    { "74ccd516-520a-46fd-b87b-8153a57dcf03", "Accounts.AccountSubHead", "Accounts.AccountSubHead" },
                    { "798730aa-27e0-4697-a657-3b0e40885863", "Accounts.FinancialYear/Edit", "Accounts.FinancialYear" },
                    { "7cbb664b-ff67-40d8-8f5c-7ed84a352304", "Company.Company/Edit", "Company.Company" },
                    { "80220542-f355-46e0-a34c-47a06a1eb4a2", "Accounts.CreditVoucher", "Accounts.CreditVoucher" },
                    { "8292fdf6-b8e0-46d0-babc-3c91aa1c7fcc", "Accounts.AccountSubHead/Edit", "Accounts.AccountSubHead/Edit" },
                    { "82f8ad87-8960-4085-bd42-e1fe40bbe113", "Inventory.Product/Add", "Inventory.Product" },
                    { "83e78091-3935-4155-bf52-517d84eedbe2", "Accounts.CreditVoucher/Delete", "Accounts.CreditVoucher" },
                    { "85463019-49f9-48a6-9495-0ba3906f3606", "UserManagement.User/Delete", "UserManagement.User" },
                    { "86e99702-083d-48c1-80c4-d1b5258d87bc", "Accounts.AccountHead/Delete", "Accounts.AccountHead" },
                    { "872a1923-e2d7-4658-8bcc-4ae5b75a57b7", "Accounts.CreditVoucher/Edit", "Accounts.CreditVoucher/Edit" },
                    { "8a40a147-8683-456b-ac0f-a5bc490f5152", "Company.Company", "Company.Company" },
                    { "8cf4cc3f-3900-4530-ae42-ee907882cc4d", "Accounts.DebitVoucher/Add", "Accounts.DebitVoucher" },
                    { "8ef034b6-8339-42dc-bde5-42ba5b3043bc", "Accounts.JournalVoucher/Add", "Accounts.JournalVoucher/Add" },
                    { "924f92ed-0bef-498e-8d51-75dc7b103c02", "Accounts.AccountHead/Edit", "Accounts.AccountHead" },
                    { "94ed8590-dcf7-4c6c-b585-94d86ab48e25", "Accounts.AccountHead/Add", "Accounts.AccountHead/Add" },
                    { "96dc270a-eda5-4655-b10d-43ca53ea2be9", "UserManagement.Organization/Add", "UserManagement.Organization" },
                    { "97024fa2-b206-447c-9e51-060a813d70af", "Inventory.Product", "Inventory.Product" },
                    { "99ddab48-8124-4d0b-8295-e5a77ec0f5ea", "Purchase.Warehouse/Add", "Purchase.Warehouse/Add" },
                    { "9ac72e78-7b7c-41d9-b9bd-33f5109a2602", "Accounts.AccountSubHead/Add", "Accounts.AccountSubHead/Add" },
                    { "9ba69a31-698d-43bd-94e7-cee67ad645c1", "Inventory.ProductCategory", "Inventory.ProductCategory" },
                    { "9c9929a3-3963-42af-8ff9-793ced5994c1", "Accounts.DebitVoucher/Edit", "Accounts.DebitVoucher" },
                    { "9d61e3a0-0ba0-4636-b10d-0b865baaafc5", "Inventory.MenuGroup", "Inventory.MenuGroup" },
                    { "a60af2da-eeec-45bd-9055-2cf4f99e6087", "Accounts.TransactionHead", "Accounts.TransactionHead" },
                    { "a742b930-5a53-4844-af14-26c960f4ea26", "Inventory.Product/Delete", "Inventory.Product" },
                    { "a83e80fb-3b2e-4187-8b09-78e4cdad9153", "Accounts.JournalVoucher/Add", "Accounts.JournalVoucher" },
                    { "a841c4fa-79c4-4a95-bacb-80fd68688680", "Accounts.AccountHead", "Accounts.AccountHead" },
                    { "a9f41505-70e4-4565-95c6-832fe6345806", "Accounts.FinancialYear", "Accounts.FinancialYear" },
                    { "b263d22f-aa6a-4479-8910-ee96cfac3d39", "UserManagement.Role/Add", "UserManagement.Role" },
                    { "b37c1749-e89c-4d80-93f1-b67b11f2ac15", "Purchase.Supplier", "Purchase.Supplier" },
                    { "b39bea09-2b55-447e-a295-2c882edddeac", "UserManagement.Organization", "UserManagement.Organization" },
                    { "b3a0e278-55f8-4dad-aac3-378fa2b195a7", "Accounts.TransactionHead/Add", "Accounts.TransactionHead" },
                    { "b5080848-1871-4c98-8d62-09ebde6eea67", "Company.Company/Add", "Company.Company/Add" },
                    { "b67bd2ee-bd14-4119-81aa-8e098f66b40f", "Company.Branch/Delete", "Company.Branch" },
                    { "b76449df-8d4f-4699-b557-9f0e488fd40c", "Inventory.ProductBrand/Add", "Inventory.ProductBrand" },
                    { "b82b7f1a-b9d9-473e-badd-198d30067521", "Accounts.Voucher.MenuGroup", "Accounts.Voucher.MenuGroup" },
                    { "ba12e8b9-ee3e-4019-8e87-ed0a3a60fa8d", "Accounts.FinancialYear/Add", "Accounts.FinancialYear" },
                    { "bad00c3b-8f36-49e3-b2bb-4f17b8d081b0", "Company.Company/Edit", "Company.Company/Edit" },
                    { "badd8439-6ed6-4f96-a763-d12a256779f3", "Accounts.JournalVoucher", "Accounts.JournalVoucher" },
                    { "bf10a8fb-5b93-4881-8a34-d1b738a2ecee", "Inventory.ProductCategory/Delete", "Inventory.ProductCategory" },
                    { "bf59466e-fd9b-4045-a2fe-bb4b391d318b", "Dashboard", "Dashboard" },
                    { "c21979d3-1f96-489c-be79-42f35388c7b4", "Purchase.Supplier/Edit", "Purchase.Supplier/Edit" },
                    { "c5d18d1d-2afd-4d87-b804-f0285f6aa567", "Inventory.ProductCategory/Edit", "Inventory.ProductCategory/Edit" },
                    { "c681cad8-5894-4f80-893d-cf50988f4f6f", "Inventory.UnitOfMeasurement/Add", "Inventory.UnitOfMeasurement/Add" },
                    { "c8201312-0bf0-4bf3-b22d-c6eaeacbf6a9", "UserManagement.Organization/Add", "UserManagement.Organization/Add" },
                    { "c974847a-4514-431a-b6b5-021c7587a2a6", "UserManagement.Organization/Edit", "UserManagement.Organization" },
                    { "ca6dd028-d9bf-48d0-af65-7efdbcffddc5", "UserManagement.User/Edit", "UserManagement.User/Edit" },
                    { "ce834d94-003e-4d7d-8702-c0b17760c4da", "UserManagement.Organization/Edit", "UserManagement.Organization/Edit" },
                    { "cfd6f8aa-672c-4758-a4ba-4eb32da16cdd", "Accounts.DebitVoucher", "Accounts.DebitVoucher" },
                    { "d336116a-c05e-4254-aa88-84552ffb9b44", "Inventory.ProductBrand/Add", "Inventory.ProductBrand/Add" },
                    { "d390442c-aff1-45bd-8f63-223d82e86f33", "Company.Branch/Add", "Company.Branch" },
                    { "d42b9bbd-1585-446c-a6dd-43597689fcb6", "Purchase.Warehouse/Add", "Purchase.Warehouse" },
                    { "d50f6ed3-13b2-461a-943f-345f49ca6e18", "Accounts.MenuGroup", "Accounts.MenuGroup" },
                    { "d6f1ddf9-a27c-4d65-83dc-fb85b58da6cc", "Accounts.TransactionHead/Delete", "Accounts.TransactionHead" },
                    { "d6f43e7d-598c-44d8-8b4c-7433e05f218d", "Accounts.AccountSubHead/Delete", "Accounts.AccountSubHead" },
                    { "d748a516-5fb4-42b1-85c6-bee246c3c430", "UserManagement.Role/Edit", "UserManagement.Role" },
                    { "d7f7db8e-050b-4b36-9a0f-eab3e274287e", "Inventory.Product/Add", "Inventory.Product/Add" },
                    { "d8acdd7d-95bb-4222-b66a-ab131345dc35", "Inventory.UnitOfMeasurement/Edit", "Inventory.UnitOfMeasurement" },
                    { "dc0bed84-e022-42ba-b7ac-d0df7f76524b", "Accounts.JournalVoucher/Edit", "Accounts.JournalVoucher/Edit" },
                    { "dcfb1d5e-040c-4682-800f-4d4a117886e5", "UserManagement.Organization/Delete", "UserManagement.Organization" },
                    { "de4876c5-1078-43e6-9417-9b12ea5c3a38", "Purchase.PurchaseOrder/Edit", "Purchase.ProductPurchase" },
                    { "df085bc9-c56e-4374-a1fb-7401de03b810", "Purchase.Warehouse/Delete", "Purchase.Warehouse" },
                    { "df36b9f3-0d9d-4ce9-ab99-4b373d9cb29c", "Purchase.Warehouse", "Purchase.Warehouse" },
                    { "e0bb8657-7d05-4d63-80dd-bdb1b45b68c4", "Purchase.Supplier/Add", "Purchase.Supplier/Add" },
                    { "e12044e2-4c6c-4a73-be9d-60245455a13f", "Accounts.FinancialYear/Edit", "Accounts.FinancialYear/Edit" },
                    { "e5ffea19-7254-4648-9b27-fb05cead3b3f", "Accounts.TransactionHead/Edit", "Accounts.TransactionHead" },
                    { "eb10d5ce-390d-4356-917c-82d23a560952", "Company.Company/Add", "Company.Company" },
                    { "ec33a0b1-477b-47e2-b13f-bc176b5d0265", "Inventory.ProductBrand/Delete", "Inventory.ProductBrand" },
                    { "eebc355c-5649-4734-8604-fdd4b3e22167", "Company.Branch/Add", "Company.Branch/Add" },
                    { "f3e260c3-86b0-4a3b-83a4-1273f4995e61", "Inventory.ProductCategory/Add", "Inventory.ProductCategory" },
                    { "f56d37dc-b296-42c2-a628-24a029851c98", "Inventory.ProductCategory/Add", "Inventory.ProductCategory/Add" },
                    { "f8e5fec9-ec6e-40a2-bde0-f090d533fe6b", "Accounts.AccountHead/Add", "Accounts.AccountHead" },
                    { "fa206d39-f6ec-4615-a287-4cd2e5f2a5e6", "Inventory.UnitOfMeasurement/Edit", "Inventory.UnitOfMeasurement/Edit" }
                });

            migrationBuilder.InsertData(
                table: "FeatureRoleMaps",
                columns: new[] { "Id", "FeatureId", "RoleId" },
                values: new object[,]
                {
                    { "001b8b51-f831-4a48-a85c-276a7a479f99", "UserManagement.Role/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "05cb330f-ce2f-42c5-8599-fa2f46785a72", "Accounts.JournalVoucher/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "1e7dbff3-d6f2-42ac-b0d1-15655c4e0493", "Accounts.AccountHead/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2482fdbd-87d3-4ea7-9595-90217cb900b5", "Dashboard", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "27d3d47b-aa59-467e-87e0-287f39279e0a", "UserManagement.User/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2ce9dd2d-13a4-47c8-a365-ff77461a59b9", "Accounts.JournalVoucher", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2d5b7155-198f-4742-a30e-14d3c2eb4aab", "Accounts.DebitVoucher/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2f2fc80d-c0f2-405e-b091-ad2f598c5771", "Accounts.AccountHead/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "30c07d34-7caa-4c06-9745-1dc7646c2ac6", "UserManagement.Role", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "316f9e66-eed6-4484-abdf-3489afa80e4a", "Accounts.CreditVoucher/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "3843ea60-3c8d-466f-9135-9038dfcc87da", "Accounts.Voucher.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "38ebe660-2263-4628-9b69-db8735cd0aaf", "Accounts.FinancialYear/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "40dea575-e07a-4ff9-9973-466479bfb395", "Accounts.FeesBook", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "48ccd894-0fd3-45e9-9eb6-0ee9b2af4526", "Accounts.FinancialYear", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "49a9958f-c90a-4741-a243-0fa873aadabc", "Accounts.AccountHead", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "4a3f5aa1-2b1b-4ff0-8306-b803eeb2873e", "Accounts.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "4bd745b4-ef8c-47cf-9cbf-9b1b57f82d6f", "Accounts.FeesBook/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "4e72dcc3-e91b-46d4-bef1-f0fec2e596ce", "Accounts.AccountSubHead/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "52de2c71-cd7a-4491-abe8-e68f5e6a4a5c", "UserManagement.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "53538f2b-3e23-4d3e-bd22-28549f135154", "Dashboard", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "55d30b01-509b-4694-9bb4-380d52d8f98c", "Accounts.DebitVoucher", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "5942a2ae-56ca-4b46-ac06-c9c3837a566a", "Accounts.TransactionHead", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "641e5021-998c-47a1-84bc-930aebc2ed0b", "Accounts.CreditVoucher/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "6df26954-a7df-4589-9bf2-2687124d8b8d", "Accounts.AccountSubHead", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "72a12588-3481-4af8-8305-b43240f5ca6b", "Accounts.CreditVoucher/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "7824dfa1-47f8-4c58-bf81-750bfb2c1dcc", "UserManagement.Role/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8aa7ea4e-9ebc-49dc-ae28-149b678abdd0", "Accounts.FinancialYear/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8aeec77f-bde8-42bd-8799-8e210654adec", "UserManagement.Role/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "91f64b58-1532-474f-aa9a-e63351e09b9b", "Accounts.DebitVoucher/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "93aefbb3-1d5c-4100-9a96-9f52fb94e496", "UserManagement.User", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "9471b9a2-4db6-4197-981f-5a66006fba29", "Accounts.TransactionHead/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "a5f14800-a573-4ea0-a0d5-5c40e1da8f6d", "Accounts.FeeParticulars/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "af059bde-4ff2-4c06-9448-9b86c1c9f398", "Accounts.TransactionHead/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b05d7929-dbf7-4080-a481-a364686f0099", "Accounts.DebitVoucher/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b7075c5f-49b2-4abe-9ae7-62eea8e55703", "Dashboard.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b9917745-0683-444e-b6f8-5e5da5fe2861", "UserManagement.User", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "bf1619a5-8cea-478c-8afe-172a41c6623d", "Accounts.TransactionHead/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "c08de5f7-b545-411b-b318-1d62d304de16", "Accounts.FeesBook/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "c96811c0-970e-4e61-989e-03883c57782b", "Accounts.FinancialYear/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "cc30a6b3-4045-4c2c-94cd-c6bc4086cd53", "Accounts.CreditVoucher", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "ce94b77e-484c-402a-812f-85903523d0ee", "Accounts.FeeParticulars/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d42f48ef-51d4-4e05-82f0-5f5bc338d29b", "Accounts.AccountSubHead/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d6bb6ee5-1d95-4700-95c6-26fd54a20155", "Accounts.AccountSubHead/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "db690c12-310c-4aa0-89a4-3da657995c6b", "Accounts.JournalVoucher/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "dbe0e3f7-426f-4b5a-b4be-97dbc3e20533", "Accounts.FeeParticulars/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "dcba8cbf-8d6a-4594-ab7f-689583801cb7", "UserManagement.User/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "dda4121f-019a-497c-9001-7060a3d2cad7", "Accounts.FeeParticulars", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "e12d84de-3e93-4bc7-b025-cac4a1ac8643", "UserManagement.User/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "e7bec8e5-8e33-482d-b774-77d5957599ae", "Accounts.FeesBook/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "e9ec6a2d-a607-4929-aa1f-198968ff0a33", "Accounts.JournalVoucher/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "f6d6fca5-b4fb-4f34-865c-ceb99af8027b", "Accounts.AccountHead/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" }
                });

            migrationBuilder.UpdateData(
                table: "FinancialYears",
                keyColumn: "Id",
                keyValue: "4aaf9c77-a9fd-497f-b10f-4550c46399b7",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(2805));

            migrationBuilder.UpdateData(
                table: "IdGenSchemes",
                keyColumn: "Id",
                keyValue: "ba41f06c-3df3-4c8c-b319-78a094213632",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9525));

            migrationBuilder.UpdateData(
                table: "IdGenSchemes",
                keyColumn: "Id",
                keyValue: "d091e54d-b4ad-4ded-adb7-9400f1a89333",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 258, DateTimeKind.Local).AddTicks(9512));

            migrationBuilder.InsertData(
                table: "OrganizationFeatureMaps",
                columns: new[] { "Id", "FeatureId", "OrganizationId" },
                values: new object[,]
                {
                    { "011af44b-28dc-470d-8521-b04bc47f94e3", "Accounts.AccountHead/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "06c0ddac-d9b3-4ead-acfb-8426a3863ed3", "Accounts.AccountSubHead", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "0899a4e9-2d35-497b-9ca9-bfa5517123ff", "Accounts.JournalVoucher/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "0af0e2c1-f3e8-41a8-8eb7-485257a190ae", "Dashboard.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "0dae107a-d53d-48fc-88a9-05401480e418", "Accounts.DebitVoucher/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "17270850-bd3d-46fd-b9ba-ea341909b2e6", "Accounts.FeeParticulars", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "1d38b88c-31b8-4a28-bbd4-163ba1e223a6", "Accounts.TransactionHead", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "2367f657-7e6c-4331-9a92-f4c08941960b", "Accounts.AccountHead/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "26964c11-4849-4cd5-b8c6-5c33f5e02061", "Accounts.CreditVoucher/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "2d8941b7-0b7d-41bd-afa1-e44b4040db87", "Accounts.CreditVoucher/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "3d7a08f9-44c4-411f-a155-e89a66316f00", "Accounts.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "3f39018c-7241-46a2-9092-fa2de19cd8ed", "Accounts.JournalVoucher/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "418cd276-ea1d-46a2-8fda-f2360de4390f", "Accounts.FeeParticulars/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "429a7760-ebde-4bbd-826c-73c52787aea0", "Accounts.FeesBook/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "4ed32359-51a4-4d35-8e30-c90f6dd58550", "Accounts.DebitVoucher/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "53490fab-32e2-43f9-937d-a816a0771c81", "Accounts.AccountHead/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "564eb6f4-7195-4eec-ae30-87c3062e84bf", "Accounts.FeeParticulars/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "57d6c0f7-4442-4428-87c1-79fe63c23877", "Accounts.FeesBook/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "587be454-578f-412e-90d8-d53a43eaeddc", "UserManagement.Role", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "61906fa6-a9eb-4765-8da4-2825755f7cb5", "UserManagement.User/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "621e7f4d-f7e4-4a89-b405-5ab48c3f7875", "Accounts.JournalVoucher/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "632d3011-3395-42c1-8077-68341231798a", "UserManagement.Role/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "6561dc77-c735-4a1e-a13f-28edfa698eb5", "UserManagement.User", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "6615c3bb-e707-4c17-9504-85410f25e79d", "Accounts.Voucher.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "6f40e01a-0115-4c48-bba6-5a561bba1725", "Accounts.TransactionHead/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "6f6b9178-76d2-42d0-bd17-eb2e6203f2b8", "Accounts.TransactionHead/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "7329b725-e81e-4394-875c-328db38b1f67", "UserManagement.User", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "73f015d9-06df-40a4-98a1-676c3756984c", "Accounts.CreditVoucher", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "75010d92-42f5-481d-9201-87ed4ab39687", "UserManagement.Role/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "7d592295-e75c-4a6a-961f-ed32f17938fa", "Accounts.FeeParticulars/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "8221047d-42d5-4b28-a77f-7150a44b21a8", "Accounts.FinancialYear/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "a8aa0b23-4183-40e0-8dad-5f1b52ba718f", "UserManagement.Role/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "b0503500-5054-420f-800c-d08130949b82", "Accounts.FinancialYear/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "ba5d0459-0571-4646-bd05-1e934abc6da1", "Dashboard", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "bd0f3b88-9152-4842-8244-70e20178080f", "UserManagement.User/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c4a63b44-c786-4ee0-9abe-09907d23dfdd", "Accounts.AccountSubHead/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c5446855-6c3f-49a1-8e17-e84f595061f3", "UserManagement.User/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c5f2c9a3-ddd3-41f0-99d0-a065c6aab9a6", "Accounts.AccountHead", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "cae8825f-9798-488c-aff2-fcdd1e36699a", "Accounts.JournalVoucher", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "cd465b4d-b673-4c37-b763-b0b7909d67e7", "Accounts.FeesBook", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "d77c1a0f-cd45-4fe3-958a-24c1d72cf258", "Accounts.FinancialYear/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "d8fef201-0ac4-4863-a0df-fcb0b21b7037", "UserManagement.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "df26dd1f-9007-49fc-b7db-79a9dc470507", "Accounts.AccountSubHead/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "e14ffd33-dc4b-4c03-92f6-18d0a4d2df1d", "Accounts.FinancialYear", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "e18ed70b-0d98-4c78-9f7a-f74ed0362f72", "Accounts.DebitVoucher/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "e39f4643-220d-4ba2-9604-c922ecad2b49", "Accounts.DebitVoucher", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "e44cef18-3568-43c0-baa8-02b1f8284e8a", "Accounts.AccountSubHead/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "e76d80c3-15ac-4538-a82e-499490fbc5b3", "Accounts.CreditVoucher/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "ee73924a-73ad-48b2-9e01-0c01c62b5d91", "Accounts.TransactionHead/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "f778951e-f311-48b5-98ea-b57ca607e0e2", "Accounts.FeesBook/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" }
                });

            migrationBuilder.UpdateData(
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: "0f1e2d3c-4b5a-6978-90ab-cdef12345678",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3339));

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: "a1b2c3d4-e5f6-7890-1234-56789abcdef0",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3314));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "0840e4a9-32fc-4bcd-ba4d-7a84817f9734",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3126));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "555cf380-0b29-465e-b005-4b07a9c3f93a",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3119));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "56f22682-94e7-4fc3-992c-5bdad9d4711f",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3150));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "a779e725-9d27-4f61-a3c7-06ce02a88e83",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3156));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "e935ec45-3028-4885-8f29-2f004c59b14a",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3135));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "fdf4e135-35ce-4c1d-aba1-2841c32efc86",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3162));

            migrationBuilder.UpdateData(
                table: "UnitOfMeasurements",
                keyColumn: "Id",
                keyValue: "d1c8a9e5-3b2c-4f0a-9c7e-8f5a6b7c8d9e",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3282));

            migrationBuilder.UpdateData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: "66620949-5066-474f-876f-9e79062e17e7",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 14, 6, 47, 51, 409, DateTimeKind.Local).AddTicks(3255));

            migrationBuilder.CreateIndex(
                name: "IX_VoucherItems_VoucherId",
                table: "VoucherItems",
                column: "VoucherId");

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_AccountHeadTypeId",
                table: "Vouchers",
                column: "AccountHeadTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_AccountSubHeadTypeId",
                table: "Vouchers",
                column: "AccountSubHeadTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VoucherItems");

            migrationBuilder.DropTable(
                name: "Vouchers");

            migrationBuilder.DeleteData(
                table: "FeatureEndpointMaps",
                keyColumn: "Id",
                keyValue: "e35b00b5-6064-4fdc-bf57-7519b4f874ee");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "00ab06ec-b7c7-4006-963e-50080cd98bb8");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "030b02b3-e8ae-4374-973e-a30cb0e2c1c9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0aaab875-cfb8-41ff-b011-c4fa8a3d116b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0ca29afa-e6d2-4e8e-afac-66e2ba684e4b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0df28ba5-1c12-4587-b2a3-16e463d08913");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "0f45ca35-5319-4aa7-948e-96ef03c33bfb");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "11a26769-8cb3-4a5f-89db-d062388b9def");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "15a6c9d4-7b64-47f0-b1fc-8a24a63f7b65");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1b2c9de3-7728-40e1-a94b-d0916c1d60ce");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1c5bf5d4-f173-45f4-95d8-59e095edac39");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "1d7987fe-b51b-424b-b2c4-0afed9a7b0b7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "20c8fdd8-2353-4946-8e55-d407fc7196d5");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "230a17ad-2a4e-4390-b9d2-2572a13a5cb7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "23f73bd5-ddca-4b73-afba-ddb2009e66ec");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "248fa115-82c6-4f38-b76f-6577b0263bdc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "26329568-ab79-4f91-b5aa-4b1364151dca");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "2ca38dae-1d95-4762-a4fe-54f7c96d2332");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "2d4df1e1-9539-4a40-b087-1e7dc4fa4cb2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "2df2612d-74a4-471b-9b96-e6e4a7bc8a09");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "322f6a25-1e2f-4969-bd12-def0313e3993");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "35b34a6b-264f-4186-87c9-e68fa84952ec");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "35f50e92-db08-4059-9ca7-9f02312b8491");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "367e46e7-e007-45a7-8f60-b8e0c78c4b84");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "39bc4d60-e7ce-455a-a3df-bb2eca891554");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3cb7b823-e504-4b6b-ad59-49d3963c8ccb");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3d6eccfe-255e-4bd4-ac87-33a8b460bd40");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "3d826b7f-7514-47e6-9fad-d7ff1dca4677");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "40901027-fd77-4682-b6c7-89e4576ca5cc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "40c754eb-b9da-479b-9ef7-d45d80b08a04");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "40c979dd-2cc7-4eb3-b23d-383e9d0e4766");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "43176cab-c487-4808-b63c-268421656aee");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "43823f3f-97cd-4a38-8c1c-2411482bc800");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "45ecd1f0-582e-4a9e-a957-3ab1f0a0d705");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5134ad7d-25b9-4259-8a79-05606cd5d0f7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "527dfbf6-d9c6-4438-b7a6-d8ec522699d7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "545afd8a-c96e-4add-b238-f3f02fcd935a");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "57602e63-49dc-49fb-8704-920cb1e6ef67");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "57ad5b04-4d58-49c3-b195-5d9652535f88");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5b6ad463-e5b2-46b5-91f2-1463c4b127a7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5e0a8b99-1452-4b2c-bd2a-66bce4486941");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5e6c69e9-dd7a-4cb3-9fa0-bc7ecdbf8411");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "5ff444ed-b7c2-459f-a6f0-e5a33c4756cb");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "657ffdf3-432a-44ec-a0bf-0c819dec17cd");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "65a8b9d0-1637-4059-995b-ceb9bfdcd780");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "65e3e067-2813-4c3d-a673-6116ad26b0d2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "66ff13c4-1930-476e-b2fd-079d6d2cf83f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "67f1624f-ca5f-42b4-8e34-c68f1667da97");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6a9dbcc6-f0fd-497f-9327-cfda6155bbc1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6d51e474-4fc0-4e04-88e9-4d9225421a82");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "6f573243-f9ad-4e16-b09e-2734ab542e5e");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "74411225-3fda-4e93-8c5f-007dec35bd03");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "74ccd516-520a-46fd-b87b-8153a57dcf03");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "798730aa-27e0-4697-a657-3b0e40885863");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "7cbb664b-ff67-40d8-8f5c-7ed84a352304");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "80220542-f355-46e0-a34c-47a06a1eb4a2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8292fdf6-b8e0-46d0-babc-3c91aa1c7fcc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "82f8ad87-8960-4085-bd42-e1fe40bbe113");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "83e78091-3935-4155-bf52-517d84eedbe2");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "85463019-49f9-48a6-9495-0ba3906f3606");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "86e99702-083d-48c1-80c4-d1b5258d87bc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "872a1923-e2d7-4658-8bcc-4ae5b75a57b7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8a40a147-8683-456b-ac0f-a5bc490f5152");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8cf4cc3f-3900-4530-ae42-ee907882cc4d");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "8ef034b6-8339-42dc-bde5-42ba5b3043bc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "924f92ed-0bef-498e-8d51-75dc7b103c02");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "94ed8590-dcf7-4c6c-b585-94d86ab48e25");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "96dc270a-eda5-4655-b10d-43ca53ea2be9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "97024fa2-b206-447c-9e51-060a813d70af");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "99ddab48-8124-4d0b-8295-e5a77ec0f5ea");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9ac72e78-7b7c-41d9-b9bd-33f5109a2602");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9ba69a31-698d-43bd-94e7-cee67ad645c1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9c9929a3-3963-42af-8ff9-793ced5994c1");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "9d61e3a0-0ba0-4636-b10d-0b865baaafc5");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a60af2da-eeec-45bd-9055-2cf4f99e6087");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a742b930-5a53-4844-af14-26c960f4ea26");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a83e80fb-3b2e-4187-8b09-78e4cdad9153");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a841c4fa-79c4-4a95-bacb-80fd68688680");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "a9f41505-70e4-4565-95c6-832fe6345806");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b263d22f-aa6a-4479-8910-ee96cfac3d39");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b37c1749-e89c-4d80-93f1-b67b11f2ac15");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b39bea09-2b55-447e-a295-2c882edddeac");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b3a0e278-55f8-4dad-aac3-378fa2b195a7");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b5080848-1871-4c98-8d62-09ebde6eea67");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b67bd2ee-bd14-4119-81aa-8e098f66b40f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b76449df-8d4f-4699-b557-9f0e488fd40c");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "b82b7f1a-b9d9-473e-badd-198d30067521");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ba12e8b9-ee3e-4019-8e87-ed0a3a60fa8d");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bad00c3b-8f36-49e3-b2bb-4f17b8d081b0");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "badd8439-6ed6-4f96-a763-d12a256779f3");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bf10a8fb-5b93-4881-8a34-d1b738a2ecee");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "bf59466e-fd9b-4045-a2fe-bb4b391d318b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c21979d3-1f96-489c-be79-42f35388c7b4");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c5d18d1d-2afd-4d87-b804-f0285f6aa567");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c681cad8-5894-4f80-893d-cf50988f4f6f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c8201312-0bf0-4bf3-b22d-c6eaeacbf6a9");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "c974847a-4514-431a-b6b5-021c7587a2a6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ca6dd028-d9bf-48d0-af65-7efdbcffddc5");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ce834d94-003e-4d7d-8702-c0b17760c4da");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "cfd6f8aa-672c-4758-a4ba-4eb32da16cdd");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d336116a-c05e-4254-aa88-84552ffb9b44");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d390442c-aff1-45bd-8f63-223d82e86f33");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d42b9bbd-1585-446c-a6dd-43597689fcb6");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d50f6ed3-13b2-461a-943f-345f49ca6e18");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d6f1ddf9-a27c-4d65-83dc-fb85b58da6cc");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d6f43e7d-598c-44d8-8b4c-7433e05f218d");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d748a516-5fb4-42b1-85c6-bee246c3c430");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d7f7db8e-050b-4b36-9a0f-eab3e274287e");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "d8acdd7d-95bb-4222-b66a-ab131345dc35");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "dc0bed84-e022-42ba-b7ac-d0df7f76524b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "dcfb1d5e-040c-4682-800f-4d4a117886e5");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "de4876c5-1078-43e6-9417-9b12ea5c3a38");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "df085bc9-c56e-4374-a1fb-7401de03b810");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "df36b9f3-0d9d-4ce9-ab99-4b373d9cb29c");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e0bb8657-7d05-4d63-80dd-bdb1b45b68c4");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e12044e2-4c6c-4a73-be9d-60245455a13f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "e5ffea19-7254-4648-9b27-fb05cead3b3f");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "eb10d5ce-390d-4356-917c-82d23a560952");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "ec33a0b1-477b-47e2-b13f-bc176b5d0265");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "eebc355c-5649-4734-8604-fdd4b3e22167");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f3e260c3-86b0-4a3b-83a4-1273f4995e61");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f56d37dc-b296-42c2-a628-24a029851c98");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "f8e5fec9-ec6e-40a2-bde0-f090d533fe6b");

            migrationBuilder.DeleteData(
                table: "FeatureModuleMaps",
                keyColumn: "Id",
                keyValue: "fa206d39-f6ec-4615-a287-4cd2e5f2a5e6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "001b8b51-f831-4a48-a85c-276a7a479f99");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "05cb330f-ce2f-42c5-8599-fa2f46785a72");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "1e7dbff3-d6f2-42ac-b0d1-15655c4e0493");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2482fdbd-87d3-4ea7-9595-90217cb900b5");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "27d3d47b-aa59-467e-87e0-287f39279e0a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2ce9dd2d-13a4-47c8-a365-ff77461a59b9");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2d5b7155-198f-4742-a30e-14d3c2eb4aab");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "2f2fc80d-c0f2-405e-b091-ad2f598c5771");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "30c07d34-7caa-4c06-9745-1dc7646c2ac6");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "316f9e66-eed6-4484-abdf-3489afa80e4a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "3843ea60-3c8d-466f-9135-9038dfcc87da");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "38ebe660-2263-4628-9b69-db8735cd0aaf");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "40dea575-e07a-4ff9-9973-466479bfb395");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "48ccd894-0fd3-45e9-9eb6-0ee9b2af4526");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "49a9958f-c90a-4741-a243-0fa873aadabc");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "4a3f5aa1-2b1b-4ff0-8306-b803eeb2873e");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "4bd745b4-ef8c-47cf-9cbf-9b1b57f82d6f");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "4e72dcc3-e91b-46d4-bef1-f0fec2e596ce");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "52de2c71-cd7a-4491-abe8-e68f5e6a4a5c");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "53538f2b-3e23-4d3e-bd22-28549f135154");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "55d30b01-509b-4694-9bb4-380d52d8f98c");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "5942a2ae-56ca-4b46-ac06-c9c3837a566a");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "641e5021-998c-47a1-84bc-930aebc2ed0b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "6df26954-a7df-4589-9bf2-2687124d8b8d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "72a12588-3481-4af8-8305-b43240f5ca6b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "7824dfa1-47f8-4c58-bf81-750bfb2c1dcc");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8aa7ea4e-9ebc-49dc-ae28-149b678abdd0");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "8aeec77f-bde8-42bd-8799-8e210654adec");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "91f64b58-1532-474f-aa9a-e63351e09b9b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "93aefbb3-1d5c-4100-9a96-9f52fb94e496");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "9471b9a2-4db6-4197-981f-5a66006fba29");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "a5f14800-a573-4ea0-a0d5-5c40e1da8f6d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "af059bde-4ff2-4c06-9448-9b86c1c9f398");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b05d7929-dbf7-4080-a481-a364686f0099");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b7075c5f-49b2-4abe-9ae7-62eea8e55703");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "b9917745-0683-444e-b6f8-5e5da5fe2861");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "bf1619a5-8cea-478c-8afe-172a41c6623d");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c08de5f7-b545-411b-b318-1d62d304de16");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "c96811c0-970e-4e61-989e-03883c57782b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "cc30a6b3-4045-4c2c-94cd-c6bc4086cd53");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "ce94b77e-484c-402a-812f-85903523d0ee");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d42f48ef-51d4-4e05-82f0-5f5bc338d29b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "d6bb6ee5-1d95-4700-95c6-26fd54a20155");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "db690c12-310c-4aa0-89a4-3da657995c6b");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "dbe0e3f7-426f-4b5a-b4be-97dbc3e20533");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "dcba8cbf-8d6a-4594-ab7f-689583801cb7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "dda4121f-019a-497c-9001-7060a3d2cad7");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e12d84de-3e93-4bc7-b025-cac4a1ac8643");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e7bec8e5-8e33-482d-b774-77d5957599ae");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "e9ec6a2d-a607-4929-aa1f-198968ff0a33");

            migrationBuilder.DeleteData(
                table: "FeatureRoleMaps",
                keyColumn: "Id",
                keyValue: "f6d6fca5-b4fb-4f34-865c-ceb99af8027b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "011af44b-28dc-470d-8521-b04bc47f94e3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "06c0ddac-d9b3-4ead-acfb-8426a3863ed3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0899a4e9-2d35-497b-9ca9-bfa5517123ff");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0af0e2c1-f3e8-41a8-8eb7-485257a190ae");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "0dae107a-d53d-48fc-88a9-05401480e418");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "17270850-bd3d-46fd-b9ba-ea341909b2e6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "1d38b88c-31b8-4a28-bbd4-163ba1e223a6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2367f657-7e6c-4331-9a92-f4c08941960b");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "26964c11-4849-4cd5-b8c6-5c33f5e02061");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "2d8941b7-0b7d-41bd-afa1-e44b4040db87");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3d7a08f9-44c4-411f-a155-e89a66316f00");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "3f39018c-7241-46a2-9092-fa2de19cd8ed");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "418cd276-ea1d-46a2-8fda-f2360de4390f");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "429a7760-ebde-4bbd-826c-73c52787aea0");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "4ed32359-51a4-4d35-8e30-c90f6dd58550");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "53490fab-32e2-43f9-937d-a816a0771c81");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "564eb6f4-7195-4eec-ae30-87c3062e84bf");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "57d6c0f7-4442-4428-87c1-79fe63c23877");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "587be454-578f-412e-90d8-d53a43eaeddc");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "61906fa6-a9eb-4765-8da4-2825755f7cb5");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "621e7f4d-f7e4-4a89-b405-5ab48c3f7875");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "632d3011-3395-42c1-8077-68341231798a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6561dc77-c735-4a1e-a13f-28edfa698eb5");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6615c3bb-e707-4c17-9504-85410f25e79d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6f40e01a-0115-4c48-bba6-5a561bba1725");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "6f6b9178-76d2-42d0-bd17-eb2e6203f2b8");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7329b725-e81e-4394-875c-328db38b1f67");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "73f015d9-06df-40a4-98a1-676c3756984c");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "75010d92-42f5-481d-9201-87ed4ab39687");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "7d592295-e75c-4a6a-961f-ed32f17938fa");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "8221047d-42d5-4b28-a77f-7150a44b21a8");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "a8aa0b23-4183-40e0-8dad-5f1b52ba718f");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "b0503500-5054-420f-800c-d08130949b82");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "ba5d0459-0571-4646-bd05-1e934abc6da1");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "bd0f3b88-9152-4842-8244-70e20178080f");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c4a63b44-c786-4ee0-9abe-09907d23dfdd");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c5446855-6c3f-49a1-8e17-e84f595061f3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "c5f2c9a3-ddd3-41f0-99d0-a065c6aab9a6");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "cae8825f-9798-488c-aff2-fcdd1e36699a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "cd465b4d-b673-4c37-b763-b0b7909d67e7");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d77c1a0f-cd45-4fe3-958a-24c1d72cf258");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "d8fef201-0ac4-4863-a0df-fcb0b21b7037");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "df26dd1f-9007-49fc-b7db-79a9dc470507");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e14ffd33-dc4b-4c03-92f6-18d0a4d2df1d");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e18ed70b-0d98-4c78-9f7a-f74ed0362f72");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e39f4643-220d-4ba2-9604-c922ecad2b49");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e44cef18-3568-43c0-baa8-02b1f8284e8a");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "e76d80c3-15ac-4538-a82e-499490fbc5b3");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "ee73924a-73ad-48b2-9e01-0c01c62b5d91");

            migrationBuilder.DeleteData(
                table: "OrganizationFeatureMaps",
                keyColumn: "Id",
                keyValue: "f778951e-f311-48b5-98ea-b57ca607e0e2");

            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "PaymentTransactions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberId",
                table: "PaymentTransactions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentScheduleId",
                table: "PaymentTransactions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberId",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Adjustments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AdjustmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SequenceId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Adjustments_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Deposits",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepositDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepositType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SequenceId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deposits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Deposits_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    BloodGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameBangla = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeMobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassportNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipWithNominee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TIN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountNumber = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Accounts_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AdjustmentItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AdjustmentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdjustmentItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdjustmentItems_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AdjustmentItems_Adjustments_AdjustmentId",
                        column: x => x.AdjustmentId,
                        principalTable: "Adjustments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AdjustmentItems_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DepositItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DepositId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositItems_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DepositItems_Deposits_DepositId",
                        column: x => x.DepositId,
                        principalTable: "Deposits",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DepositItems_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentSchedules",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MemberId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastPaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentScheduleStatus = table.Column<int>(type: "int", nullable: false),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ScheduleType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "0786511b-2032-4082-959d-1e11d9f240f6",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(3953));

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "3a650e6f-643c-4ce1-960c-f475ed57b462",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(3944));

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "85b2cbea-aa9f-4411-9c18-0a4a811d8b89",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(3951));

            migrationBuilder.UpdateData(
                table: "AccountHeadTypes",
                keyColumn: "Id",
                keyValue: "c06f8676-d30b-40a8-a2ff-78cec0bcc17f",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(3949));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "0f67a713-44ab-44bc-8ffc-46c6c5351e85",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4041));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "0ffb7118-c11f-4e7d-bc4d-b218b73bbfae",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4011));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "47dd523d-8475-4fdd-b144-075a9bac6f31",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4043));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "6aaf5ab6-80ca-4e3a-9650-3ce7f7cab17b",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4035));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "973631c2-638f-493c-9d19-ddb829d908e1",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4039));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "b74edf09-f843-4b3f-85eb-d5f7085dc68c",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4022));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "bdaad283-c388-45af-95ca-60606a4c19c0",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4008));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "de7a3281-7288-4100-aa64-3f1caa03e9d4",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4048));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "e502d7dc-ed1f-43a8-bcf6-ad55d0605dd4",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4013));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "e8313ac9-5f15-412c-8117-64f14cdd7bf1",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4045));

            migrationBuilder.UpdateData(
                table: "AccountSubHeadTypes",
                keyColumn: "Id",
                keyValue: "f5b4a023-73a3-4b19-9528-cfb714b71825",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4037));

            migrationBuilder.UpdateData(
                table: "ActionGroup",
                keyColumn: "Id",
                keyValue: "e1f3b1a4-2f4e-4d2b-8c8e-3f4d5a6b7c8d",
                column: "Entities",
                value: "e33e6fa1-0323-46ae-869a-105bd1753359,5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041");

            migrationBuilder.UpdateData(
                table: "ActionGroup",
                keyColumn: "Id",
                keyValue: "f8e7d6c5-b4a3-2b1c-0d9e-8f7a6b5c4d3e",
                column: "Entities",
                value: "05085c3a-1dec-42ca-973b-9025b1fd0a43,1e4f853f-f596-4dc2-bf72-3f58c79a401f");

            migrationBuilder.InsertData(
                table: "AppFeatures",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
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
                    { "Transactions.PaymentSchedule", "Transactions.PaymentSchedule" }
                });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountHead",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3638));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountHead/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3641));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountHead/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3644));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountSubHead",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3647));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountSubHead/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3650));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.AccountSubHead/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3652));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.CreditVoucher",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3673), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.CreditVoucher/Add",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3676), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.CreditVoucher/Edit",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3679), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.DebitVoucher",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3681), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.DebitVoucher/Add",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3684), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.DebitVoucher/Edit",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3687), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.FinancialYear",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3628));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.FinancialYear/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3631));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.FinancialYear/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3634));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.JournalVoucher",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3692), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.JournalVoucher/Add",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3695), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.JournalVoucher/Edit",
                columns: new[] { "CreatedDate", "ModuleType" },
                values: new object[] { new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3697), 10 });

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3624));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.TransactionHead",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3655));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.TransactionHead/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3659));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.TransactionHead/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3667));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Accounts.Voucher.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3670));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Branch",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3713));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Branch/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3718));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Branch/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3720));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Company",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3704));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Company/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3707));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.Company/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3710));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Company.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3701));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Dashboard",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3485));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Dashboard.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3477));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3723));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.Product",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3804));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.Product/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3807));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.Product/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3810));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductBrand",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3796));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductBrand/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3799));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductBrand/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3801));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductCategory",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3785));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductCategory/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3788));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.ProductCategory/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3793));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.UnitOfMeasurement",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3726));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.UnitOfMeasurement/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3731));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Inventory.UnitOfMeasurement/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3779));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3813));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.ProductPurchase",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3835));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.ProductPurchase/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3838));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.ProductPurchase/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3843));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Supplier",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3827));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Supplier/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3830));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Supplier/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3832));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Warehouse",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3818));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Warehouse/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3821));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "Purchase.Warehouse/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3824));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.MenuGroup",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3489));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Organization",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3492));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Organization/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3495));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Organization/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3498));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.OrganizationSetting",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3501));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Role",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3506));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Role/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3512));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.Role/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3515));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.User",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3518));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.User/Add",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3521));

            migrationBuilder.UpdateData(
                table: "AppModules",
                keyColumn: "Id",
                keyValue: "UserManagement.User/Edit",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3523));

            migrationBuilder.InsertData(
                table: "AppModules",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "Icon", "IconType", "IsActive", "IsMenuItem", "ModifiedBy", "ModifiedDate", "ModuleType", "Order", "ParentModuleId", "Path", "Title" },
                values: new object[,]
                {
                    { "Registration.MenuGroup", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3526), "person_add", "material-icons-two-tone", true, true, null, null, 0, (short)7, null, "", "Registration" },
                    { "Transactions.MenuGroup", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3550), "account_balance", "material-icons-two-tone", true, true, null, null, 0, (short)8, null, "", "Transaction" }
                });

            migrationBuilder.InsertData(
                table: "ApprovalHierarchies",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "EntityId", "EntityType", "IsActive", "ModifiedBy", "ModifiedDate", "NodeId", "OrganizationId", "ReferenceId" },
                values: new object[,]
                {
                    { "54606759-7630-48fe-b12d-2571ef98fb5e", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "27f9be7e-9884-49ac-be45-a5191f1dd978", (short)2, true, null, null, "User", null, null },
                    { "8d492eb9-7d90-40f8-a31e-ccc057551a84", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "e33e6fa1-0323-46ae-869a-105bd1753359", (short)2, true, null, null, "User", null, null },
                    { "a4b72655-632a-40a1-be08-5d58d7410e8c", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "b4a1c172-9fe1-47a5-9c07-276d0facd37d", (short)2, true, null, null, "Admin", null, null },
                    { "c879227d-287a-48db-a720-60121fabd1e3", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "05085c3a-1dec-42ca-973b-9025b1fd0a43", (short)2, true, null, null, "Admin", null, null }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a23ca0fb-b814-420e-927e-3a57e84d4eb4",
                columns: new[] { "ConcurrencyStamp", "MemberId", "PasswordHash" },
                values: new object[] { "ab128500-c8d0-4b89-a37c-94fa8a10c74b", null, "AQAAAAIAAYagAAAAEC67+Y2olfzo0aYDpOd5/NuBuJ+StAFHYQUIlnkUeon4xb28a/lL56SfmreQG4GIBw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b9095060-2867-49f9-ae58-e868a7843603",
                columns: new[] { "ConcurrencyStamp", "MemberId", "PasswordHash" },
                values: new object[] { "5f7509e3-e933-4e5f-a827-534f0fabd5e2", null, "AQAAAAIAAYagAAAAEM8nVp16thYRt0PxcHN9S4xeUX/Ep2ZszZkjl88yWVyaI1hf/TOkVnGcHHy3zKS9oA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c7c72adf-e0e7-4e8b-9d05-86674ad81584",
                columns: new[] { "ConcurrencyStamp", "MemberId", "PasswordHash" },
                values: new object[] { "e501d9cd-566f-4e5b-9481-22c8e0f01a3d", "84d9de27-8127-422f-8eef-40630b304681", "AQAAAAIAAYagAAAAEBa+iIXLcKkmOYV1ZF3yXUdTldUpYL8BHNbNxp7CDwyfm9FVKL3spsZdHFEW+yxgfA==" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: "496f908b-8ca6-4fea-b1d3-e031bc04d4e4",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4207));

            migrationBuilder.UpdateData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: "e4cf48ff-b5a5-4f82-8d66-9f956cbe02f3",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4169));

            migrationBuilder.InsertData(
                table: "EntitySubscriptionSettings",
                columns: new[] { "Id", "EntityId", "EntityType", "SubscriberId", "SubscriberType" },
                values: new object[] { "48e25718-d5d0-4b8b-9386-c1e2ce9bd2a7", "84d9de27-8127-422f-8eef-40630b304681", 4, "c7c72adf-e0e7-4e8b-9d05-86674ad81584", 3 });

            migrationBuilder.InsertData(
                table: "FeatureEndpointMaps",
                columns: new[] { "Id", "Action", "Controller", "FeatureId", "ResourcePath" },
                values: new object[] { "a5fea59a-b78b-45e2-a527-8329093e5796", "get", "Dashboard", "Dashboard", "dashboard/get" });

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    { "00d1c479-6a87-481f-a8bf-6b15f5578c12", "Inventory.Product/Add", "Inventory.Product" },
                    { "05900d49-ad4c-471d-98c1-6a72d3ffd48f", "Dashboard", "Dashboard" },
                    { "062f8dea-ea67-485f-8211-3d90d819986b", "UserManagement.User/Add", "UserManagement.User" },
                    { "0eec3e64-c362-4f6c-b221-7c9a5ea85336", "Inventory.UnitOfMeasurement", "Inventory.UnitOfMeasurement" },
                    { "13cd1e7c-5f5a-4a13-9375-c8007f7d29b2", "Company.Company", "Company.Company" },
                    { "15010390-5e74-497b-b689-c7df66088ff7", "Accounts.JournalVoucher", "Accounts.JournalVoucher" },
                    { "178765ab-6470-46d7-99df-051c26b2b8ea", "UserManagement.User/Edit", "UserManagement.User" },
                    { "18f25763-3c75-4924-9848-b9527597b1ec", "UserManagement.Organization/Edit", "UserManagement.Organization" },
                    { "19c02cec-f2a9-458d-a8ed-ce30e5270a00", "Accounts.AccountSubHead", "Accounts.AccountSubHead" },
                    { "19d7cf47-d34f-41ef-89b0-500c5a893b52", "Company.Branch/Edit", "Company.Branch/Edit" },
                    { "1aa34fe6-503b-4b04-939f-7ba86674a196", "Purchase.Warehouse/Add", "Purchase.Warehouse" },
                    { "1c6aae60-fa9b-4eeb-89b4-11a544757d41", "Accounts.CreditVoucher/Add", "Accounts.CreditVoucher/Add" },
                    { "1eb88165-66ba-4f2d-830d-8eda44e8ba90", "Accounts.JournalVoucher/Edit", "Accounts.JournalVoucher" },
                    { "20fa0183-32b5-4c54-bd07-1338c1907752", "Accounts.JournalVoucher/Add", "Accounts.JournalVoucher/Add" },
                    { "236045a2-e2e4-43d3-8f14-bafe2baac26b", "Accounts.CreditVoucher/Add", "Accounts.CreditVoucher" },
                    { "2632e58b-ac56-4e9a-bfb9-d7ffa3dbbdbb", "Dashboard.MenuGroup", "Dashboard.MenuGroup" },
                    { "26cbf880-5620-4ad1-b95b-2cf523548785", "Company.Branch/Edit", "Company.Branch" },
                    { "320c29e7-cb7f-4697-8f6c-ba86fa070abc", "Accounts.CreditVoucher", "Accounts.CreditVoucher" },
                    { "3244e721-e95c-498a-8943-1352f81b46e1", "Accounts.FinancialYear/Delete", "Accounts.FinancialYear" },
                    { "32588f96-f79d-4f86-bd49-988344c95a4c", "Accounts.AccountHead/Edit", "Accounts.AccountHead/Edit" },
                    { "35120875-14ad-410b-9b4c-7c276b86e661", "Inventory.ProductBrand/Add", "Inventory.ProductBrand/Add" },
                    { "35865800-bfe8-4496-a9fe-ac92e3ef946b", "Accounts.TransactionHead/Add", "Accounts.TransactionHead/Add" },
                    { "366bd02c-109c-4c8d-b230-7871742df4b8", "Purchase.Supplier/Add", "Purchase.Supplier/Add" },
                    { "3ac532bb-535f-4533-a4db-51ed67a35668", "UserManagement.User/Add", "UserManagement.User/Add" },
                    { "3b885ca3-236e-47b5-9ceb-3151feb45cd2", "Accounts.FinancialYear/Add", "Accounts.FinancialYear" },
                    { "3d71e0d9-ba22-47af-9161-dec8c2c4a61c", "UserManagement.Organization/Delete", "UserManagement.Organization" },
                    { "3dc94339-644a-432c-96c4-8256d47af3d4", "Company.Branch/Add", "Company.Branch/Add" },
                    { "3e7ae25c-116d-4eee-ac0f-7ed1b51472ff", "Accounts.TransactionHead", "Accounts.TransactionHead" },
                    { "3e9963a3-4484-48e2-ad8e-9baf81e3c317", "Accounts.DebitVoucher/Edit", "Accounts.DebitVoucher" },
                    { "417a7b73-18a3-4a27-9180-eba65eda78ee", "Accounts.FinancialYear/Edit", "Accounts.FinancialYear/Edit" },
                    { "41cc1b69-658f-4161-a8f2-aaf0e77dff96", "UserManagement.Role/Edit", "UserManagement.Role/Edit" },
                    { "45e0055e-6ae3-4fb2-a981-de9fe0432d85", "Inventory.ProductBrand", "Inventory.ProductBrand" },
                    { "49200387-8c0e-4837-a5c5-3ae20bc29723", "Purchase.Warehouse/Add", "Purchase.Warehouse/Add" },
                    { "4fe0fe41-ac97-4b6c-ab48-42450cabc5e9", "Accounts.JournalVoucher/Delete", "Accounts.JournalVoucher" },
                    { "53223a46-f070-4c09-9120-601ea4d16fc6", "UserManagement.Role/Delete", "UserManagement.Role" },
                    { "5540f3ca-3741-4fa6-bb72-e7ffd9f8ac4d", "Company.Company/Edit", "Company.Company/Edit" },
                    { "58b3ecb7-ade6-4327-af1b-0c18ec2adc99", "UserManagement.Organization/Add", "UserManagement.Organization" },
                    { "59909da1-1dc2-41c7-91e3-a744ca967c9f", "Accounts.TransactionHead/Edit", "Accounts.TransactionHead/Edit" },
                    { "5cd0d31b-f0b4-4ba4-80c5-70c7fa8dffee", "Purchase.Warehouse", "Purchase.Warehouse" },
                    { "5f7d1251-ea8a-472b-8b46-a33e30504b2f", "Company.Company/Edit", "Company.Company" },
                    { "5fd4a07b-4299-4cd3-8a24-4213834b69f6", "Accounts.AccountHead/Edit", "Accounts.AccountHead" },
                    { "619dcaaa-d271-4ec0-a03a-bdd98ce08aa7", "Purchase.Supplier/Add", "Purchase.Supplier" },
                    { "633fc69e-893b-45a5-95af-4d1500cfd57e", "UserManagement.Organization/Add", "UserManagement.Organization/Add" },
                    { "64105a93-5b8e-4fd1-a3db-b1685e926e37", "UserManagement.User/Delete", "UserManagement.User" },
                    { "675f6b4e-b099-46b6-a07d-78032077213a", "Inventory.ProductCategory/Add", "Inventory.ProductCategory" },
                    { "678cab23-8e88-4cad-a483-aefdb2c20832", "Accounts.DebitVoucher/Add", "Accounts.DebitVoucher" },
                    { "6812bfe6-485b-4306-a360-3a6245061750", "Accounts.FinancialYear", "Accounts.FinancialYear" },
                    { "692440ae-b6b3-4be1-9c8b-45e46d0630bb", "Accounts.JournalVoucher/Add", "Accounts.JournalVoucher" },
                    { "6d2e9eec-8ef2-496b-9125-0257b86f5b1b", "Accounts.DebitVoucher/Edit", "Accounts.DebitVoucher/Edit" },
                    { "6f4a159e-bf9f-4603-93a7-19ced6898895", "Accounts.AccountHead/Add", "Accounts.AccountHead" },
                    { "72d8ac3b-674e-4ea5-b91c-a021adffa6f2", "Accounts.DebitVoucher/Add", "Accounts.DebitVoucher/Add" },
                    { "74514dd9-f4d6-4b5f-8807-3c3b6288f87d", "Purchase.PurchaseOrder/Edit", "Purchase.ProductPurchase" },
                    { "758b35ae-9db2-43a0-a678-44b04c71f723", "Accounts.AccountSubHead/Edit", "Accounts.AccountSubHead/Edit" },
                    { "76905eb0-46c4-441a-a40f-c58865792ba0", "UserManagement.MenuGroup", "UserManagement.MenuGroup" },
                    { "76deff63-158e-4bdb-bd9f-b99be2707ba7", "UserManagement.Role/Add", "UserManagement.Role" },
                    { "78ca3190-86c3-47a5-a927-73b2e4749a12", "Inventory.ProductCategory/Delete", "Inventory.ProductCategory" },
                    { "7d8f8ba6-b315-41db-ac2f-c7f08fbc825a", "Company.Branch", "Company.Branch" },
                    { "7ff1ded8-d9eb-4d17-a06f-281759c71e2a", "UserManagement.Organization", "UserManagement.Organization" },
                    { "83ca90cc-b979-44da-8547-cc7a5b113251", "Accounts.CreditVoucher/Edit", "Accounts.CreditVoucher/Edit" },
                    { "8b345e37-1bf3-4217-8ceb-0fa9c9580b25", "Accounts.AccountHead", "Accounts.AccountHead" },
                    { "8b792d58-7fd1-4199-b87e-16c75b224869", "Accounts.CreditVoucher/Delete", "Accounts.CreditVoucher" },
                    { "8e9a6f68-91be-49f6-b613-12d7837b6b74", "Company.Company/Add", "Company.Company/Add" },
                    { "8efbb914-9f79-48bf-bbe8-b2ba096d4503", "Accounts.CreditVoucher/Edit", "Accounts.CreditVoucher" },
                    { "90767bc7-9615-41d3-91e9-0ea1e35d2c03", "UserManagement.Role/Add", "UserManagement.Role/Add" },
                    { "91684176-762e-4688-858d-912af98e34de", "Purchase.Warehouse/Edit", "Purchase.Warehouse/Edit" },
                    { "92bc2ccf-2d4a-4953-8bab-9a11244d9277", "Inventory.Product", "Inventory.Product" },
                    { "9c59701c-c276-4b17-bd58-ea1a3cb3269b", "Inventory.ProductBrand/Add", "Inventory.ProductBrand" },
                    { "9d5bd5d8-4b66-4968-9c77-322a09d2f4ba", "Inventory.ProductCategory/Edit", "Inventory.ProductCategory/Edit" },
                    { "9dcd7349-727c-4dfe-bd81-bead6e5e5057", "Inventory.ProductBrand/Edit", "Inventory.ProductBrand" },
                    { "9f88c2d3-4375-4fff-9d89-aecee6167f26", "Accounts.Voucher.MenuGroup", "Accounts.Voucher.MenuGroup" },
                    { "9ffe9092-022c-4181-91d2-9022924b70b9", "Accounts.AccountHead/Add", "Accounts.AccountHead/Add" },
                    { "a0b16d0c-c7e6-4ea8-bc9e-5e91ad9b3dc4", "UserManagement.OrganizationSetting", "UserManagement.OrganizationSetting" },
                    { "a36894b5-a176-40c2-8582-1cd5a87852ed", "Accounts.AccountSubHead/Edit", "Accounts.AccountSubHead" },
                    { "a4d4b159-b221-4c57-9baf-88734f564a5b", "Inventory.UnitOfMeasurement/Add", "Inventory.UnitOfMeasurement" },
                    { "a5e364af-71f9-4110-8334-5be96a80abdf", "Purchase.PurchaseOrder/Delete", "Purchase.ProductPurchase" },
                    { "a72a3b5a-2162-44b0-9a93-ab7f948c12a4", "UserManagement.Organization/Edit", "UserManagement.Organization/Edit" },
                    { "a9712b2f-e0be-4562-ad6e-20026ec45238", "Purchase.Supplier/Edit", "Purchase.Supplier/Edit" },
                    { "a979aa08-4d30-4f84-a41a-57ec4bb7e5ed", "Purchase.PurchaseOrder", "Purchase.ProductPurchase" },
                    { "aa95641f-ca67-4920-a35c-570d2dbdec5f", "Purchase.Supplier/Edit", "Purchase.Supplier" },
                    { "ac37a401-16c7-4dd3-96d9-294c3a40ee3a", "Accounts.DebitVoucher", "Accounts.DebitVoucher" },
                    { "ac40c5bd-b104-4d4c-af7f-7d5372dd0e09", "UserManagement.User/Edit", "UserManagement.User/Edit" },
                    { "ae3c7a38-8c4b-4cab-9787-6b1034d750be", "Inventory.UnitOfMeasurement/Edit", "Inventory.UnitOfMeasurement/Edit" },
                    { "aea75fac-10ab-479a-b4a7-44357318c67a", "Inventory.UnitOfMeasurement/Edit", "Inventory.UnitOfMeasurement" },
                    { "b1da4dc7-f463-4065-a5de-ec821c794cf6", "Accounts.DebitVoucher/Delete", "Accounts.DebitVoucher" },
                    { "b36ec3bd-9aac-4bdc-b320-96a6c51234c1", "Company.Branch/Add", "Company.Branch" },
                    { "b3875748-5de0-4379-9919-0f886b3b66b0", "Inventory.ProductCategory/Edit", "Inventory.ProductCategory" },
                    { "b4e5ce5c-feae-4def-bf40-f6b98683de52", "Accounts.TransactionHead/Delete", "Accounts.TransactionHead" },
                    { "b824d4ef-874b-4e78-8356-95b4c2639bb9", "Accounts.TransactionHead/Edit", "Accounts.TransactionHead" },
                    { "ba029e95-8a31-4df8-a163-c529f3df8ed3", "Purchase.PurchaseOrder/Edit", "Purchase.ProductPurchase/Edit" },
                    { "ba9031b7-74f6-4657-b7ec-b07b5db1eee3", "Accounts.FinancialYear/Add", "Accounts.FinancialYear/Add" },
                    { "bb7ea1e4-efc4-4a74-81a2-87c1c80b9702", "UserManagement.User", "UserManagement.User" },
                    { "bd91d769-4c41-45c3-8034-12c69cc6236b", "Accounts.FinancialYear/Edit", "Accounts.FinancialYear" },
                    { "be965386-daa2-4d01-80ec-a84c2bbfc003", "Inventory.Product/Delete", "Inventory.Product" },
                    { "c489c8ad-5171-4f63-a404-c8e8ec8aa2b4", "Accounts.JournalVoucher/Edit", "Accounts.JournalVoucher/Edit" },
                    { "c4f1b2c8-0aca-4409-8fa7-b6fa03492072", "Accounts.AccountHead/Delete", "Accounts.AccountHead" },
                    { "c4fd6fb8-817d-4b7c-8f94-af6067d577c3", "UserManagement.OrganizationSetting/Add", "UserManagement.OrganizationSetting" },
                    { "c79857d6-6d03-4f90-8286-029c77f0ab02", "Company.Branch/Delete", "Company.Branch" },
                    { "ca8ad232-452e-4166-9856-316e75d153f2", "Purchase.Supplier/Delete", "Purchase.Supplier" },
                    { "ccc43679-e709-46a2-a310-01629e8e3af1", "Inventory.ProductBrand/Delete", "Inventory.ProductBrand" },
                    { "cd68a613-d17f-44a0-9784-70e94ab7a1f5", "Inventory.MenuGroup", "Inventory.MenuGroup" },
                    { "d1e33389-6ce5-4b13-93b0-2a1215563568", "UserManagement.Role", "UserManagement.Role" },
                    { "d345badb-f09a-4d44-bebe-99f91cb2e373", "Company.Company/Add", "Company.Company" },
                    { "d95ca898-64c6-41ed-96f6-4620930efc2f", "Purchase.Warehouse/Delete", "Purchase.Warehouse" },
                    { "d9f8b8d4-6f2d-4d5f-a988-811114e23ffc", "Accounts.TransactionHead/Add", "Accounts.TransactionHead" },
                    { "da70df04-0bc9-4b30-9ccf-1afdc84be7ea", "Purchase.Supplier", "Purchase.Supplier" },
                    { "db48c944-a72e-4fd1-bde5-e6824db1c1a6", "Company.Company/Delete", "Company.Company" },
                    { "ddb430a2-6666-497a-98bc-6c2abfca8121", "Accounts.MenuGroup", "Accounts.MenuGroup" },
                    { "deab8d25-9e13-4e90-942f-b200f8a2027c", "Purchase.Warehouse/Edit", "Purchase.Warehouse" },
                    { "dff3e33e-faad-4fe7-84a9-bcb8ce0ff07f", "Inventory.ProductBrand/Edit", "Inventory.ProductBrand/Edit" },
                    { "e029c578-22c6-4250-bd35-e61621ca3ff6", "Accounts.AccountSubHead/Add", "Accounts.AccountSubHead/Add" },
                    { "e0d48872-486c-4a3d-9d8f-01ba0cd2b232", "Inventory.ProductCategory/Add", "Inventory.ProductCategory/Add" },
                    { "e17f9d06-e7a6-4e77-ba70-92e976a53a38", "Inventory.Product/Edit", "Inventory.Product" },
                    { "e35a6129-5ce6-4044-80ea-32da275129e8", "Inventory.Product/Add", "Inventory.Product/Add" },
                    { "ebeaa6f5-7c21-4991-9106-d6b68b3d96f2", "Inventory.Product/Edit", "Inventory.Product/Edit" },
                    { "ee671c2d-eda6-4408-bdf8-91a7309fff40", "Inventory.UnitOfMeasurement/Delete", "Inventory.UnitOfMeasurement" },
                    { "eef4d58b-0ef5-4f9b-a7f4-4277abe61a13", "Company.MenuGroup", "Company.MenuGroup" },
                    { "f02831ea-c3cb-4460-8565-1333eac1e068", "Inventory.UnitOfMeasurement/Add", "Inventory.UnitOfMeasurement/Add" },
                    { "f0d72bf2-fad5-4ca3-b332-83a2235a078e", "Accounts.AccountSubHead/Add", "Accounts.AccountSubHead" },
                    { "f30097bc-7aca-4658-b939-8ecbbeb4b51b", "Inventory.ProductCategory", "Inventory.ProductCategory" },
                    { "f3e4f92d-5599-428d-9dce-ed8915a411d1", "Purchase.PurchaseOrder/Add", "Purchase.ProductPurchase" },
                    { "f44eb222-cb04-4d74-ba16-7a72a6b74323", "Purchase.PurchaseOrder/Add", "Purchase.ProductPurchase/Add" },
                    { "f7aa4681-b896-463f-9502-b2ad6cefa431", "Accounts.AccountSubHead/Delete", "Accounts.AccountSubHead" },
                    { "fc5c7687-4088-4ec4-a9be-f521d85e9bd1", "UserManagement.Role/Edit", "UserManagement.Role" }
                });

            migrationBuilder.InsertData(
                table: "FeatureRoleMaps",
                columns: new[] { "Id", "FeatureId", "RoleId" },
                values: new object[,]
                {
                    { "01035486-85de-4026-8c83-fcb5de8bbbf8", "Accounts.AccountHead/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "034798c4-5182-4ee8-a7d3-ef649f6fb04d", "UserManagement.User/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "0547c68b-8ed8-4da0-ad77-2e28fc49bca0", "Accounts.TransactionHead", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "163ecd43-ec1a-4874-a9d5-cec5d1c683b3", "Accounts.FeesBook/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "1793fcbe-8dad-46c3-91e7-7baef7706e96", "UserManagement.User/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "22852d7d-fdaa-408e-9717-464085c0ae07", "Accounts.AccountHead", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "22f0344f-f5b9-4c83-bff9-c5c7324d8c1a", "Accounts.FeesBook/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2382c535-c90d-463b-9145-fd45c907dea7", "Accounts.CreditVoucher", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "28df26be-0fdf-422f-a7b1-9d781ab4d9f5", "UserManagement.Role/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2ba47656-67a7-4971-b991-49375e2d55a0", "UserManagement.User/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "2d89912c-9f0a-47ea-ba96-ff9272373d52", "Accounts.CreditVoucher/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "31fe4bf5-c70e-492d-81f2-418a113ccf70", "Accounts.DebitVoucher/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "355d9856-54b3-4fa2-922d-0cc0805e329a", "UserManagement.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "402c3382-d71e-4084-aa60-9617a716f21b", "Accounts.FeeParticulars/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "40ca7586-9d94-49ed-86d9-d758757ca97d", "Accounts.FinancialYear/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "45ca970b-0564-46cb-9191-5ca16b73c23d", "Accounts.FinancialYear/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "48b0a9b3-24cd-4e63-87e2-5d2be06ea909", "UserManagement.Role", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "54ff7198-adb3-46f4-bb7c-9c0101b7ffe4", "Accounts.TransactionHead/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "571771c1-4785-4646-ae24-5a2b441fd372", "Dashboard", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "585ee34b-e495-46ed-9193-43bf862ce003", "Accounts.FeesBook/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "5935c01f-8378-45a1-a778-54d02bc49264", "Accounts.AccountSubHead/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "5dc02477-0f8f-4307-88ac-c516b594aaa7", "Accounts.DebitVoucher/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "5e066eee-68ae-461c-8429-d22a009b87e2", "Accounts.DebitVoucher", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "62e000a3-88a3-4d26-927c-7613302a46a2", "Accounts.AccountHead/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "712d820b-ad59-4411-9f3d-5689123bc169", "Accounts.TransactionHead/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "768d0102-cf44-483c-a00d-390e862b552b", "Accounts.Voucher.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "7d68c827-1a9c-4cd1-8ebf-e6023d0afc55", "UserManagement.Role/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "80ad0c5d-f580-4410-a7f1-63c0796ef086", "Accounts.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8ad6d419-4ecd-48b6-981c-7daf0cfdb280", "Accounts.DebitVoucher/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8ae6bad4-dab4-4fe1-8142-77eb42062647", "Accounts.CreditVoucher/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8b3a4957-cc66-4b01-be2e-a27bb839903a", "Accounts.FinancialYear/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8e31f1ac-2697-4e7f-a927-1c80567e4276", "Accounts.AccountSubHead/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "9260b7aa-4eab-4576-94a7-d2ac2bfc83c3", "Accounts.FeeParticulars/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "9d54a926-0a3b-4a8a-aff9-992f5de57e05", "Accounts.CreditVoucher/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "a77778a8-6559-4a86-a8bb-75abc4d3b6d9", "Dashboard", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "a967eec4-168c-4f1a-84be-a02726bf475d", "Accounts.FinancialYear", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "aa3ba9fd-7008-4a34-b51e-3c81b90d29cd", "Accounts.JournalVoucher/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "ab96ce68-a02e-4b63-ba83-73a7bdc332ef", "UserManagement.Role/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "ac01d347-009b-4a85-bfca-24266082cd23", "Accounts.AccountSubHead", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b3a8b8f9-3ee6-49b2-9ca5-1e9879b4a686", "Accounts.JournalVoucher/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b4d9f93e-a0b6-40fe-9b40-0a01f0b75992", "Accounts.JournalVoucher/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b748c88c-e43d-450c-899a-53b6d95cb486", "Accounts.FeesBook", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "c1ed1415-fa36-4262-a97a-81db182e5dfd", "UserManagement.User", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "c211cd67-3e2e-455a-9593-21f839ac965d", "Accounts.FeeParticulars", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "cebf7edc-f676-47b1-844a-2a6ca96c16b8", "Accounts.AccountHead/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d157ecc9-22ee-4848-a9a0-f3b08a9bcdd5", "Accounts.JournalVoucher", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d54a2807-8c58-42b0-9987-179d9c5b2d0b", "Accounts.AccountSubHead/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "dfcc3558-7f6e-479a-b159-74bdae4f374a", "UserManagement.User", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "f2d0769f-c8ef-4435-a1e7-49f6ab286ccd", "Accounts.FeeParticulars/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "f43ac081-d3fa-4c93-bb56-3c4893ae9fc5", "Accounts.TransactionHead/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "fa72ce9b-836f-4424-91eb-ca96c6966a9a", "Dashboard.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" }
                });

            migrationBuilder.UpdateData(
                table: "FinancialYears",
                keyColumn: "Id",
                keyValue: "4aaf9c77-a9fd-497f-b10f-4550c46399b7",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(3542));

            migrationBuilder.UpdateData(
                table: "IdGenSchemes",
                keyColumn: "Id",
                keyValue: "ba41f06c-3df3-4c8c-b319-78a094213632",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3308));

            migrationBuilder.UpdateData(
                table: "IdGenSchemes",
                keyColumn: "Id",
                keyValue: "d091e54d-b4ad-4ded-adb7-9400f1a89333",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3298));

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "BloodGroup", "Code", "CreatedBy", "CreatedDate", "DOB", "Email", "FatherName", "Gender", "IsActive", "JoiningDate", "MemberId", "ModifiedBy", "ModifiedDate", "MotherName", "NID", "Name", "NameBangla", "NomineeAddress", "NomineeMobileNumber", "NomineeName", "OrganizationId", "PassportNo", "PermanentAddress", "PhoneNumber", "PresentAddress", "ProfileImageUrl", "RelationshipWithNominee", "Religion", "ShortName", "TIN" },
                values: new object[] { "84d9de27-8127-422f-8eef-40630b304681", "B+", "E-0001", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 49, 299, DateTimeKind.Local).AddTicks(9349), new DateTime(2026, 3, 4, 14, 7, 49, 299, DateTimeKind.Local).AddTicks(9367), "mehedi@yahoo.com", null, "Male", true, new DateTime(2026, 3, 4, 14, 7, 49, 299, DateTimeKind.Local).AddTicks(9375), "84d9de27-8127-422f-8eef-40630b304681", null, null, null, null, "Md. Mahedi Hasan", null, null, null, null, "15af6262-6c61-458d-bf97-1fdc126929a8", null, null, "01686900000", null, null, null, "Islam", "Mahedi", null });

            migrationBuilder.InsertData(
                table: "OrganizationFeatureMaps",
                columns: new[] { "Id", "FeatureId", "OrganizationId" },
                values: new object[,]
                {
                    { "01d1857a-140e-4d99-a489-045f33042dbd", "Accounts.DebitVoucher/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "1567e917-ec6f-40a6-a068-ab08bcf4a5fd", "Dashboard", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "191a5e09-214c-4feb-a897-67118771a4af", "UserManagement.User", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "1b117952-7a99-4ffe-929d-3ce62423294b", "Accounts.TransactionHead/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "20423f7d-4333-49a2-ae4c-196077e6cd63", "Accounts.FinancialYear/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "2458a365-9ba3-4f32-8215-b160a4a85c50", "Accounts.FeesBook/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "2e2b9527-b80f-4928-91a7-298c154d0d30", "Accounts.FeesBook/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "33cad4cd-79f1-4b35-ba00-5a4cf5e43f47", "Accounts.FeeParticulars/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "345cbc6a-f3a8-4219-bb02-03a53e765c47", "Accounts.JournalVoucher", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "397ceba8-e8f2-43ee-879f-129c63105f83", "Accounts.FinancialYear/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "3c352d04-27ec-459b-aab8-0fa46349a3de", "Accounts.DebitVoucher/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "3d3df989-b50d-4e9d-8bee-a6a8e89a6f02", "UserManagement.User/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "3d82caaa-c155-43a2-9f96-43cab2d2fe2c", "Accounts.JournalVoucher/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "40f02273-2283-4aa1-8a63-4cce72483510", "Accounts.CreditVoucher/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "41cc7820-9377-4229-b461-dd871d16f301", "Accounts.AccountSubHead/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "44c0df4d-e4da-4216-ae02-d212738b2fba", "Accounts.FinancialYear", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "45dc8b01-a96a-4d16-b002-9472844ebf87", "UserManagement.Role/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "4704131b-8ce1-4dce-9c59-e1f7d5ab407b", "Accounts.JournalVoucher/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "47100fc6-d773-45d5-a487-22268249d2d6", "UserManagement.Role/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "49503cf6-c66e-4825-b3ce-788a66e66d20", "Accounts.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "4eab8fa9-af3c-4bed-9415-f4e2e2c7cb53", "Accounts.CreditVoucher", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "5c15fbcb-33b6-4dc2-ba8e-9e1189813f53", "UserManagement.User", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "68140eb2-4ba4-414f-ac5c-05eb44b81fee", "Accounts.AccountHead/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "6989059d-2b96-4f73-b95b-5f0a8f2e1497", "UserManagement.Role", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "6f2f6a59-40ab-4bac-b8d7-9ed05fb8272b", "Accounts.AccountHead/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "717200d9-d600-44e2-9dbe-6a29038610d0", "Accounts.FinancialYear/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "7396d07c-b328-4c0b-ad09-7865938c6762", "Accounts.CreditVoucher/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "75dbe36b-aea7-4b81-b17c-8b0050c7ff22", "Accounts.JournalVoucher/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "76d6e96d-cdf6-49cf-aa5f-0e7532922cff", "Accounts.AccountSubHead", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "793c341d-f7b6-41c1-9e67-e122b8ae297c", "Accounts.FeeParticulars/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "7ea02dea-f7b7-495f-8904-075b30f42a9c", "Accounts.AccountHead/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "8047ab51-7f2e-4cae-bce9-d9d4f0e9a9cd", "Accounts.CreditVoucher/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "91c0e1b6-86ab-420f-a241-7006a19535d4", "Accounts.FeeParticulars/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "935260f4-ef7c-4a29-b959-ca58f76ffd0d", "Accounts.TransactionHead/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "9b80401a-87bf-4321-85f9-da3af495a97c", "UserManagement.Role/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "a41e0364-9ee4-4ccc-9551-ed596a656a8a", "UserManagement.User/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "b3352aba-91d3-4063-95ec-766a921fcacb", "Accounts.FeesBook/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "b4d281e7-189b-468b-9c73-787a051e8cd6", "Accounts.DebitVoucher", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "b5207b69-f1b1-491c-a87f-1df8e4a95572", "UserManagement.User/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "b59e84c4-0ec6-4643-ad42-b4f4e77756fd", "Accounts.AccountSubHead/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c17cb407-3ba3-4a7e-972e-efcf84d2e8d6", "Accounts.Voucher.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c4f6f2d5-5f4b-45cc-9365-6951f4840066", "Accounts.TransactionHead/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c9814718-0418-4b8c-b0b4-65a9851d8029", "Accounts.DebitVoucher/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "d3012881-c0f2-47e0-b916-3cc4480664ec", "Dashboard.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "d53ae027-eecc-4a50-9c58-def31c84d10d", "Accounts.AccountHead", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "ddfa3ec3-2e60-4f10-88f9-9927657fc31a", "Accounts.FeeParticulars", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "eca52336-5b0f-430e-8ca7-657f42569fd7", "Accounts.FeesBook", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "ef069d9e-bcee-4dbe-8320-39da240bb94e", "UserManagement.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "effb86a6-05f7-4f0a-8113-eb926934f624", "Accounts.AccountSubHead/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "fdda550a-b0de-48e1-8f94-612b4d959f6e", "Accounts.TransactionHead", "15af6262-6c61-458d-bf97-1fdc126929a8" }
                });

            migrationBuilder.InsertData(
                table: "Organizations",
                columns: new[] { "Id", "Address", "Avatar", "CreatedBy", "CreatedDate", "EffectiveDate", "IsActive", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { "7887f7f5-cdbf-475f-b316-8a9664783959", "Mithapukur, Rangpur", "", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "Insaf (Rangpur)" },
                    { "a29ca5b6-ee86-477b-a684-49992b7f8410", "Rangpur", "", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "Dream city project" }
                });

            migrationBuilder.UpdateData(
                table: "ProductBrands",
                keyColumn: "Id",
                keyValue: "0f1e2d3c-4b5a-6978-90ab-cdef12345678",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4414));

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: "a1b2c3d4-e5f6-7890-1234-56789abcdef0",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4323));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "0840e4a9-32fc-4bcd-ba4d-7a84817f9734",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4108));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "555cf380-0b29-465e-b005-4b07a9c3f93a",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4101));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "56f22682-94e7-4fc3-992c-5bdad9d4711f",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4113));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "a779e725-9d27-4f61-a3c7-06ce02a88e83",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4118));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "e935ec45-3028-4885-8f29-2f004c59b14a",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4110));

            migrationBuilder.UpdateData(
                table: "TransactionHeads",
                keyColumn: "Id",
                keyValue: "fdf4e135-35ce-4c1d-aba1-2841c32efc86",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4120));

            migrationBuilder.UpdateData(
                table: "UnitOfMeasurements",
                keyColumn: "Id",
                keyValue: "d1c8a9e5-3b2c-4f0a-9c7e-8f5a6b7c8d9e",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4285));

            migrationBuilder.UpdateData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: "66620949-5066-474f-876f-9e79062e17e7",
                column: "CreatedDate",
                value: new DateTime(2026, 3, 4, 14, 7, 49, 304, DateTimeKind.Local).AddTicks(4247));

            migrationBuilder.InsertData(
                table: "WorkFlow",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "ModuleId", "Name", "OrganizationId", "SubModuleId" },
                values: new object[,]
                {
                    { "1", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "Transactions.Deposit", "Deposit approval path", null, null },
                    { "2", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "Transactions.Adjustment", "Adjustment approval path", null, null }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "AccountNumber", "CreatedBy", "CreatedDate", "IsActive", "MemberId", "ModifiedBy", "ModifiedDate", "OrganizationId" },
                values: new object[] { "d7a49101-b24d-4476-bb7b-56faf55b33e2", "Acc001", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 49, 299, DateTimeKind.Local).AddTicks(9420), true, "84d9de27-8127-422f-8eef-40630b304681", null, null, "15af6262-6c61-458d-bf97-1fdc126929a8" });

            migrationBuilder.InsertData(
                table: "AppModules",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "Icon", "IconType", "IsActive", "IsMenuItem", "ModifiedBy", "ModifiedDate", "ModuleType", "Order", "ParentModuleId", "Path", "Title" },
                values: new object[,]
                {
                    { "Registration.Account", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3540), "", "", true, true, null, null, 4, (short)4, "Registration.MenuGroup", "/registration/account/list", "Account" },
                    { "Registration.Account/Add", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3544), null, null, true, false, null, null, 4, (short)5, "Registration.MenuGroup", "/registration/account/add", "Add account" },
                    { "Registration.Account/Edit", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3547), null, null, true, false, null, null, 4, (short)6, "Registration.MenuGroup", "/registration/account/edit", "Edit account" },
                    { "Registration.Member", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3529), "", "", true, true, null, null, 3, (short)1, "Registration.MenuGroup", "/registration/member/list", "Members" },
                    { "Registration.Member/Add", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3532), null, null, true, false, null, null, 3, (short)2, "Registration.MenuGroup", "/registration/member/add", "Add member" },
                    { "Registration.Member/Edit", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3537), null, null, true, false, null, null, 3, (short)3, "Registration.MenuGroup", "/registration/member/edit", "Edit member" },
                    { "Transactions.Adjustment", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3566), "", "", true, true, null, null, 14, (short)3, "Transactions.MenuGroup", "/transaction/adjustment/list", "Adjustment" },
                    { "Transactions.Adjustment/Add", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3569), null, null, true, false, null, null, 14, (short)3, "Transactions.MenuGroup", "/transaction/adjustment/add", "Add Adjustment" },
                    { "Transactions.Adjustment/Edit", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3621), null, null, true, false, null, null, 14, (short)3, "Transactions.MenuGroup", "/transaction/adjustment/edit", "Edit Adjustment" },
                    { "Transactions.Deposit", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3556), "", "", true, true, null, null, 13, (short)2, "Transactions.MenuGroup", "/transaction/deposit/list", "Deposit" },
                    { "Transactions.Deposit/Add", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3559), null, null, true, false, null, null, 13, (short)2, "Transactions.MenuGroup", "/transaction/deposit/add", "Add Deposit" },
                    { "Transactions.Deposit/Edit", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3564), null, null, true, false, null, null, 13, (short)2, "Transactions.MenuGroup", "/transaction/deposit/edit", "Edit Deposit" },
                    { "Transactions.PaymentSchedule", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2026, 3, 4, 14, 7, 48, 750, DateTimeKind.Local).AddTicks(3553), "", "", true, true, null, null, 12, (short)1, "Transactions.MenuGroup", "/transaction/payment-schedule/list", "Payment schedules" }
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "Name", "NormalizedName", "OrganizationId" },
                values: new object[,]
                {
                    { "05085c3a-1dec-42ca-973b-9025b1fd0a43", null, "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "Admin", "ADMIN_A29CA5B6-EE86-477B-A684-49992B7F8410", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "27f9be7e-9884-49ac-be45-a5191f1dd978", null, "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "User", "USER_7887F7F5-CDBF-475F-B316-8A9664783959", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "b4a1c172-9fe1-47a5-9c07-276d0facd37d", null, "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "Admin", "ADMIN_7887F7F5-CDBF-475F-B316-8A9664783959", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "e33e6fa1-0323-46ae-869a-105bd1753359", null, "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, null, null, "User", "USER_A29CA5B6-EE86-477B-A684-49992B7F8410", "a29ca5b6-ee86-477b-a684-49992b7f8410" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DisplayName", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastName", "LockoutEnabled", "LockoutEnd", "MemberId", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfileImageUrl", "SecurityStamp", "TwoFactorEnabled", "UserName", "UserType" },
                values: new object[,]
                {
                    { "149fa584-2075-48a5-9b00-e608773d0cf7", 0, "a140f6d4-0489-45e2-bbb8-006ec7c1f288", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Admin DC", "admin-dc@gmail.com", true, "Admin", true, "DC", false, null, null, null, null, "ADMIN-DC@GMAIL.COM", "ADMIN-DC", "a29ca5b6-ee86-477b-a684-49992b7f8410", "AQAAAAIAAYagAAAAEJEGO/P0Ep4r0W3N8JVc/BfSQqpQp3yhcUn05vc2xrOYmhF21/nICKhgMya2KxRdrw==", "01775641416", true, null, null, false, "admin-dc", 1 },
                    { "7c62852f-659a-409d-a715-2be118e153c4", 0, "09322d9b-d9d9-4368-8172-956bfda12c01", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "User INS", "user-ins@gmail.com", true, "User", true, "INS", false, null, null, null, null, "USER-INS@GMAIL.COM", "USER-INS", "7887f7f5-cdbf-475f-b316-8a9664783959", "AQAAAAIAAYagAAAAEDzDgoYtjKAWTGwXXFprKOxUgw6dLcrRZ7TfGOXO5D7I+j1J8ITJDdvCc33TDtixHQ==", "01775641416", true, null, null, false, "user-ins", 0 },
                    { "9cc30b17-8454-4afd-9dc3-c0b2885df895", 0, "390406f0-0242-486d-9c09-a7e678cc47a4", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Admin INS", "admin-ins@gmail.com", true, "Admin", true, "INS", false, null, null, null, null, "ADMIN-INS@GMAIL.COM", "ADMIN-INS", "7887f7f5-cdbf-475f-b316-8a9664783959", "AQAAAAIAAYagAAAAEK6KwmguYhKIgg+5it22ZOmjQaux8g3boNohd9JZkz/kb7lJy7p4Am0V7r90BHMFVQ==", "01775641416", true, null, null, false, "admin-ins", 1 },
                    { "ed4c47ac-fbc0-4eb6-a110-79e3d2785159", 0, "3eee153d-e943-4983-8165-e3f2113c996a", "a23ca0fb-b814-420e-927e-3a57e84d4eb4", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "User DC", "user-dc@gmail.com", true, "User", true, "DC", false, null, null, null, null, "USER-DC@GMAIL.COM", "USER-DC", "a29ca5b6-ee86-477b-a684-49992b7f8410", "AQAAAAIAAYagAAAAEHdSizic5TOZxd+wZ2XxSKE8iZ92LYZNJ6fWUev6haJBqLJCXZ3cN2FGNDWxpLWiSQ==", "01775641416", true, null, null, false, "user-dc", 0 }
                });

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    { "6cd14771-ffa9-4970-82ba-a33d8af6aef9", "Transactions.MenuGroup", "Transactions.MenuGroup" },
                    { "7ea441e9-8cdb-4c97-bb01-6bc02ec6a439", "Registration.MenuGroup", "Registration.MenuGroup" }
                });

            migrationBuilder.InsertData(
                table: "FeatureRoleMaps",
                columns: new[] { "Id", "FeatureId", "RoleId" },
                values: new object[,]
                {
                    { "0053b8a2-14e3-49a6-ba70-a0c13a3b1582", "Registration.Account/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "0d6dbd80-7268-41f6-8198-0618fa30714b", "Transactions.Adjustment", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "314d5b2b-1fae-468f-a778-2420112be0d6", "Registration.MenuGroup", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "42688757-0b23-4128-8476-8548ce017337", "Registration.Member", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "6979aec1-0386-4cb0-ba10-8c0bd979a082", "Registration.Account/Add", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "700906a9-1365-4003-bdb5-9b853b7d394f", "Registration.Member/Edit", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "7540f448-fe61-4870-b0c2-d454a476a7dc", "Transactions.Deposit/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "81d940a1-fbe9-4db1-9f0b-d45124144865", "Transactions.Deposit/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "895fa20e-d503-447c-8fb0-9a7aea752970", "Transactions.Adjustment/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "8f4a3b0e-661b-4cd2-b8fc-4996a1e9b157", "Registration.Account/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "970c05db-c707-44e1-a21c-7d4ffcad19c8", "Registration.Member/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "a512d735-ef36-4f2b-a802-2d33ce2edaee", "Transactions.Adjustment/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "aea456d5-c1dc-426a-aec0-dadb5b243857", "Registration.Member/Add", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "af0fa636-bb20-4fb6-a140-1d6c13747425", "Registration.Member/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b6154821-1543-418c-8ccd-3ecad1f813ce", "Transactions.PaymentSchedule", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "b6aefb73-6582-4750-8fee-1b19849fcaf6", "Registration.Account/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d0605dd9-af4e-40eb-9da9-4ff6009b045d", "Registration.Member/Add", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "d2c64d9d-3b69-4797-9704-d77b16231443", "Transactions.Deposit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d4e14619-d610-4c61-8c05-2a9eea796e31", "Registration.Account", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "d667398e-ffb8-46b2-8d19-8696b6d9813d", "Registration.Account", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "df539bbb-ac49-42a9-9282-7c38572d3d8a", "Registration.Account/Edit", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "e825a38a-0a5c-4f2e-97fe-80e2a115bff6", "Registration.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "e96f7ca4-62a2-44e5-bf7d-477f5e985f50", "Transactions.Adjustment/Delete", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "ebe6e38d-d164-46c4-86d0-cdb2a72fce81", "Registration.Member", "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041" },
                    { "f2323eed-34f8-4ae5-bb0a-dd402673c127", "Transactions.MenuGroup", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" },
                    { "f515a762-59fa-4ef6-bd83-f5d9359e93c9", "Transactions.Deposit/Edit", "1e4f853f-f596-4dc2-bf72-3f58c79a401f" }
                });

            migrationBuilder.InsertData(
                table: "OrganizationFeatureMaps",
                columns: new[] { "Id", "FeatureId", "OrganizationId" },
                values: new object[,]
                {
                    { "025c7b08-6d7e-42f7-bb7a-17b84c758a17", "Accounts.JournalVoucher/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "05a89d3b-b6dc-4132-bd28-c23b4f792685", "UserManagement.Role/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "073dbb9c-9e1d-4161-a87d-1479d4866ead", "Accounts.TransactionHead/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "09bd85e8-df70-40e6-8d4c-b56c012edd4d", "Accounts.TransactionHead/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "0a4b5d05-f196-4a82-b8c7-69fccdcd08be", "UserManagement.Role/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "0bb444f5-aa44-4bbe-9f92-1227cabb173b", "Registration.MenuGroup", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "0ccf2f4e-e392-464e-b948-f6de4acd5600", "Registration.Member/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "0d2ee294-2251-4a9a-9395-e50d6f091586", "Accounts.FeeParticulars/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "0dc0caf9-5db1-4a81-9d64-6b390cf7364e", "UserManagement.User", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "0e6e20e0-27e2-492b-931b-87797b4873b0", "Accounts.Voucher.MenuGroup", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "0eb85098-4c88-49a9-9757-de095c15aa08", "Accounts.FeesBook/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "0f0f6fa7-17ff-4948-8a44-58c9029bbe15", "Transactions.Adjustment/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "0fb3abd8-2a9f-4e06-ab27-2c9058bacebc", "Transactions.Deposit/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "107699a1-605a-4859-ba99-92e09b16732f", "Transactions.Adjustment", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "1129de7a-d35e-4215-9485-8962a8c34154", "Transactions.Adjustment/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "14d1fb45-5792-4a63-8915-d7e8b839402c", "Registration.Member", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "16e1b253-83bb-4148-a972-1e5e9065fbc9", "Registration.Account", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "1805bb40-633f-4f2a-a522-38366e24d70a", "Accounts.CreditVoucher", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "19c3e547-db0e-438c-90c9-5b8c843d6005", "Transactions.Deposit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "1a5614a9-6fd4-4443-ac65-496fa599d866", "Accounts.TransactionHead/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "1ce0f58e-2f7e-45a5-8c78-71ab9ad0d7cf", "Accounts.AccountHead/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "2157ba3e-3aa5-411f-9a46-c6980b2d3cd4", "Transactions.Adjustment", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "236f6524-6573-4fb2-9a3f-10d6e36d33cd", "Transactions.PaymentSchedule", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "23e75d01-a6d2-42ea-ac9f-b0666bfa7db4", "Accounts.FeesBook/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "2410ab9b-a56f-4604-9d3a-8daebaabaace", "Transactions.Deposit/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "2551f9f0-7020-4413-951b-c2aa831c8b25", "Accounts.DebitVoucher", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "26159d81-0ff3-47f5-9d50-5aa3c4f4c25e", "Accounts.JournalVoucher/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "26497a30-61fd-40e2-93c9-0901814759ed", "Registration.Account/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "26bd95c2-3e53-49ad-81c3-dd65f8bfbd84", "Accounts.TransactionHead/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "28cac056-2ba1-4bf8-9745-fc2624bb4758", "Transactions.Adjustment/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "291e6dc7-d544-42b5-9e8b-9b6269e53c65", "Accounts.FeeParticulars/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "292076bc-f7b3-4654-8a43-99432d87f144", "Transactions.Adjustment/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "2b92621e-6e20-41fd-94b2-c9d5aaff25f4", "Accounts.AccountSubHead/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "2f54453e-0633-4ad7-9dd5-ffc5dff0f41d", "Accounts.CreditVoucher/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "318080fc-043b-42a3-8763-c553ca3d5937", "Transactions.MenuGroup", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "34d94315-4fa9-4a9d-b4c5-b2f50aa77771", "Dashboard.MenuGroup", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "36a52c2c-affc-4ab3-a094-443f141c92a2", "Registration.Member/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "376b5f27-ab7b-4399-bc40-3596710107c1", "Registration.Member/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "3b0788fb-1f87-4e75-96f3-b3555c612788", "Accounts.AccountHead/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "3b1c8ddb-80b4-4c9a-9486-2a19be798368", "Accounts.CreditVoucher/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "3d3cd7fd-3a71-4e57-96c6-74592ed38942", "UserManagement.User/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "41bd41da-dcf2-45bb-948d-155c84c81ca8", "UserManagement.Role/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "41f93ba5-5d83-4d9a-9a2a-c4fe2b0a0f47", "Accounts.JournalVoucher", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "420e92be-287f-4653-9bba-60bfd94e11c8", "Registration.Account/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "4225ea35-c695-46f3-8900-0c8a591fed25", "Accounts.DebitVoucher/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "4360575a-6fd2-44aa-82dd-3ca6b189840d", "Transactions.MenuGroup", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "449fcda0-4624-4eba-9a5f-ec3ffa271489", "Accounts.FeesBook", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "457c4a18-1a6a-49e5-ac5c-afff9614aa90", "Transactions.Adjustment", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "48f9d933-929a-4d99-b22d-71df0e6fe78d", "Transactions.Deposit/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "49608877-7079-4ee1-92c8-311442a626d7", "Registration.Account", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "49b50baa-cb5e-4c37-a1bb-e4a7b7768858", "Accounts.FinancialYear", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "4bbe5be0-6a3d-437a-b7fe-01e20cd1c111", "Accounts.DebitVoucher/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "4faf38e9-3815-40e1-8f69-6d2dc647702e", "UserManagement.Role/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "555c93c4-edc2-43df-bc7a-4ed15965d939", "Transactions.Deposit/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "585607f9-e534-4d57-83d9-20ec3a585306", "Accounts.TransactionHead/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "5953a63f-945d-477d-96d1-110abc1309d9", "Registration.Account/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "5ae51ebe-7dbe-423e-bb38-33f49b5716e5", "Accounts.JournalVoucher/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "5b586c94-f556-4343-9f38-da496c5b368c", "Registration.Account/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "5c13caa5-91ed-4554-90f7-c82e28d876bf", "Accounts.DebitVoucher/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "5c156b98-7495-4296-a114-a5fa2ad45d50", "Registration.Member/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "5d81aeb0-26e3-4679-9d2f-2102376aab11", "UserManagement.User/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "60d034af-f0eb-4b18-a64a-4a0dbe35e7dc", "UserManagement.User/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "6192c110-d196-45e0-bb3d-f6d29cfaa37b", "Transactions.Deposit/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "6272073a-fc74-44d1-8d89-c23e6a5fe8c8", "Accounts.FinancialYear", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "64565f43-09f5-4df5-9629-da8d537d7c74", "Transactions.Deposit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "668205f2-19e8-490c-943a-6708847e5fba", "Transactions.Adjustment/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "68345a96-c651-4eec-9d4e-8ae57981976c", "Accounts.TransactionHead", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "68b3577e-7f05-4452-94ef-6aa1b9f0f843", "Accounts.AccountSubHead/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "6c211a17-dc3b-45c0-8efa-9a0c5af78940", "UserManagement.MenuGroup", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "6e186673-6351-419a-ac48-a52bafbf3e52", "Accounts.Voucher.MenuGroup", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "6e986ebb-6c74-4e68-8463-c703747b068a", "Registration.Member", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "70b1e38e-ced9-432b-9e4b-db6d5508f557", "Transactions.Adjustment/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "778c435b-3053-4292-badb-374d33cb0b45", "Accounts.CreditVoucher/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "7843e9ab-72ec-419c-8f57-ad549fc24880", "Accounts.MenuGroup", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "78bbe637-c6de-4fb9-9329-7ffb9c554b2e", "Accounts.AccountHead/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "78d771b2-ce12-461a-8800-575c5847c34b", "UserManagement.User", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "7b05ac5c-cf45-4839-9a21-8074769f8b1d", "Accounts.FeeParticulars/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "7c08be4b-39c2-4fe1-b281-eae761327988", "Registration.Account/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "811e1854-a086-4751-be27-c6a3bac4a474", "Accounts.JournalVoucher/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "834b8e05-3a77-4e60-87b4-2e7889abba79", "UserManagement.User/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "83728248-8bbf-48a0-b706-b511274ceac0", "Registration.Member/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "85411b38-f509-4cf7-bd64-c4f05840826b", "UserManagement.User", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "880bda8e-fb25-4bb6-b1c4-b6b4832113a5", "Accounts.CreditVoucher/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "88339fd6-af89-4e53-bb89-6ff1c7b1da51", "Accounts.AccountSubHead/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "8a01b3c1-f575-4c3c-8f81-49014528ff91", "Accounts.DebitVoucher/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "8d9757e3-4022-4fb2-b924-6a8002ac5b8f", "Dashboard", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "8f98c9de-be7b-4805-a7f6-92622cf1c4dd", "Registration.MenuGroup", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "90d901e8-2739-4888-a7f9-6da2a6d29f86", "Accounts.FeesBook/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "92ac3b3a-a109-4f08-845d-334d44508dea", "Accounts.FinancialYear/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "93960408-db99-401d-8181-8e61d3606567", "Transactions.PaymentSchedule", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "95b37b5e-7535-435c-9f9f-17d09e6be7e5", "Accounts.DebitVoucher", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "998efa6b-2714-40dc-ad6c-2f176a4ac390", "Registration.Member/Add", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "9a1cd96f-15a5-4a21-8d78-03bbde66124c", "Accounts.FeeParticulars/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "9acedb48-9489-45b5-8a7e-6f1a720775f6", "Accounts.DebitVoucher/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "9eaa1245-e30d-4100-8f9b-416b3bde2acd", "Accounts.DebitVoucher/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "9faebf8d-18f4-42fa-a2fe-e07e8c65a75d", "Accounts.FeesBook/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "9fbdfc40-51c1-422a-ab42-9f25277d1bfe", "Accounts.JournalVoucher/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "a0058498-a9aa-47ac-9007-5ec1605ce001", "Transactions.Adjustment/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "a13d5a4c-fb8f-46d4-9df1-746a3acbae78", "Registration.Member/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "a1aede5c-3c0e-462c-aff4-d64d3286a0f9", "Registration.Account/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "a34954fb-36f5-4963-89bf-f587776e3f46", "Dashboard", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "a7f7cc4f-ed67-4c05-8d0b-35af02c797c1", "Accounts.CreditVoucher", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "a8186223-4b1d-4801-ae1c-fcde9314ce91", "Accounts.FinancialYear/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "abf0d8dc-fde3-456f-b0aa-cedd4ce1dd42", "UserManagement.User", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "b266e808-45f4-410f-a4e4-73bd999e0d62", "UserManagement.Role/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "b3e8426d-ee07-494c-be4d-0b685a43d3d0", "Accounts.AccountHead/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "b3fc890d-97b8-4d3a-b0b3-a44c18a2a533", "UserManagement.Role", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "b405d3de-4d0e-45be-b6c4-0d8f84b2dd5c", "Registration.Account/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "b64cde89-bb28-479c-b819-5eea3850c3fe", "Accounts.CreditVoucher/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "b660e9dc-a537-4351-8935-20bbb4aee88d", "UserManagement.Role", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "b665a661-fd97-4aad-8388-b2919aa694bf", "Registration.Account/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "b77a2689-319e-4ccd-9d58-f5287a32fd6b", "Accounts.AccountHead", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "bb1691e8-eafd-4576-a2bc-3b78f8c0d985", "Accounts.AccountSubHead", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "be786a6f-a392-4c9a-a8cd-f40a99a73857", "UserManagement.Role/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "bfcec39d-cb18-4700-85de-c410f53b3b08", "Transactions.Adjustment/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "c4bcc7b0-0c0a-445a-bf63-67bec5527355", "Dashboard.MenuGroup", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "c8b5c119-2f0f-49ff-8124-be458f9e6443", "Transactions.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "c9235bfc-62b0-4839-bada-7c8a38bc6519", "Accounts.FinancialYear/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "c97ac1c2-d53d-4089-9cfa-ed474ae6ce49", "Accounts.AccountHead/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "c9bfc862-b859-4d20-a6ca-85dd75da75aa", "Transactions.Adjustment/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "c9fba4a4-efef-4a42-aa31-235e483d43e2", "Accounts.AccountHead", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "cb80c1e4-a038-481c-a6e6-09230d2a7c7c", "Accounts.AccountSubHead/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "cbb2bcc8-64ea-428e-8f8b-d44c4df9317a", "Accounts.FeeParticulars", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "cc738ba9-714a-46b3-87da-c1e5857349c1", "Accounts.TransactionHead/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "cfcfcf2c-06f4-4e98-afd0-ca0e05de0d72", "Accounts.FeesBook/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "d0c5aef9-549e-464b-80d6-6030415ce458", "Accounts.FinancialYear/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "d0ce4081-728f-484e-93de-1c209622ac1e", "Accounts.AccountHead/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "d27dd3d0-2eed-4e02-9315-534571fb15e3", "Accounts.AccountSubHead/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "d2cd14d9-a959-4a4a-8f61-9c2fa7cc0451", "Accounts.FeeParticulars/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "d2f4a0f0-bccf-4dd8-b9bd-b297f619df03", "Accounts.FinancialYear/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "d4386bde-24f0-4e82-9768-11137a456b99", "Accounts.FeesBook", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "d8c4c3c8-6c69-4322-a85b-ce0a74a625c1", "Registration.Member", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "daa35cbc-89d3-41a7-b45f-ea7d9c000d99", "UserManagement.MenuGroup", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "db6bcce3-4abd-442f-b155-87ca7bd33b94", "Accounts.AccountSubHead", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "dd16650b-7878-448d-b5aa-8beb233b5045", "UserManagement.User/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "dfd07cd8-325a-4699-ae15-0a0a5043a983", "Transactions.Deposit/Delete", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "e0d96485-a837-4a3d-ac0f-d047b0f55754", "Accounts.AccountSubHead/Delete", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "e5e1f7d7-69f7-4224-85e0-40debc722c95", "Registration.Member/Add", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "e79f1105-227d-4a13-bec3-9f930e100314", "Registration.Account/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "e8d06554-8b0e-4ecf-8469-4192ff82407c", "Accounts.JournalVoucher", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "ea33cec7-5b09-48f4-b4a7-73a40f77011e", "Accounts.CreditVoucher/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "ef5e7eb6-d801-4545-9101-e2a514349db9", "Accounts.FinancialYear/Edit", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "f0ac06b5-d907-4a5e-a730-f6c0596e9612", "Transactions.PaymentSchedule", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "f0bc4252-5a7d-4683-b9dd-cd7f0082164b", "Accounts.FeesBook/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "f357e06a-a1ba-440f-a8af-eeb9c71e1ca2", "Accounts.TransactionHead", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "f3d85e8c-3fd0-43fb-aef9-97b7fa08ec21", "Accounts.FeeParticulars", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "f4465d10-afc1-40c2-9ff6-434c3cde9eb3", "UserManagement.User/Edit", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "f62f8756-00ef-4b3e-b649-592c5b182702", "Registration.MenuGroup", "15af6262-6c61-458d-bf97-1fdc126929a8" },
                    { "f7f6ea67-728e-4ce5-a725-933cbcb579a3", "Registration.Account", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "fca5a843-c75e-4aab-b417-94f3c5be03f1", "Accounts.FeeParticulars/Delete", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "fcc61e33-92df-40ae-9b01-4c21b49ee753", "Accounts.MenuGroup", "7887f7f5-cdbf-475f-b316-8a9664783959" },
                    { "fd065d8e-eeba-4d73-b70c-00c5132321b6", "Accounts.JournalVoucher/Add", "a29ca5b6-ee86-477b-a684-49992b7f8410" },
                    { "fd8fffae-6aea-4d36-b51c-f20add9bb838", "Registration.Member/Edit", "15af6262-6c61-458d-bf97-1fdc126929a8" }
                });

            migrationBuilder.InsertData(
                table: "OrganizationSettings",
                columns: new[] { "Id", "OrganizationId", "ScheduleGenerationMode" },
                values: new object[,]
                {
                    { "38750c90-bbac-41e0-b3ec-08a0d869c446", "a29ca5b6-ee86-477b-a684-49992b7f8410", 2 },
                    { "e0244620-7117-43b7-9083-9c45d0bb557c", "7887f7f5-cdbf-475f-b316-8a9664783959", 0 }
                });

            migrationBuilder.InsertData(
                table: "WorkFlowSteps",
                columns: new[] { "Id", "ActionPendingToType", "ActorType", "ActorTypeId", "Name", "StepNo", "WorkFlowId" },
                values: new object[,]
                {
                    { "1", (short)2, (short)4, "User", "Initiate step", 1, "1" },
                    { "2", (short)2, (short)4, "Admin", "Approval step", 2, "1" },
                    { "3", (short)2, (short)4, "User", "Initiate step", 1, "2" },
                    { "4", (short)2, (short)4, "Admin", "Approval step", 2, "2" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "05085c3a-1dec-42ca-973b-9025b1fd0a43", "149fa584-2075-48a5-9b00-e608773d0cf7" },
                    { "27f9be7e-9884-49ac-be45-a5191f1dd978", "7c62852f-659a-409d-a715-2be118e153c4" },
                    { "b4a1c172-9fe1-47a5-9c07-276d0facd37d", "9cc30b17-8454-4afd-9dc3-c0b2885df895" },
                    { "e33e6fa1-0323-46ae-869a-105bd1753359", "ed4c47ac-fbc0-4eb6-a110-79e3d2785159" }
                });

            migrationBuilder.InsertData(
                table: "FeatureModuleMaps",
                columns: new[] { "Id", "FeatureId", "ModuleId" },
                values: new object[,]
                {
                    { "02c3c9c5-bdc3-45c6-9c3a-9ee8f3b998ac", "Registration.Member/Edit", "Registration.Member" },
                    { "096c0e26-11c7-43fb-ac80-e08dc699acc7", "Transactions.Deposit", "Transactions.Deposit" },
                    { "0a822e21-d36d-4d2d-aab1-a50a99888e49", "Transactions.Adjustment/Edit", "Transactions.Adjustment/Edit" },
                    { "0db4e2cc-e40f-488f-be92-4166880b0b70", "Registration.Member/Add", "Registration.Member" },
                    { "0dd46f6d-dfee-4b51-ad4c-17c0d1b34240", "Transactions.Deposit/Delete", "Transactions.Deposit" },
                    { "1cdb9715-e793-4677-8542-a6ee7bbd858e", "Registration.Account/Edit", "Registration.Account/Edit" },
                    { "2e21203d-8f47-46d2-9bd6-34aef5f3ef41", "Registration.Account/Edit", "Registration.Account" },
                    { "2f5bf18c-7dbd-4ef7-b96f-0ff4614c31fe", "Registration.Account/Delete", "Registration.Account" },
                    { "3a376b41-7ef7-4724-bac5-43b9c84901c3", "Transactions.Adjustment/Add", "Transactions.Adjustment" },
                    { "45ff1baa-5173-435b-8d59-6d4b467bee96", "Transactions.Adjustment", "Transactions.Adjustment" },
                    { "4e03f590-7072-4669-b36c-18898e3868c0", "Transactions.Deposit/Edit", "Transactions.Deposit" },
                    { "612dbec3-0d89-4f38-9d66-5f855a1bf516", "Transactions.Deposit/Edit", "Transactions.Deposit/Edit" },
                    { "658f4ab5-cd0e-445e-a435-487f954f7042", "Registration.Member", "Registration.Member" },
                    { "65a3687c-9bf1-4c96-8677-db5011e6cbf1", "Registration.Account/Add", "Registration.Account" },
                    { "6a27b7bf-4b5a-43b9-b221-053d1e4bba77", "Registration.Account", "Registration.Account" },
                    { "717619cd-58ff-4a7f-9d9a-c90c7156099f", "Registration.Member/Edit", "Registration.Member/Edit" },
                    { "8ad0e7af-181a-4749-80d0-d7d07a1eab00", "Registration.Member/Delete", "Registration.Member" },
                    { "bb466f5a-5b0c-4749-b99d-1cf03cdd77f7", "Registration.Account/Add", "Registration.Account/Add" },
                    { "bc4eac93-b564-4ff2-88ed-847c0b9ba21e", "Registration.Member/Add", "Registration.Member/Add" },
                    { "c2dbe8ec-bad5-411a-83e5-0f2b44871d5d", "Transactions.Deposit/Add", "Transactions.Deposit/Add" },
                    { "d71d1143-618f-4b7a-a328-592f5dc96467", "Transactions.PaymentSchedule", "Transactions.PaymentSchedule" },
                    { "e575d8f3-795a-45d5-bf3c-124c17c5ccbe", "Transactions.Deposit/Add", "Transactions.Deposit" },
                    { "e617679c-ec06-40aa-a1ca-01b842195c81", "Transactions.Adjustment/Delete", "Transactions.Adjustment" },
                    { "e6d2f95f-5bb9-4444-ad78-ea7ffdab6281", "Transactions.Adjustment/Edit", "Transactions.Adjustment" },
                    { "f332d0c8-8ea8-489a-993e-61305b5350ef", "Transactions.Adjustment/Add", "Transactions.Adjustment/Add" }
                });

            migrationBuilder.InsertData(
                table: "FeatureRoleMaps",
                columns: new[] { "Id", "FeatureId", "RoleId" },
                values: new object[,]
                {
                    { "014e7c8b-8db7-45da-b5b6-dd7090d258fd", "UserManagement.Role/Add", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "03433c4e-f0ce-4756-9084-1787261331da", "Accounts.JournalVoucher/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "03b85616-0f75-4d12-8ff6-5f1aead0dbcc", "Registration.Member/Edit", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "04afadac-5b83-4717-9b32-14b175acb5c1", "Accounts.JournalVoucher/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "09f4170f-0337-4d7e-af70-1fae0d78ca5a", "UserManagement.User/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "0a6da60b-bf27-4aa0-9308-5c8e39e0cd3b", "Registration.Account", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "0e5f3f18-c8be-426a-9b1e-43a11d565338", "UserManagement.Role/Delete", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "0f92bb73-58a6-48fe-88a7-fd23c1f321f1", "Registration.MenuGroup", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "13822826-ad7a-400f-8a13-968df2fee1d3", "Accounts.FinancialYear/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "139694e2-7eb7-4651-823d-f22947d9d928", "Accounts.FeeParticulars/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "158d6df7-b00e-4e7e-8008-0d8610ae75f6", "UserManagement.User", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "1ea64cfe-a28e-46d0-9dee-771824f72740", "Registration.Member/Delete", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "1eafd152-bd6b-4e6d-933c-30d03ee7c49e", "Transactions.PaymentSchedule", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "1f7689be-4bf0-4389-a3af-d4d876c4bec3", "Dashboard.MenuGroup", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "221cf505-2acf-4641-a028-b31c3a649706", "Accounts.DebitVoucher/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "22933be7-cd3d-489b-9993-e7a3e206dbd1", "Accounts.FeesBook/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "22a4a94b-fff8-4649-a098-99bac4200c5b", "Registration.Account/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "23f63dff-d6bf-4ac5-9433-2db0a1221f6e", "UserManagement.User/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "24e7868f-a68c-4434-b065-7ad45e682750", "Transactions.Adjustment", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "2528d00e-aee3-48d5-a47d-186e343c1b7a", "Registration.Member/Edit", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "2a6ba3c5-a1bf-44d3-b814-0e4d9b98c423", "Registration.Member/Edit", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "2de2f8bc-a234-4660-8d47-59a1e5713009", "Accounts.Voucher.MenuGroup", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "2e54aa1a-fb7c-4ec6-828c-c03651bae91d", "Registration.Member/Add", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "2eaef94b-09c5-49db-85b2-59b9bb70a9cb", "UserManagement.User/Edit", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "2fe5689a-855b-4bcf-934f-9c61cb0c37a2", "Transactions.Adjustment/Delete", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "3011a26f-7718-41a0-a763-214d38e88e6a", "UserManagement.Role/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "391a9895-b0cf-4f1e-ae01-fef05c199726", "Registration.Member/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "3aef9f28-9bae-437f-9601-20f25e3c24c1", "Registration.Account/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "3c7b4b97-6a03-40b3-be7f-c3db2598ce76", "Registration.Member", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "3cac9e47-f90e-4529-8e25-47ad97226446", "Transactions.MenuGroup", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "44d33ccf-10fc-4b7b-846a-e345913f3185", "Accounts.CreditVoucher/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "494c1c37-c962-48c7-930c-3f121cddaeb8", "Accounts.FinancialYear", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "4a8ff118-8292-4303-a2dc-5e296bf901bd", "Registration.Account/Delete", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "4ad09883-0313-49b6-869b-fdbca4a06133", "Registration.Account/Edit", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "5011882e-db0b-4606-96da-510c5c0590aa", "Transactions.Adjustment/Add", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "507934a0-52ef-4ad4-9579-4966598e312c", "Accounts.CreditVoucher/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "50d034b4-c5aa-46b1-b984-ec97e1b5d5b1", "Accounts.FinancialYear/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "52ad3e8b-d486-45c4-9c37-65c1922a1196", "Transactions.Adjustment/Edit", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "5348dd9b-ebbc-4d62-a3cd-21b3096bfd80", "Accounts.MenuGroup", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "57387ce5-8a3d-4a6c-8d87-bdfe8d169758", "Accounts.TransactionHead/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "577c747c-15e7-40ef-ad77-8bea626764e1", "Accounts.JournalVoucher/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "590d01c4-5498-41d0-97fe-b99fb88a4ff7", "Registration.Account/Add", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "5a66dd2c-d7e7-4b90-9275-7f18db5b0cad", "Accounts.AccountSubHead", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "5b9b49a8-bc18-4b21-b773-bcaa92450f49", "Transactions.Deposit/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "5ced4a75-96fe-47d1-bced-2f4110953835", "Transactions.Adjustment", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "62726858-6a0f-4f0b-b646-72e83f25934d", "Accounts.AccountHead/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "62cb860b-09aa-47d8-b88b-1ccb6310d573", "Accounts.FeeParticulars/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "64205f37-0306-470a-852c-d3b716b50c3d", "Dashboard", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "6523623e-ae6e-4952-9314-a512cbe8a378", "Accounts.FeesBook/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "6a7d660b-fcd7-40d1-a9bc-a64d0b070a10", "Registration.Member/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "6b1429ab-a003-4d55-a2aa-f9fb11f0f04d", "Accounts.DebitVoucher/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "6b4b53e3-72bc-42e4-b2d8-cba76807760b", "UserManagement.MenuGroup", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "6d850b4a-9312-4d21-aab3-5f1496be22a7", "UserManagement.User/Delete", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "6d8a683e-064d-43c9-8f8e-69c7304eee66", "Accounts.AccountHead/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "72634e29-e42a-4e74-9dcf-d32822624639", "Accounts.TransactionHead", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "72a241ec-e78a-4dd0-99c8-9024b5a7e6df", "UserManagement.MenuGroup", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "73695f44-aefb-4247-9190-25b894a21d40", "Transactions.Adjustment/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "762b9c87-fdb3-4639-9840-e13beb909185", "Dashboard.MenuGroup", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "7751af71-bf9a-4ade-8496-09df81644cc0", "Registration.Member", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "781c9613-ccb0-4d61-be30-01a988ae8ddf", "UserManagement.User", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "7870a531-1d64-422d-9811-229c11b44d0e", "Accounts.AccountHead/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "7a142563-e168-4354-9c50-c6aa328b317e", "Accounts.AccountHead", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "7cf77da5-fc49-4dcb-b7ae-333808eb36d5", "Accounts.TransactionHead/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "7df62f4e-78d0-4d36-bbfe-917ceef32368", "Accounts.AccountSubHead/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "7f704cee-cee2-4318-867d-0a5ff95c37ef", "Registration.Account/Edit", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "813b10b9-ec64-48e6-b842-734b4807c3c7", "UserManagement.Role/Edit", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "8388246e-b065-441b-aed1-fb39b68cf127", "UserManagement.Role/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "8408d992-4cb2-4726-873a-bb214e792bc6", "Registration.Member/Add", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "871be342-883d-4c76-93f8-9fdecedc6d31", "Registration.Member", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "8d14ffad-deb6-4445-aa57-21901a4cc84a", "Accounts.CreditVoucher/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "8e6fd04b-dc79-438c-829e-87a6514b0f54", "Accounts.TransactionHead/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "91151bfb-bbe9-4642-81a0-eecd4a9b9609", "Registration.Account/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "99b88df2-0e47-416f-81d3-489de626ff40", "Accounts.AccountSubHead/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "9a2449e8-1f6c-401a-b813-940c4088f1ce", "Accounts.FeesBook/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "9dccf9ec-2e54-4745-8542-cee36074864a", "Transactions.MenuGroup", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "a037014b-68a6-43ed-8ca1-dfc26556f447", "Registration.MenuGroup", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "a070fb1d-a647-4491-b0bc-199bcaa28824", "Dashboard", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "a26baf84-bf81-42c4-9e6d-df97dd71b4f7", "Registration.Account", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "a576f4ac-90d7-46b6-abbf-24176834f501", "Dashboard", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "a5a9cbdc-c724-47ac-ae77-fde82716b45c", "Transactions.Adjustment/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "a7b230b2-5878-4f57-a0b2-e838d4713313", "UserManagement.User", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "a7c8a88a-ab7d-443b-a08a-d309055195f6", "Transactions.Deposit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "a87efd22-932c-4f0e-bc9c-6eedcb6e6355", "Registration.Account", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "b4490fd9-e5b1-4b72-82f6-f4f7158e6abf", "Accounts.DebitVoucher/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "b54b865f-b243-43ec-a21e-bfcb2e59646f", "Registration.Member", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "c2b5426c-8bd7-4f3c-b478-1e4a64764533", "UserManagement.User/Add", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "c493c268-2ea8-4aa8-a36d-c1dd224fbe0b", "Dashboard", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "c6f4fb09-7174-41d2-adfc-cc30878174ec", "Transactions.Deposit/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "ca172bd3-1f11-4fab-9de3-6e99c22bb756", "UserManagement.User/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "cb908833-932d-4084-8fa4-2fef98000ef7", "Registration.Member/Add", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "cc294cc8-e486-4126-aa64-c89ef62afe74", "Accounts.DebitVoucher", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "ccbf296e-0803-4666-b00a-6cfbbc3f316c", "Accounts.FeeParticulars", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "ccefcf01-ce0d-40ae-80e6-7e9788207329", "Registration.Account/Add", "27f9be7e-9884-49ac-be45-a5191f1dd978" },
                    { "d168cc7c-62e5-4d36-b364-84a920ca093f", "Accounts.FinancialYear/Add", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "d2750b82-f08e-4da0-84de-a822fd51bd97", "Accounts.JournalVoucher", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "d4bd2286-d517-4d81-9c26-2707bcc210bf", "Registration.Member/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "d76d98a7-d1d0-41b5-a8ca-8e335c2a3a26", "Transactions.Deposit/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "d93748ea-cf7d-4887-9674-3a746e01f0cf", "Registration.Account/Add", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "dcbf9f65-d408-47a6-9312-fa859b0581bb", "UserManagement.Role/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "de369314-fea5-4b31-9141-8183f156de00", "Accounts.FeesBook", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "e23d72a7-fb15-4c88-8abe-c78a911bdd65", "Registration.Account", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "e2e06b7e-b856-4edd-b94a-4ac3cb4e89a4", "Accounts.CreditVoucher", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "e665e6be-3023-4bb2-9cb3-d41f208ae8da", "UserManagement.User", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "e77736c5-f861-42ad-8233-7f457176d9fe", "Transactions.Adjustment/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "e8cf8ec1-7217-48be-9acd-48cef76f754d", "UserManagement.Role", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "eae3a526-61c6-4158-b7dd-66e1230ac935", "Registration.Account/Edit", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "ee38156f-3794-43f9-88c0-991452e77ede", "Accounts.FeeParticulars/Edit", "05085c3a-1dec-42ca-973b-9025b1fd0a43" },
                    { "ee53a7e4-d003-4bdd-bd7c-e8385114135b", "UserManagement.Role", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "f05295d6-4a94-4def-b8e6-797105301627", "Registration.MenuGroup", "e33e6fa1-0323-46ae-869a-105bd1753359" },
                    { "f22f0b9d-f619-4236-bd79-1d59f0a247ec", "Transactions.PaymentSchedule", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "f822ad05-38eb-436f-87e9-9d43a1e67a74", "Registration.MenuGroup", "b4a1c172-9fe1-47a5-9c07-276d0facd37d" },
                    { "fd7acf2b-e2bb-480d-9034-e3801ddfed0f", "Accounts.AccountSubHead/Delete", "05085c3a-1dec-42ca-973b-9025b1fd0a43" }
                });

            migrationBuilder.InsertData(
                table: "WorkFlowActions",
                columns: new[] { "Id", "ConfirmationMessage", "Name", "PostCondition", "PostStatusId", "PreCondition", "PreStatusId", "ReturnToType", "SuccessMessage", "TranDirection", "WorkFlowId", "WorkFlowStepId" },
                values: new object[,]
                {
                    { "1", "Are you sure to submit the Deposit?", "Submit", null, "2", null, "1", null, "Deposit submitted successfully", (short)1, "1", "1" },
                    { "2", "Are you sure to approve the Deposit?", "Approve", null, "4", null, "2", null, "Deposit approved successfully", (short)1, "1", "2" },
                    { "3", "Are you sure to return the Deposit?", "Return", null, "5", null, "2", (short)3, "Deposit returned successfully", (short)2, "1", "2" },
                    { "4", "Are you sure to submit the Adjustment?", "Submit", null, "2", null, "1", null, "Adjustment submitted successfully", (short)1, "2", "3" },
                    { "5", "Are you sure to approve the Adjustment?", "Approve", null, "4", null, "2", null, "Adjustment approved successfully", (short)1, "2", "4" },
                    { "6", "Are you sure to return the Adjustment?", "Return", null, "5", null, "2", (short)3, "Adjustment returned successfully", (short)2, "2", "4" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_AccountId",
                table: "PaymentTransactions",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_MemberId",
                table: "PaymentTransactions",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_PaymentScheduleId",
                table: "PaymentTransactions",
                column: "PaymentScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MemberId",
                table: "AspNetUsers",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_AccountNumber",
                table: "Accounts",
                column: "AccountNumber",
                unique: true,
                filter: "[AccountNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_MemberId",
                table: "Accounts",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_OrganizationId",
                table: "Accounts",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_AdjustmentItems_AccountId",
                table: "AdjustmentItems",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AdjustmentItems_AdjustmentId",
                table: "AdjustmentItems",
                column: "AdjustmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AdjustmentItems_MemberId",
                table: "AdjustmentItems",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Adjustments_OrganizationId",
                table: "Adjustments",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositItems_AccountId",
                table: "DepositItems",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositItems_DepositId",
                table: "DepositItems",
                column: "DepositId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositItems_MemberId",
                table: "DepositItems",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Deposits_OrganizationId",
                table: "Deposits",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_Code",
                table: "Members",
                column: "Code",
                unique: true,
                filter: "[Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Members_OrganizationId",
                table: "Members",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_AccountId",
                table: "PaymentSchedules",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_MemberId",
                table: "PaymentSchedules",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_OrganizationId",
                table: "PaymentSchedules",
                column: "OrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Members_MemberId",
                table: "AspNetUsers",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTransactions_Accounts_AccountId",
                table: "PaymentTransactions",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTransactions_Members_MemberId",
                table: "PaymentTransactions",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTransactions_PaymentSchedules_PaymentScheduleId",
                table: "PaymentTransactions",
                column: "PaymentScheduleId",
                principalTable: "PaymentSchedules",
                principalColumn: "Id");
        }
    }
}
