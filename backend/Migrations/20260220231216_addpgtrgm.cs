using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BulletPointManager.Migrations
{
    /// <inheritdoc />
    public partial class addpgtrgm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS pg_trgm;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
