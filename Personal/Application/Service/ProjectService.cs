using System.Text.Json;
using Personal.Api.Dtos;
using Personal.Application.Service.Interface;
using Personal.Database.Repository.Interface;
using Personal.Domain.Entity;

namespace Personal.Application.Service;

public class ProjectService(
    IProjectRepository projectRepository,
    IConfiguration configuration,
    IHttpClientFactory httpClientFactory
) : IProjectService
{
    public async Task AddProject(AddProjectDto newProject, CancellationToken ct = default) {
        await projectRepository.AddProject(new Project
        {
            GitName = newProject.GitName ?? "",
            Name = newProject.Name,
            Description = newProject.Description,
            ReadMe = newProject.ReadMe,
            ProjectType = newProject.ProjectType ?? ProjectType.Other,
        });
    }

    public async Task RemoveProject(string projectName, CancellationToken ct = default) {
        await projectRepository.RemoveProject(projectName, ct);
    } 

    public async Task EditProject(EditProjectDto project,CancellationToken ct = default) {
        await projectRepository.EditProject(new Project
        {
            GitName = project.GitName ?? "",
            Name = project.Name,
            Description = project.Description,
            ReadMe = project.ReadMe,
            ProjectType = project.ProjectType ?? ProjectType.Other,
        }, project.NewName, ct);
    }

    public async Task<PagedData<Project>> GetProjects(string search, int page, int pageSize, string sortField, bool asc, CancellationToken ct = default) {
        return await projectRepository.GetProjects(search, page, pageSize, sortField, asc, ct);
    }
    
    private class GitHubRepo
    {
        #pragma warning disable IDE1006 // just suppressing the lowercase vals in case it's required by git API.
        public string? name { get; set; }

        public string? description { get; set; }
        public string? default_branch { get; set; }
        #pragma warning restore IDE1006
    }

    public async Task SyncPublicGitProjects()
    {
        var gitUsername = configuration.GetValue<string>("GitUser") ?? throw new Exception("Git username not found in Appsettings.json");
        
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd("JudeBradbury.com");
        var nextUrl = $"https://api.github.com/users/{gitUsername}/repos?type=public&per_page=100";

        while (nextUrl != null)
        {
            var response = await client.GetAsync(nextUrl);
            response.EnsureSuccessStatusCode();

            var reposJson = await response.Content.ReadAsStringAsync();
            var repos = JsonSerializer.Deserialize<List<GitHubRepo>>(reposJson);

            if (repos != null)
            {
                foreach (var repo in repos)
                {
                    var branch = repo.default_branch ?? "main";
                    var readmeUrl = $"https://raw.githubusercontent.com/{gitUsername}/{repo.name}/{branch}/README.md";

                    string readmeContent = string.Empty;
                    try
                    {
                        readmeContent = await client.GetStringAsync(readmeUrl);
                    }
                    catch (HttpRequestException)
                    {
                        readmeContent = "";
                    }

                    await projectRepository.AddProject(new Project
                    {
                        GitName = repo.name ?? "",
                        Name = repo.name ?? "",
                        Description = repo.description ?? "",
                        ReadMe = readmeContent,
                        ProjectType = ProjectType.Other,
                    });
                }
            }

            // Extract the rel="next" URL from the Link header
            nextUrl = GetNextPageUrl(response);
        }
    }

    private string? GetNextPageUrl(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Link", out var linkValues))
            return null;

        var linkHeader = string.Join(",", linkValues);
        foreach (var part in linkHeader.Split(','))
        {
            if (part.Contains("rel=\"next\""))
            {
                var start = part.IndexOf('<') + 1;
                var end = part.IndexOf('>');
                return part.Substring(start, end - start);
            }
        }
        return null;
    }
}