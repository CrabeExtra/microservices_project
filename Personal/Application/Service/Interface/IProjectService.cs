using Personal.Api.Dtos;
using Personal.Domain.Entity;

namespace Personal.Application.Service.Interface;

public interface IProjectService
{
    Task AddProject(AddProjectDto newProject, CancellationToken ct = default);
    Task RemoveProject(string projectName, CancellationToken ct = default); // possible collision with regards to where project name is same as another project's gitname. This won't occur as I am the only developer >:).
    Task EditProject(EditProjectDto project, CancellationToken ct = default);
    Task<PagedData<Project>> GetProjects(string search, int page, int pageSize, string sortField, bool asc, CancellationToken ct = default); // should probably use a response DTO for only required fields for best practice.

    Task SyncPublicGitProjects();
}