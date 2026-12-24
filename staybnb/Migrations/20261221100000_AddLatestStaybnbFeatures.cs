using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using staybnb.Data;

#nullable disable

namespace staybnb.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261221100000_AddLatestStaybnbFeatures")]
public partial class AddLatestStaybnbFeatures : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "MaxGuests", table: "HostProperties", type: "int", nullable: false, defaultValue: 2);
        migrationBuilder.AddColumn<decimal>(
            name: "SingleGuestPrice", table: "HostProperties", type: "decimal(18,2)", precision: 18, scale: 2, nullable: true);
        migrationBuilder.AddColumn<decimal>(
            name: "AdditionalGuestFee", table: "HostProperties", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m);

        migrationBuilder.AddColumn<decimal>(
            name: "AccommodationAmount", table: "Bookings", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m);
        migrationBuilder.AddColumn<decimal>(
            name: "AdditionalGuestAmount", table: "Bookings", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m);
        migrationBuilder.AddColumn<decimal>(
            name: "CleaningFeeAmount", table: "Bookings", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m);
        migrationBuilder.AddColumn<decimal>(
            name: "ServiceFeeAmount", table: "Bookings", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m);

        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted", table: "AspNetUsers", type: "bit", nullable: false, defaultValue: false);

        migrationBuilder.CreateTable(
            name: "PropertyAmenities",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PropertyAmenities", x => x.Id);
                table.ForeignKey(
                    name: "FK_PropertyAmenities_HostProperties_PropertyId",
                    column: x => x.PropertyId,
                    principalTable: "HostProperties",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PropertyAmenities_PropertyId",
            table: "PropertyAmenities",
            column: "PropertyId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "PropertyAmenities");
        migrationBuilder.DropColumn(name: "MaxGuests", table: "HostProperties");
        migrationBuilder.DropColumn(name: "SingleGuestPrice", table: "HostProperties");
        migrationBuilder.DropColumn(name: "AdditionalGuestFee", table: "HostProperties");
        migrationBuilder.DropColumn(name: "AccommodationAmount", table: "Bookings");
        migrationBuilder.DropColumn(name: "AdditionalGuestAmount", table: "Bookings");
        migrationBuilder.DropColumn(name: "CleaningFeeAmount", table: "Bookings");
        migrationBuilder.DropColumn(name: "ServiceFeeAmount", table: "Bookings");
        migrationBuilder.DropColumn(name: "IsDeleted", table: "AspNetUsers");
    }
}
