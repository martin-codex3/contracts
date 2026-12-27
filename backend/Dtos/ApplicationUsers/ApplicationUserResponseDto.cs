namespace backend.Dtos.ApplicationUsers;

public record class ApplicationUserResponseDto(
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
    string Address
);
