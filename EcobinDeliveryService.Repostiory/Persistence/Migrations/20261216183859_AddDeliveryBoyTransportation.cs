using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcobinDeliveryService.Repostiory.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryBoyTransportation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeliveredAt",
                table: "deliveries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeliveryBoyAcceptedAt",
                table: "deliveries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeliveryBoyId",
                table: "deliveries",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DestinationAddress",
                table: "deliveries",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "InTransitAt",
                table: "deliveries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PickedUpAt",
                table: "deliveries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_deliveries_DeliveryBoyId",
                table: "deliveries",
                column: "DeliveryBoyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_deliveries_DeliveryBoyId",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "DeliveredAt",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "DeliveryBoyAcceptedAt",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "DeliveryBoyId",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "DestinationAddress",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "InTransitAt",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "PickedUpAt",
                table: "deliveries");
        }
    }
}
