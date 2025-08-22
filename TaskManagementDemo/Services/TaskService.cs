using TaskManagementDemo.DTOs;
using TaskManagementDemo.Models;
using TaskManagementDemo.Repositories;

namespace TaskManagementDemo.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        public TaskService(ITaskRepository repository) => _repository = repository;

        public async Task<IEnumerable<TaskDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return items.Select(MapToDto);
        }

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item is null ? null : MapToDto(item);
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
        {
            var task = new TaskModel
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                IsCompleted = false
            };
            var created = await _repository.AddAsync(task);
            return MapToDto(created);
        }

        public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null) return false;

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.DueDate = dto.DueDate;
            existing.IsCompleted = dto.IsCompleted;

            await _repository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null) return false;

            await _repository.DeleteAsync(existing);
            return true;
        }

        private static TaskDto MapToDto(TaskModel t) => new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            DueDate = t.DueDate,
            IsCompleted = t.IsCompleted
        };
    }
}
