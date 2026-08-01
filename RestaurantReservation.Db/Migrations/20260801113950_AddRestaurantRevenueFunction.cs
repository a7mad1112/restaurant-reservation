using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantRevenueFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE FUNCTION [dbo].[CalculateRestaurantRevenue]
                (
                    @RestaurantId INT
                )
                RETURNS DECIMAL(18,2)
                AS
                BEGIN
                    DECLARE @TotalRevenue DECIMAL(18,2);

                    SELECT
                        @TotalRevenue = COALESCE(
                            CAST(
                                SUM([orders].[TotalAmount])
                                AS DECIMAL(18,2)
                            ),
                            0.00
                        )
                    FROM [dbo].[Orders] AS [orders]
                    INNER JOIN [dbo].[Reservations] AS [reservations]
                        ON [reservations].[ReservationId]
                            = [orders].[ReservationId]
                    WHERE [reservations].[RestaurantId]
                        = @RestaurantId;

                    RETURN @TotalRevenue;
                END;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP FUNCTION [dbo].[CalculateRestaurantRevenue];
                """);
        }
    }
}
