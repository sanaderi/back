using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamaEdtech.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentTypePriceMultiplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PriceMultiplier",
                table: "CurriculumDocumentTypes",
                type: "numeric(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);

            // Each copied type takes its lookup item's current price_multiplier, so prices stay as they are even when the
            // copy no longer runs (after the write switch); 1 and unreadable values stay empty, which is 1.
            migrationBuilder.Sql("""
                UPDATE d SET d.PriceMultiplier = m.Value
                FROM CurriculumDocumentTypes d
                JOIN LegacyTaxonomyItems i ON i.Id = d.LegacyId
                CROSS APPLY (SELECT TRY_CAST(JSON_VALUE(i.Metadata, '$.price_multiplier') AS decimal(9, 4)) AS Value) m
                WHERE ISJSON(i.Metadata) = 1 AND m.Value IS NOT NULL AND m.Value <> 1 AND m.Value BETWEEN 0 AND 10;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriceMultiplier",
                table: "CurriculumDocumentTypes");
        }
    }
}
