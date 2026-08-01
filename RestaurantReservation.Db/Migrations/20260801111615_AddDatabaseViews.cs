using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE VIEW [dbo].[vw_ReservationDetails]
                AS
                SELECT
                    reservation.[ReservationId],
                    reservation.[ReservationDate],
                    reservation.[PartySize],

                    customer.[CustomerId],
                    CONCAT(
                        customer.[FirstName],
                        ' ',
                        customer.[LastName]
                    ) AS [CustomerName],
                    customer.[Email] AS [CustomerEmail],
                    customer.[PhoneNumber] AS [CustomerPhoneNumber],

                    restaurant.[RestaurantId],
                    restaurant.[Name] AS [RestaurantName],
                    restaurant.[Address] AS [RestaurantAddress],
                    restaurant.[PhoneNumber]
                        AS [RestaurantPhoneNumber]
                FROM [dbo].[Reservations] AS reservation
                INNER JOIN [dbo].[Customers] AS customer
                    ON customer.[CustomerId]
                        = reservation.[CustomerId]
                INNER JOIN [dbo].[Restaurants] AS restaurant
                    ON restaurant.[RestaurantId]
                        = reservation.[RestaurantId];
                """);

            migrationBuilder.Sql(
                """
                CREATE VIEW [dbo].[vw_EmployeeRestaurantDetails]
                AS
                SELECT
                    employee.[EmployeeId],
                    CONCAT(
                        employee.[FirstName],
                        ' ',
                        employee.[LastName]
                    ) AS [EmployeeName],
                    employee.[Position],

                    restaurant.[RestaurantId],
                    restaurant.[Name] AS [RestaurantName],
                    restaurant.[Address] AS [RestaurantAddress],
                    restaurant.[PhoneNumber]
                        AS [RestaurantPhoneNumber]
                FROM [dbo].[Employees] AS employee
                INNER JOIN [dbo].[Restaurants] AS restaurant
                    ON restaurant.[RestaurantId]
                        = employee.[RestaurantId];
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP VIEW [dbo].[vw_EmployeeRestaurantDetails];
                """);

            migrationBuilder.Sql(
                """
                DROP VIEW [dbo].[vw_ReservationDetails];
                """);
        }
    }
}
