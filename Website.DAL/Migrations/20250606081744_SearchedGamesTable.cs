//using System;
//using Microsoft.EntityFrameworkCore.Metadata;
//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace Website.DAL.Migrations
//{
//    /// <inheritdoc />
//    public partial class SearchedGamesTable : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.CreateTable(
//                name: "SearchedGames",
//                columns: table => new
//                {
//                    SearchId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
//                    UserId = table.Column<int>(type: "int", nullable: false),
//                    GameId = table.Column<int>(type: "int", nullable: false),
//                    SearchDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_SearchedGames", x => x.SearchId);
//                    table.ForeignKey(
//                        name: "FK_SearchedGames_Games_GameId",
//                        column: x => x.GameId,
//                        principalTable: "Games",
//                        principalColumn: "GameID",
//                        onDelete: ReferentialAction.Cascade);
//                    table.ForeignKey(
//                        name: "FK_SearchedGames_Users_UserId",
//                        column: x => x.UserId,
//                        principalTable: "Users",
//                        principalColumn: "Id",
//                        onDelete: ReferentialAction.Cascade);
//                })
//                .Annotation("MySql:CharSet", "utf8mb4");

//            migrationBuilder.CreateIndex(
//                name: "IX_SearchedGames_GameId",
//                table: "SearchedGames",
//                column: "GameId");

//            migrationBuilder.CreateIndex(
//                name: "IX_SearchedGames_UserId",
//                table: "SearchedGames",
//                column: "UserId");
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropTable(
//                name: "SearchedGames");
//        }
//    }
//}
