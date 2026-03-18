using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viyal.HIS.MVC.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WhatsAppTemplateHeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    WebPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppTemplateHeader", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WhatsAppParameter",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateKeyId = table.Column<int>(type: "int", nullable: true),
                    RowGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ForeignKey = table.Column<long>(type: "bigint", nullable: true),
                    QueryParams = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WhatsAppParameter_WhatsAppTemplateHeader_TemplateKeyId",
                        column: x => x.TemplateKeyId,
                        principalTable: "WhatsAppTemplateHeader",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WhatsAppTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalId = table.Column<long>(type: "bigint", nullable: false),
                    ClinicId = table.Column<long>(type: "bigint", nullable: true),
                    TemplateKeyId = table.Column<int>(type: "int", nullable: false),
                    FormatString = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppTemplate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WhatsAppTemplate_WhatsAppTemplateHeader_TemplateKeyId",
                        column: x => x.TemplateKeyId,
                        principalTable: "WhatsAppTemplateHeader",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppParameter_TemplateKeyId_ForeignKey",
                table: "WhatsAppParameter",
                columns: new[] { "TemplateKeyId", "ForeignKey" },
                unique: true,
                filter: "[TemplateKeyId] IS NOT NULL AND [ForeignKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppTemplate_HospitalId_ClinicId_TemplateKeyId",
                table: "WhatsAppTemplate",
                columns: new[] { "HospitalId", "ClinicId", "TemplateKeyId" },
                unique: true,
                filter: "[ClinicId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppTemplate_TemplateKeyId",
                table: "WhatsAppTemplate",
                column: "TemplateKeyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WhatsAppParameter");

            migrationBuilder.DropTable(
                name: "WhatsAppTemplate");

            migrationBuilder.DropTable(
                name: "WhatsAppTemplateHeader");
        }
    }
}
