using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace my_books.Migrations
{
    /// <inheritdoc />
    public partial class FixedTableNameBooks_Authors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Athors_Authors_AuthorId",
                table: "Books_Athors");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Athors_Books_BookId",
                table: "Books_Athors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books_Athors",
                table: "Books_Athors");

            migrationBuilder.RenameTable(
                name: "Books_Athors",
                newName: "Books_Authors");

            migrationBuilder.RenameIndex(
                name: "IX_Books_Athors_BookId",
                table: "Books_Authors",
                newName: "IX_Books_Authors_BookId");

            migrationBuilder.RenameIndex(
                name: "IX_Books_Athors_AuthorId",
                table: "Books_Authors",
                newName: "IX_Books_Authors_AuthorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books_Authors",
                table: "Books_Authors",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_Authors_AuthorId",
                table: "Books_Authors",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_Books_BookId",
                table: "Books_Authors",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_Authors_AuthorId",
                table: "Books_Authors");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_Books_BookId",
                table: "Books_Authors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books_Authors",
                table: "Books_Authors");

            migrationBuilder.RenameTable(
                name: "Books_Authors",
                newName: "Books_Athors");

            migrationBuilder.RenameIndex(
                name: "IX_Books_Authors_BookId",
                table: "Books_Athors",
                newName: "IX_Books_Athors_BookId");

            migrationBuilder.RenameIndex(
                name: "IX_Books_Authors_AuthorId",
                table: "Books_Athors",
                newName: "IX_Books_Athors_AuthorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books_Athors",
                table: "Books_Athors",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Athors_Authors_AuthorId",
                table: "Books_Athors",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Athors_Books_BookId",
                table: "Books_Athors",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
