using System.ComponentModel.DataAnnotations;

namespace RestaurantReservation.API.Filters;

public class ValidationFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var argument = context.Arguments.FirstOrDefault(a => a is T);

        if (argument is not null)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(argument);
            var isValid = Validator.TryValidateObject(argument, validationContext, validationResults, true);

            if (!isValid)
            {
                var errors = validationResults
                    .Where(r => r.MemberNames.Any())
                    .GroupBy(r => r.MemberNames.First(), r => r.ErrorMessage ?? "Invalid value.")
                    .ToDictionary(g => g.Key, g => g.ToArray());

                return Results.ValidationProblem(errors);
            }
        }

        return await next(context);
    }
}
