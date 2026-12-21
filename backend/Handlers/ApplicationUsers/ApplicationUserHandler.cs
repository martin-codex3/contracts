using backend.Dtos.Accounts;
using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Handlers.ApplicationUsers;

public class ApplicationUserHandler
{
    // we will first check if the user alredy exists here
    public async Task<bool> CheckIfUserExistsAsync(
        ApplicationDbContext _dbContext,
        CreateaccountDto createaccount,
        UserManager<ApplicationUser> userManager
    )
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(createaccount.Email);

        if (user is not null)
        {
            return true;
        }
        return false;
    }
}
