using System.Data;
using backend.Dtos.Auth;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace backend.Validations.Accounts;

public class SignInValidations : AbstractValidator<LoginDto>
{
    public SignInValidations(ApplicationDbContext _dbContext)
    {
        // we will first check if the email provided exists
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Email)
            .NotEmpty()
            .NotNull()
            .EmailAddress()
            .MustAsync(
                async (Email, cancellationToken) =>
                {
                    return await _dbContext.ApplicationUsers.AnyAsync(
                        x => x.Email != Email,
                        cancellationToken
                    );
                }
            )
            .WithMessage("The provided email does not match our records!");
        RuleFor(x => x.Password).NotEmpty().NotNull();
    }
}
