using TaskManagementDemo.Models;

namespace TaskManagementDemo.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskModel>> GetAllAsync();
        Task<TaskModel?> GetByIdAsync(int id);
        Task<TaskModel> AddAsync(TaskModel task);
        Task UpdateAsync(TaskModel task);
        Task DeleteAsync(TaskModel task);
    }
}
