using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoServerApp.Migrations;

/// <inheritdoc />
public partial class _20261223143758_AddSchedule : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TimeSlots",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                StartTime = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                EndTime = table.Column<TimeSpan>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TimeSlots", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ScheduleEvents",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Location = table.Column<string>(type: "TEXT", nullable: true),
                Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                TimeSlotId = table.Column<int>(type: "INTEGER", nullable: false),
                Category = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduleEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ScheduleEvents_TimeSlots_TimeSlotId",
                    column: x => x.TimeSlotId,
                    principalTable: "TimeSlots",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "TimeSlots",
            columns: new[] { "Id", "EndTime", "Name", "StartTime" },
            values: new object[,]
            {
                { 1, new TimeSpan(0, 9, 35, 0, 0), "1 пара / Утро", new TimeSpan(0, 8, 0, 0, 0) },
                { 2, new TimeSpan(0, 11, 20, 0, 0), "2 пара", new TimeSpan(0, 9, 45, 0, 0) },
                { 3, new TimeSpan(0, 13, 5, 0, 0), "3 пара / День", new TimeSpan(0, 11, 30, 0, 0) },
                { 4, new TimeSpan(0, 15, 20, 0, 0), "4 пара / Вечер", new TimeSpan(0, 13, 45, 0, 0) }
            });

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleEvents_TimeSlotId",
            table: "ScheduleEvents",
            column: "TimeSlotId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ScheduleEvents");

        migrationBuilder.DropTable(
            name: "TimeSlots");
    }
}
