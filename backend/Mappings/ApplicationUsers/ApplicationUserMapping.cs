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
            FirstName: applicationUser.FirstName ?? "not set",
            LastName: applicationUser.LastName ?? "not set",
            Email: applicationUser.Email ?? "not set",
            PhoneNumber: applicationUser.PhoneNumber ?? "not set",
            JobTitle: applicationUser.JobTitle ?? "not set",
            ProfileDescription: applicationUser.ProfileDescription ?? "not set",
            ProfileImageName: applicationUser.ProfileImageName ?? "not set",
            ProfileImagePath: applicationUser.ProfileImagePath ?? "not set"
        );
    }
}
