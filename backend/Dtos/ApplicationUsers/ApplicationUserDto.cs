namespace backend.Dtos.ApplicationUsers;

public record class ApplicationUserDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber
);
