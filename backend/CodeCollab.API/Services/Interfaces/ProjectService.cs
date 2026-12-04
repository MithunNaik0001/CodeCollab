using System.Collections.Concurrent;
using System.Threading;
using CodeCollab.Api.DTOs.Projects;
using CodeCollab.Api.Services.Interfaces;

namespace CodeCollab.Api.Services;

public class ProjectService : IProjectService
{
    private readonly ConcurrentDictionary<int, ProjectResponseDto> _projects = new();

    private int _nextId = 2;

    public ProjectService()
    {
        _projects.TryAdd(1, new ProjectResponseDto
        {
            Id = 1,
            Name = "CodeCollab",
            Description = "Real-time collaboration platform"
        });

        _projects.TryAdd(2, new ProjectResponseDto
        {
            Id = 2,
            Name = "AI Interview Coach",
            Description = "AI-powered interview preparation"
        });
    }

    public List<ProjectResponseDto> GetAllProjects()
    {
        return _projects.Values
            .OrderBy(p => p.Id)
            .ToList();
    }

    public ProjectResponseDto? GetProjectById(int id)
    {
        _projects.TryGetValue(id, out var project);

        return project;
    }

    public ProjectResponseDto CreateProject(CreateProjectRequest request)
    {
        int newId = Interlocked.Increment(ref _nextId);

        var project = new ProjectResponseDto
        {
            Id = newId,
            Name = request.Name,
            Description = request.Description
        };

        _projects.TryAdd(newId, project);

        return project;
    }
}