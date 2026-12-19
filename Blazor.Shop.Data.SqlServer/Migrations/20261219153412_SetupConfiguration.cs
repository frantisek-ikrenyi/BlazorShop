using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class SetupConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sql = string.Empty;
            string sqlResName = "InstallationScriptSqlServer.sql";
            using (System.IO.TextReader reader = new System.IO.StreamReader(sqlResName))
            {
                sql = reader.ReadToEnd();
            }
            migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
