using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_appointments_employees_employee_id",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_services_service_id",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_services_employees_employee_id",
                table: "employee_services");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_services_services_service_id",
                table: "employee_services");

            migrationBuilder.DropForeignKey(
                name: "fk_time_off_employees_employee_id",
                table: "time_off");

            migrationBuilder.DropForeignKey(
                name: "fk_working_hours_employees_employee_id",
                table: "working_hours");

            migrationBuilder.DropIndex(
                name: "ix_appointments_service_id",
                table: "appointments");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_services_business_id_id",
                table: "services",
                columns: new[] { "business_id", "id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_employees_business_id_id",
                table: "employees",
                columns: new[] { "business_id", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_working_hours_business_id_employee_id",
                table: "working_hours",
                columns: new[] { "business_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_time_off_business_id_employee_id",
                table: "time_off",
                columns: new[] { "business_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_services_business_id_employee_id",
                table: "employee_services",
                columns: new[] { "business_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_employee_services_business_id_service_id",
                table: "employee_services",
                columns: new[] { "business_id", "service_id" });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_business_id_employee_id",
                table: "appointments",
                columns: new[] { "business_id", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_business_id_service_id",
                table: "appointments",
                columns: new[] { "business_id", "service_id" });

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_employees_business_id_employee_id",
                table: "appointments",
                columns: new[] { "business_id", "employee_id" },
                principalTable: "employees",
                principalColumns: new[] { "business_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_services_business_id_service_id",
                table: "appointments",
                columns: new[] { "business_id", "service_id" },
                principalTable: "services",
                principalColumns: new[] { "business_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_services_employees_business_id_employee_id",
                table: "employee_services",
                columns: new[] { "business_id", "employee_id" },
                principalTable: "employees",
                principalColumns: new[] { "business_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_services_services_business_id_service_id",
                table: "employee_services",
                columns: new[] { "business_id", "service_id" },
                principalTable: "services",
                principalColumns: new[] { "business_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_time_off_employees_business_id_employee_id",
                table: "time_off",
                columns: new[] { "business_id", "employee_id" },
                principalTable: "employees",
                principalColumns: new[] { "business_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_working_hours_employees_business_id_employee_id",
                table: "working_hours",
                columns: new[] { "business_id", "employee_id" },
                principalTable: "employees",
                principalColumns: new[] { "business_id", "id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_appointments_employees_business_id_employee_id",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_appointments_services_business_id_service_id",
                table: "appointments");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_services_employees_business_id_employee_id",
                table: "employee_services");

            migrationBuilder.DropForeignKey(
                name: "fk_employee_services_services_business_id_service_id",
                table: "employee_services");

            migrationBuilder.DropForeignKey(
                name: "fk_time_off_employees_business_id_employee_id",
                table: "time_off");

            migrationBuilder.DropForeignKey(
                name: "fk_working_hours_employees_business_id_employee_id",
                table: "working_hours");

            migrationBuilder.DropIndex(
                name: "ix_working_hours_business_id_employee_id",
                table: "working_hours");

            migrationBuilder.DropIndex(
                name: "ix_time_off_business_id_employee_id",
                table: "time_off");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_services_business_id_id",
                table: "services");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_employees_business_id_id",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "ix_employee_services_business_id_employee_id",
                table: "employee_services");

            migrationBuilder.DropIndex(
                name: "ix_employee_services_business_id_service_id",
                table: "employee_services");

            migrationBuilder.DropIndex(
                name: "ix_appointments_business_id_employee_id",
                table: "appointments");

            migrationBuilder.DropIndex(
                name: "ix_appointments_business_id_service_id",
                table: "appointments");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_service_id",
                table: "appointments",
                column: "service_id");

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_employees_employee_id",
                table: "appointments",
                column: "employee_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_appointments_services_service_id",
                table: "appointments",
                column: "service_id",
                principalTable: "services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_services_employees_employee_id",
                table: "employee_services",
                column: "employee_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_employee_services_services_service_id",
                table: "employee_services",
                column: "service_id",
                principalTable: "services",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_time_off_employees_employee_id",
                table: "time_off",
                column: "employee_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_working_hours_employees_employee_id",
                table: "working_hours",
                column: "employee_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
