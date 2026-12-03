using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cocisiu_Beatrice_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Complete the lab data only when the existing database has fewer entries.
            migrationBuilder.Sql("""
                DECLARE @publishersNeeded int = 3 - (SELECT COUNT(*) FROM Publisher);
                IF @publishersNeeded > 0
                    INSERT INTO Publisher (PublisherName)
                    SELECT TOP (@publishersNeeded) sample.Name
                    FROM (VALUES (1, N'Humanitas'), (2, N'Nemira'), (3, N'Arthur')) sample(Position, Name)
                    WHERE NOT EXISTS (SELECT 1 FROM Publisher WHERE PublisherName = sample.Name)
                    ORDER BY sample.Position;

                DECLARE @booksNeeded int = 2 - (SELECT COUNT(*) FROM Book);
                IF @booksNeeded > 0
                    INSERT INTO Book (Title, Author, Price, PublishingDate, PublisherID)
                    SELECT TOP (@booksNeeded) sample.Title, sample.Author, sample.Price, sample.Published,
                        (SELECT TOP (1) ID FROM Publisher
                         ORDER BY CASE WHEN PublisherName = sample.PublisherName THEN 0 ELSE 1 END, ID)
                    FROM (VALUES
                        (1, N'Amintiri din copilărie', N'Ion Creangă', 35.00, '20200101', N'Humanitas'),
                        (2, N'Poezii', N'Mihai Eminescu', 29.00, '20210101', N'Arthur')
                    ) sample(Position, Title, Author, Price, Published, PublisherName)
                    WHERE NOT EXISTS (SELECT 1 FROM Book WHERE Title = sample.Title AND Author = sample.Author)
                    ORDER BY sample.Position;
                """);

            migrationBuilder.AddColumn<int>(
                name: "AuthorID",
                table: "Book",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.ID);
                });

            migrationBuilder.Sql("""
                SELECT DISTINCT n.FullName,
                       RTRIM(LEFT(n.FullName, LEN(n.FullName) - split.LastNameLength)) AS FirstName,
                       RIGHT(n.FullName, split.LastNameLength) AS LastName
                INTO #BookAuthorNames
                FROM Book AS b
                CROSS APPLY (VALUES (TRIM(b.Author))) AS n(FullName)
                CROSS APPLY (VALUES (CHARINDEX(' ', REVERSE(n.FullName) + ' ') - 1)) AS split(LastNameLength);

                INSERT INTO Authors (FirstName, LastName)
                SELECT DISTINCT FirstName, LastName FROM #BookAuthorNames;

                UPDATE b SET AuthorID = a.ID
                FROM Book AS b
                JOIN #BookAuthorNames AS n ON n.FullName = TRIM(b.Author)
                JOIN Authors AS a ON a.FirstName = n.FirstName AND a.LastName = n.LastName;

                DROP TABLE #BookAuthorNames;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "AuthorID",
                table: "Book",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Author",
                table: "Book");

            migrationBuilder.CreateIndex(
                name: "IX_Book_AuthorID",
                table: "Book",
                column: "AuthorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Book_Authors_AuthorID",
                table: "Book",
                column: "AuthorID",
                principalTable: "Authors",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Book_Authors_AuthorID",
                table: "Book");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Book",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE b SET Author = TRIM(CONCAT(a.FirstName, ' ', a.LastName))
                FROM Book AS b
                JOIN Authors AS a ON a.ID = b.AuthorID;
                """);

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Book_AuthorID",
                table: "Book");

            migrationBuilder.DropColumn(
                name: "AuthorID",
                table: "Book");
        }
    }
}
