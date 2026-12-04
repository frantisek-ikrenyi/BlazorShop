using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class InsertInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sql = string.Empty;
            string sqlResName = "InsertInitialDataPostgreSql.sql";
            using (System.IO.TextReader reader = new System.IO.StreamReader(sqlResName))
            {
                sql = reader.ReadToEnd();
                var now = DateTime.Now;
                sql = sql.Replace("2025-10-17 00:00:00.0000000", now.Date.ToString("yyyy-MM-dd 00:00:00.0000000"));
            }
            migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
