using backend.Dtos.Accounts;
using backend.Models;
using backend.Models.Organisations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Handlers.ApplicationUsers;

public class ApplicationUserHandler
{
    // we will first check if the user alredy exists here
    public async Task<bool> CheckIfUserExistsAsync(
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

    // this will check if the organisation email already exists
    public async Task<bool> CheckIfOrganisationExistsAsync(
        ApplicationDbContext _dbContext,
        CreateaccountDto createaccount
    )
    {
        Organisation? organisation = await _dbContext.Organisations.FirstOrDefaultAsync(
            (organisation) => organisation.EmailAddress == createaccount.EmailAddress
        );

        if (organisation is not null)
        {
            return true;
        }

        return false;
    }
}
