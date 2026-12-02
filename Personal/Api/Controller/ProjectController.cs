namespace Personal.Api.Controller;

using Microsoft.AspNetCore.Mvc;
using Personal.Api.Dtos;
using Personal.Application.Service.Interface;
using Personal.Domain.Entity;

[ApiController]
public class ProjectsController(
    IAdminHelperService adminHelper,
    IProjectService projectService
) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> AddProject(
        [FromBody] AdminRequest<AddProjectDto> request,
        CancellationToken ct)
    {
        if (!adminHelper.IsAdmin(request.Key))
            return Unauthorized();

        if(request.Data == null) 
            return BadRequest("No data supplied with add project request.");

        await projectService.AddProject(request.Data, ct);

        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveProject(
        [FromQuery] string projectName,
        [FromQuery] string key,
        CancellationToken ct)
    {
        if (!adminHelper.IsAdmin(key))
            return Unauthorized();

        await projectService.RemoveProject(projectName, ct);

        return NoContent();
    }

    [HttpPatch]
    public async Task<IActionResult> EditProject(
        [FromBody] AdminRequest<EditProjectDto> editProjectDto,
        CancellationToken ct)
    {
        if (!adminHelper.IsAdmin(editProjectDto.Key))
            return Unauthorized();

        if(editProjectDto.Data == null)
            return BadRequest("No data supplied with edit request.");

        await projectService.EditProject(editProjectDto.Data, ct);

        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<PagedData<Skill>>> GetProjects(
        [FromQuery] string search = "",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string sortField = "Name",
        [FromQuery] bool asc = true,
        CancellationToken ct = default)
    {
        var result = await projectService.GetProjects(
            search, page, pageSize, sortField, asc, ct);

        return Ok(result);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> SyncPublicGitProjects(
        [FromBody] AdminRequest<object> request,
        CancellationToken ct)
    {
        if (!adminHelper.IsAdmin(request.Key))
            return Unauthorized();

        await projectService.SyncPublicGitProjects();
        return NoContent();
    }
    
}