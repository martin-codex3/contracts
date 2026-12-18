namespace backend.Models.OrganisationMembers;

public class OrganisationMember
{
    public Guid Id { get; set; }
    public Guid ApplicationUserId { get; set; }
    public Guid OrganisationId { get; set; }

}