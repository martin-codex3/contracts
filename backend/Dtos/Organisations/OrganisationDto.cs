namespace backend.Dtos.Organisations;

public record class OrganisationDto(
    string OrganisationName,
    string OrganisationType,
    string Industry,
    string EmailAddress,
    string PhoneNumber,
    string Country,
    string Address
);
