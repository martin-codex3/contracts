using backend.Dtos.ApplicationUsers;
using backend.Models;

namespace backend.Mappings.ApplicationUsers;

public static class ApplicationUserMapping
{
    // the response data
    public static ApplicationUserResponseDto ToUserResponseMapping(
        this ApplicationUser applicationUser
    )
    {
        return new(
            FirstName: applicationUser.FirstName ?? "",
            LastName: applicationUser.LastName ?? "",
            Email: applicationUser.Email ?? "",
            PhoneNumber: applicationUser.PhoneNumber ?? "",
            JobTitle: applicationUser.JobTitle ?? "",
            ProfileDescription: applicationUser.ProfileDescription ?? "",
            ProfileImageName: applicationUser.ProfileImageName ?? "",
            ProfileImagePath: applicationUser.ProfileImagePath ?? ""
        );
    }

    // for updating the profile
    public static ApplicationUser ToUpdateApplicationUser(
        this UpdateProfileDto updateProfile,
        string Id
    )
    {
        return new()
        {
            Id = Id,
            FirstName = updateProfile.FirstName,
            LastName = updateProfile.LastName ?? "",
            Email = updateProfile.Email ?? "",
            PhoneNumber = updateProfile.PhoneNumber ?? "",
            JobTitle = updateProfile.JobTitle ?? "",
            ProfileDescription = updateProfile.ProfileDescription ?? "",
            ProfileImageName = updateProfile.ProfileImageName ?? "",
            ProfileImagePath = updateProfile.ProfileImagePath ?? "",
        };
    }
}
