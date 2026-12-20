using backend.Models.ApplicationRoles;
using backend.Models.Organisations;

namespace backend.Models.OrganisationMembers;

public class OrganisationMember
{
    public Guid Id { get; set; }
    public string? ApplicationUserId { get; set; }
    public Guid OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }

    // additional fields
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}
