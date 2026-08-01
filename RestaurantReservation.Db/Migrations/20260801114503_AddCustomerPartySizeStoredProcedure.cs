using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerPartySizeStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE PROCEDURE [dbo].[GetCustomersByMinimumPartySize]
                    @PartySize INT
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT DISTINCT
                        customer.[CustomerId],
                        customer.[FirstName],
                        customer.[LastName],
                        customer.[Email],
                        customer.[PhoneNumber]
                    FROM [dbo].[Customers] AS customer
                    INNER JOIN [dbo].[Reservations] AS reservation
                        ON reservation.[CustomerId]
                            = customer.[CustomerId]
                    WHERE reservation.[PartySize] > @PartySize;
                END;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP PROCEDURE [dbo].[GetCustomersByMinimumPartySize];
                """);
        }
    }
}
