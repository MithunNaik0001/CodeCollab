using Microsoft.AspNetCore.Mvc;
using CodeCollab.Api.DTOs.Projects;
using CodeCollab.Api.Services.Interfaces;

namespace CodeCollab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public IActionResult GetProjects()
    {
        var projects = _projectService.GetAllProjects();

        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetProject(int id)
    {
        var project = _projectService.GetProjectById(id);

        if (project == null)
        {
            return NotFound(new
            {
                message = "Project not found"
            });
        }

        return Ok(project);
    }

    [HttpPost]
    public IActionResult CreateProject(CreateProjectRequest request)
    {
        var newProject = _projectService.CreateProject(request);

        return CreatedAtAction(
            nameof(GetProject),
            new { id = newProject.Id },
            newProject
        );
    }
}