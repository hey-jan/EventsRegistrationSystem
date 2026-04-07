using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventsRegistrationSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Event",
                columns: table => new
                {
                    evCode = table.Column<int>(type: "int", nullable: false),
                    evName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    evDate = table.Column<DateOnly>(type: "date", nullable: false),
                    evVenue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    evFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Event", x => x.evCode);
                });

            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    partID = table.Column<int>(type: "int", nullable: false),
                    evCode = table.Column<int>(type: "int", nullable: false),
                    partFName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    partLName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    partDRate = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.partID);
                    table.ForeignKey(
                        name: "FK_Participants_Event_evCode",
                        column: x => x.evCode,
                        principalTable: "Event",
                        principalColumn: "evCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Registration",
                columns: table => new
                {
                    regCode = table.Column<int>(type: "int", nullable: false),
                    partID = table.Column<int>(type: "int", nullable: false),
                    regDate = table.Column<DateOnly>(type: "date", nullable: false),
                    regFeePaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    regPMode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registration", x => x.regCode);
                    table.ForeignKey(
                        name: "FK_Registration_Participants_partID",
                        column: x => x.partID,
                        principalTable: "Participants",
                        principalColumn: "partID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Participants_evCode",
                table: "Participants",
                column: "evCode");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_partID",
                table: "Registration",
                column: "partID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Registration");

            migrationBuilder.DropTable(
                name: "Participants");

            migrationBuilder.DropTable(
                name: "Event");
        }
    }
}
