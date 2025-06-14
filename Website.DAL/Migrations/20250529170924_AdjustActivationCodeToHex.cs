//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace Website.DAL.Migrations
//{
//    /// <inheritdoc />
//    public partial class AdjustActivationCodeToHex : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.AlterColumn<string>(
//                name: "ActivationCode",
//                table: "GameKey",
//                type: "varchar(32)",
//                maxLength: 32,
//                nullable: false,
//                oldClrType: typeof(string),
//                oldType: "longtext")
//                .Annotation("MySql:CharSet", "utf8mb4")
//                .OldAnnotation("MySql:CharSet", "utf8mb4");
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.AlterColumn<string>(
//                name: "ActivationCode",
//                table: "GameKey",
//                type: "longtext",
//                nullable: false,
//                oldClrType: typeof(string),
//                oldType: "varchar(32)",
//                oldMaxLength: 32)
//                .Annotation("MySql:CharSet", "utf8mb4")
//                .OldAnnotation("MySql:CharSet", "utf8mb4");
//        }
//    }
//}
