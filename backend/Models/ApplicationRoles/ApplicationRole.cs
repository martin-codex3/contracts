using backend.Models.RoleScopes;
using Microsoft.AspNetCore.Identity;

namespace backend.Models.ApplicationRoles;

public class ApplicationRole : IdentityRole
{
    public string? Code { get; set; }
    public RoleScope RoleScope { get; set; }
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedDate { get; set; }
}
