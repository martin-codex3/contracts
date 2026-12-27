namespace backend.Dtos.ApplicationUsers;

public record class ApplicationUserResponseDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string JobTitle,
    string ProfileImageName,
    string ProfileImagePath,
    string ProfileDescription
);
