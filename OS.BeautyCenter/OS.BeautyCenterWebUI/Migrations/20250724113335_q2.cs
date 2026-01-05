using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OS.BeautyCenterWebUI.Migrations
{
    /// <inheritdoc />
    public partial class q2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ui");

            migrationBuilder.CreateTable(
                name: "MainPages",
                schema: "ui",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BannerLogo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BannerTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BannerDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BannerButton = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BannerImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutUpperDescreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutDescreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutButton = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutNumber = table.Column<int>(type: "int", nullable: false),
                    AboutDescreption2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentDescreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentLogo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentTitle2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentDescreption2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentLogo2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentTitle3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentDescreption3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestimonialNumbers = table.Column<int>(type: "int", nullable: false),
                    TestimonialDescreptions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestimonialNames = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestimonialLocations = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestimonialImages = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlogUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlogTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlogDescreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "ui",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                schema: "ui",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MassageSelect = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentDateTime = table.Column<int>(type: "int", nullable: false),
                    Descreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Button = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_MainPages_MainPageId",
                        column: x => x.MainPageId,
                        principalSchema: "ui",
                        principalTable: "MainPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Blogs",
                schema: "ui",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Button = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descreption2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Button2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descreption3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Button3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blogs_MainPages_MainPageId",
                        column: x => x.MainPageId,
                        principalSchema: "ui",
                        principalTable: "MainPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                schema: "ui",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_MainPages_MainPageId",
                        column: x => x.MainPageId,
                        principalSchema: "ui",
                        principalTable: "MainPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MainPageId",
                schema: "ui",
                table: "Appointments",
                column: "MainPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_MainPageId",
                schema: "ui",
                table: "Blogs",
                column: "MainPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_MainPageId",
                schema: "ui",
                table: "Services",
                column: "MainPageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments",
                schema: "ui");

            migrationBuilder.DropTable(
                name: "Blogs",
                schema: "ui");

            migrationBuilder.DropTable(
                name: "Services",
                schema: "ui");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "ui");

            migrationBuilder.DropTable(
                name: "MainPages",
                schema: "ui");
        }
    }
}
