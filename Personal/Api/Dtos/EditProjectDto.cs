namespace Personal.Api.Dtos;
using Personal.Domain.Entity;

public class EditProjectDto
{
    public string? NewName { get; set; }
    public string? GitName { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? ReadMe { get; set; }
    public ProjectType? ProjectType { get; set; }
}