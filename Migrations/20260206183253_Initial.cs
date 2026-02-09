using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceConnect.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbCustomers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCustomers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbProvides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbProvides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbServicescs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbServicescs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiesId = table.Column<int>(type: "int", nullable: false),
                    ProvideId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbRequests_TbCustomers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "TbCustomers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbRequests_TbProvides_ProvideId",
                        column: x => x.ProvideId,
                        principalTable: "TbProvides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbRequests_TbServicescs_ServiesId",
                        column: x => x.ServiesId,
                        principalTable: "TbServicescs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TbServiesProviders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiesId = table.Column<int>(type: "int", nullable: false),
                    ProvideId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbServiesProviders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbServiesProviders_TbProvides_ProvideId",
                        column: x => x.ProvideId,
                        principalTable: "TbProvides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbServiesProviders_TbServicescs_ServiesId",
                        column: x => x.ServiesId,
                        principalTable: "TbServicescs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbRequests_CustomerId",
                table: "TbRequests",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TbRequests_ProvideId",
                table: "TbRequests",
                column: "ProvideId");

            migrationBuilder.CreateIndex(
                name: "IX_TbRequests_ServiesId",
                table: "TbRequests",
                column: "ServiesId");

            migrationBuilder.CreateIndex(
                name: "IX_TbServiesProviders_ProvideId",
                table: "TbServiesProviders",
                column: "ProvideId");

            migrationBuilder.CreateIndex(
                name: "IX_TbServiesProviders_ServiesId",
                table: "TbServiesProviders",
                column: "ServiesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbRequests");

            migrationBuilder.DropTable(
                name: "TbServiesProviders");

            migrationBuilder.DropTable(
                name: "TbCustomers");

            migrationBuilder.DropTable(
                name: "TbProvides");

            migrationBuilder.DropTable(
                name: "TbServicescs");
        }
    }
}
