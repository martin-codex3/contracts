using Microsoft.AspNetCore.Identity;

namespace backend.Models.ApplicationRoles;

public class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}
