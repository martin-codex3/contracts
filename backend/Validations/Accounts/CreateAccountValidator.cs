using backend.Dtos.Accounts;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace backend.Validations.Accounts;

public class CreateAccountValidator : AbstractValidator<CreateaccountDto>
{
    public CreateAccountValidator(ApplicationDbContext _dbContext)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FirstName).NotNull().NotEmpty();
        RuleFor(x => x.LastName).NotNull().NotEmpty();
        RuleFor(x => x.Email)
            .NotNull()
            .NotEmpty()
            .EmailAddress()
            .MustAsync(
                async (Email, cancellationToken) =>
                {
                    bool emailExists = await _dbContext.ApplicationUsers.AnyAsync(
                        x => x.Email == Email,
                        cancellationToken
                    );

                    return !emailExists;
                }
            )
            .WithMessage("The provided email already exists for another account!");
        RuleFor(x => x.PhoneNumber).NotNull().NotEmpty().MinimumLength(10).MaximumLength(10);
    }
}
