using backend.Dtos.Accounts;
using FluentValidation;

namespace backend.Validations.Accounts;

public class CreateAccountValidator : AbstractValidator<CreateaccountDto>
{
    public CreateAccountValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(CreateAccount => CreateAccount.FirstName).NotNull().NotEmpty();
    }
}
