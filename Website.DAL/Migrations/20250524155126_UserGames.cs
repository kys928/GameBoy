//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace Website.DAL.Migrations
//{
//    /// <inheritdoc />
//    public partial class UserGames : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.CreateTable(
//                   name: "UserGames",
//                   columns: table => new
//                   {
//                       UserId = table.Column<int>(type: "int", nullable: false),
//                       GameId = table.Column<int>(type: "int", nullable: false),
//                       PurchaseDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
//                       TransactionHash = table.Column<string>(type: "longtext", nullable: false)
//                           .Annotation("MySql:CharSet", "utf8mb4")
//                   },
//                   constraints: table =>
//                   {
//                       table.PrimaryKey("PK_UserGames", x => new { x.UserId, x.GameId });
//                       table.ForeignKey(
//                           name: "FK_UserGames_Games_GameId",
//                           column: x => x.GameId,
//                           principalTable: "Games",
//                           principalColumn: "GameID",
//                           onDelete: ReferentialAction.Cascade);
//                       table.ForeignKey(
//                           name: "FK_UserGames_Users_UserId",
//                           column: x => x.UserId,
//                           principalTable: "Users",
//                           principalColumn: "Id",
//                           onDelete: ReferentialAction.Cascade);
//                   })
//                   .Annotation("MySql:CharSet", "utf8mb4");

//            migrationBuilder.CreateIndex(
//                name: "IX_UserGames_GameId",
//                table: "UserGames",
//                column: "GameId");
//        }


//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {

//        }
//    }
//}
