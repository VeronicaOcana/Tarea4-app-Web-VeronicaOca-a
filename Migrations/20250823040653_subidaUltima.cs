using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hospitalarioOcaña.Migrations
{
    /// <inheritdoc />
    public partial class subidaUltima : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Doctor_EntrenadorDoctorId",
                table: "Citas");

            migrationBuilder.DropIndex(
                name: "IX_Citas_EntrenadorDoctorId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "EntrenadorDoctorId",
                table: "Citas");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_DoctorId",
                table: "Citas",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Doctor_DoctorId",
                table: "Citas",
                column: "DoctorId",
                principalTable: "Doctor",
                principalColumn: "DoctorId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Doctor_DoctorId",
                table: "Citas");

            migrationBuilder.DropIndex(
                name: "IX_Citas_DoctorId",
                table: "Citas");

            migrationBuilder.AddColumn<int>(
                name: "EntrenadorDoctorId",
                table: "Citas",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Citas_EntrenadorDoctorId",
                table: "Citas",
                column: "EntrenadorDoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Doctor_EntrenadorDoctorId",
                table: "Citas",
                column: "EntrenadorDoctorId",
                principalTable: "Doctor",
                principalColumn: "DoctorId");
        }
    }
}
