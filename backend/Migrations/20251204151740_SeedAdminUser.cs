using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quick_Dish.Migrations
{
    public partial class SeedAdminUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var createdAt = new DateTime(2025, 12, 4, 0, 0, 0, DateTimeKind.Utc);

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "name", "email", "password", "phone", "avatar", "status", "created_at", "updated_at" },
                values: new object[]
                {
                    1L,
                    "Administrator",
                    "admin@quickdish.com.br",
                    "admin",
                    null,
                    null,
                    true,
                    createdAt,
                    createdAt
                });

            migrationBuilder.InsertData(
                table: "employees",
                columns: new[] { "id", "user_id", "job_title", "salary", "hire_date", "termination_date", "work_schedule", "created_at", "updated_at", "deleted_at" },
                values: new object[]
                {
                    1,
                    1L,
                    "Administrador",
                    0m,
                    new DateOnly(2025, 12, 4),
                    null,
                    null,
                    createdAt,
                    createdAt,
                    null
                });
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: 1L);
        }
    }
}
