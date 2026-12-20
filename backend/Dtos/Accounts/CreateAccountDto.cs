namespace backend.Dtos.Accounts;

public record class CreateaccountDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string OrganisationName,
    string OrganisationType,
    string Industry,
    string EmailAddress,
    string OrganisationPhoneNumber,
    string Country,
    string Address,
    string Password
);
