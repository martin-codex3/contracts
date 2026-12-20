using backend.Models.OrganisationMembers;

namespace backend.Models.Organisations;

public class Organisation
{
    public Guid Id { get; set; }
    public required string OrganisationName { get; set; }
    public required string OrganisationType { get; set; }
    public required string Industry { get; set; }
    public required string EmailAddress { get; set; }
    public required string OrganisationPhoneNumber { get; set; }
    public string? Website { get; set; }
    public string? Country { get; set; }
    public required string Address { get; set; }
    public string? CompanyProfileImage { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdateDate { get; set; }
    public ICollection<ApplicationUser>? ApplicationUsers { get; set; }
    public ICollection<OrganisationMember>? OrganisationMembers { get; set; } = [];
}
