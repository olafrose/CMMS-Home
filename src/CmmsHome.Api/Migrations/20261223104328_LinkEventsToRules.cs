using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CmmsHome.Api.Migrations
{
    /// <inheritdoc />
    public partial class LinkEventsToRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventRules",
                columns: table => new
                {
                    MaintenanceEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    MaintenanceRuleId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventRules", x => new { x.MaintenanceEventId, x.MaintenanceRuleId });
                    table.ForeignKey(
                        name: "FK_EventRules_Events_MaintenanceEventId",
                        column: x => x.MaintenanceEventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventRules_Rules_MaintenanceRuleId",
                        column: x => x.MaintenanceRuleId,
                        principalTable: "Rules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventRules_MaintenanceRuleId",
                table: "EventRules",
                column: "MaintenanceRuleId");

            // History as it happened: until now, every logged event restarted every interval
            // (0) and usage (2) schedule on its target. Recording that keeps deleting an
            // existing event rolling back exactly what it set; new events link only the
            // schedules they name.
            migrationBuilder.Sql("""
                INSERT INTO "EventRules" ("MaintenanceEventId", "MaintenanceRuleId")
                SELECT e."Id", r."Id"
                FROM "Events" e
                JOIN "Rules" r
                  ON r."EquipmentId" IS NOT DISTINCT FROM e."EquipmentId"
                 AND r."StorageLocationId" IS NOT DISTINCT FROM e."StorageLocationId"
                WHERE r."ScheduleType" IN (0, 2);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventRules");
        }
    }
}
