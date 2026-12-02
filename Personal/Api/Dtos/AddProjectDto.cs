namespace Personal.Api.Dtos;
using Personal.Domain.Entity;

public class AddProjectDto
{
    public required string GitName { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? ReadMe { get; set; }
    public ProjectType? ProjectType { get; set; }
}