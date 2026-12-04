using CodeCollab.Api.DTOs.Projects;

namespace CodeCollab.Api.Services.Interfaces;

public interface IProjectService
{
    List<ProjectResponseDto> GetAllProjects();

    ProjectResponseDto? GetProjectById(int id);

    ProjectResponseDto CreateProject(CreateProjectRequest request);
}