using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionePartite.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES ('977520c0-0838-43ce-b199-5f85525d6615', 'Admin', 'ADMIN') ");
            migrationBuilder.Sql("INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES ('5544ea9c-80b7-40d9-b8b1-5b3d352f6059', 'Manager', 'MANAGER') ");
            migrationBuilder.Sql("INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES ('054aa066-749a-41e3-a0af-2dc42d6a2607', 'User', 'USER') ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM AspNetRoles WHERE Id IN ('977520c0-0838-43ce-b199-5f85525d6615', '5544ea9c-80b7-40d9-b8b1-5b3d352f6059', '054aa066-749a-41e3-a0af-2dc42d6a2607')");
        }
    }
}
