using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Administrador_de.Models;

namespace Administrador_de.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllAsync(string? search, TaskPriority? prioridad, Administrador_de.Models.TaskStatus? estado, string? orderBy);
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task<TaskItem> AddAsync(TaskItem item);
        Task<TaskItem?> UpdateAsync(Guid id, TaskItem item);
        Task<bool> DeleteAsync(Guid id);
    }
}
