using backend.Models.OrganisationMembers;
using backend.Models.Organisations;
using Microsoft.AspNetCore.Identity;

namespace backend.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? JobTitle { get; set; }
    public string? ProfileImageName { get; set; }
    public string? ProfileImagePath { get; set; }
    public string? ProfileDescription { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public ICollection<Organisation>? Organisations { get; set; }
    public ICollection<OrganisationMember>? OrganisationMembers { get; set; } = [];
}
