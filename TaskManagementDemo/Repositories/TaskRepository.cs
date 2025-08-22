using Microsoft.EntityFrameworkCore;
using TaskManagementDemo.Data;
using TaskManagementDemo.Models;

namespace TaskManagementDemo.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<TaskModel>> GetAllAsync() =>
            await _context.Tasks.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

        public async Task<TaskModel?> GetByIdAsync(int id) =>
            await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<TaskModel> AddAsync(TaskModel task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task UpdateAsync(TaskModel task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TaskModel task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
