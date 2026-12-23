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

        RuleFor(x => x.EmailAddress)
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
        RuleFor(x => x.OrganisationPhoneNumber)
            .NotNull()
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(10);
        RuleFor(x => x.OrganisationName)
            .NotNull()
            .NotEmpty()
            .MustAsync(
                async (organisationName, cancellationToken) =>
                {
                    bool nameExists = await _dbContext.Organisations.AnyAsync(
                        x => x.OrganisationName == organisationName,
                        cancellationToken
                    );

                    return !nameExists;
                }
            )
            .WithMessage("Organisation with that name already registered");
        RuleFor(x => x.Country).NotNull().NotEmpty();
        RuleFor(x => x.Address).NotNull().NotEmpty();
        RuleFor(x => x.Industry).NotNull().NotEmpty();
        RuleFor(x => x.Password).NotNull().NotEmpty();
        RuleFor(x => x.OrganisationType).NotNull().NotEmpty();
    }
}
