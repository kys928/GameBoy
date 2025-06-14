//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace Website.DAL.Migrations
//{
//    /// <inheritdoc />
//    public partial class AddGameOwnershipWithKeys : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            // Drop the foreign key constraint on games.UserID
//            migrationBuilder.DropForeignKey(
//                name: "games_ibfk_1", // Name of the foreign key constraint causing the error
//                table: "games");

//            // Remove UserID column from the games table
//            migrationBuilder.DropColumn(
//                name: "UserID",
//                table: "games");

//            // Add unique index on ActivationCode in GameKey
//            migrationBuilder.CreateIndex(
//                name: "IX_GameKey_ActivationCode",
//                table: "GameKey",
//                column: "ActivationCode",
//                unique: true);

//            // Drop the old (nullable) foreign key constraint
//            migrationBuilder.DropForeignKey(
//                name: "FK_GameKey_users_UserId",
//                table: "GameKey");

//            // Alter the column to make it non-nullable
//            migrationBuilder.AlterColumn<int>(
//                name: "UserId",
//                table: "GameKey",
//                type: "int",
//                nullable: false,
//                oldClrType: typeof(int),
//                oldType: "int",
//                oldNullable: true);

//            // Re-add the foreign key constraint with cascade behavior (optional)
//            migrationBuilder.AddForeignKey(
//                name: "FK_GameKey_users_UserId",
//                table: "GameKey",
//                column: "UserId",
//                principalTable: "users",
//                principalColumn: "ID",
//                onDelete: ReferentialAction.Cascade);

//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            // Re-add UserID column to the games table
//            migrationBuilder.AddColumn<int>(
//                name: "UserID",
//                table: "games",
//                type: "int",
//                nullable: true);

//            // Drop unique index on ActivationCode
//            migrationBuilder.DropIndex(
//                name: "IX_GameKey_ActivationCode",
//                table: "GameKey");

//            // Drop the strict foreign key constraint
//            migrationBuilder.DropForeignKey(
//                name: "FK_GameKey_users_UserId",
//                table: "GameKey");

//            // Revert column to nullable
//            migrationBuilder.AlterColumn<int>(
//                name: "UserId",
//                table: "GameKey",
//                type: "int",
//                nullable: true,
//                oldClrType: typeof(int),
//                oldType: "int");

//            // Re-add the nullable foreign key constraint
//            migrationBuilder.AddForeignKey(
//                name: "FK_GameKey_users_UserId",
//                table: "GameKey",
//                column: "UserId",
//                principalTable: "users",
//                principalColumn: "ID",
//                onDelete: ReferentialAction.SetNull);

//        }
//    }
//}
