using Administrador_de.Models;
using System.Text.Json;

namespace Administrador_de.Services
{
    public class TaskService : ITaskService
    {
        private readonly string _filePath = "tasks.json";
        private readonly object _lock = new();

        private async Task<List<TaskItem>> LoadAsync()
        {
            if (!File.Exists(_filePath))
                return new List<TaskItem>();
            using var stream = File.OpenRead(_filePath);
            var items = await JsonSerializer.DeserializeAsync<List<TaskItem>>(stream);
            return items ?? new List<TaskItem>();
        }

        private async Task SaveAsync(List<TaskItem> items)
        {
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, items, new JsonSerializerOptions { WriteIndented = true });
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync(string? search, TaskPriority? prioridad, Administrador_de.Models.TaskStatus? estado, string? orderBy)
        {
            var items = await LoadAsync();
            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(t => t.Titulo.Contains(search, StringComparison.OrdinalIgnoreCase) || t.Descripcion.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            if (prioridad.HasValue)
                items = items.Where(t => t.Prioridad == prioridad.Value).ToList();
            if (estado.HasValue)
                items = items.Where(t => t.Estado == estado.Value).ToList();
            items = orderBy switch
            {
                "fecha" => items.OrderBy(t => t.FechaCreacion).ToList(),
                "fecha_desc" => items.OrderByDescending(t => t.FechaCreacion).ToList(),
                _ => items
            };
            return items;
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            var items = await LoadAsync();
            return items.FirstOrDefault(t => t.Id == id);
        }

        public async Task<TaskItem> AddAsync(TaskItem item)
        {
            lock (_lock)
            {
                item.Id = Guid.NewGuid();
                item.FechaCreacion = DateTime.UtcNow;
                var items = LoadAsync().Result;
                items.Add(item);
                SaveAsync(items).Wait();
                return item;
            }
        }

        public async Task<TaskItem?> UpdateAsync(Guid id, TaskItem item)
        {
            lock (_lock)
            {
                var items = LoadAsync().Result;
                var existing = items.FirstOrDefault(t => t.Id == id);
                if (existing == null) return null;
                existing.Titulo = item.Titulo;
                existing.Descripcion = item.Descripcion;
                existing.Prioridad = item.Prioridad;
                existing.Estado = item.Estado;
                existing.FechaLimite = item.FechaLimite;
                SaveAsync(items).Wait();
                return existing;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            lock (_lock)
            {
                var items = LoadAsync().Result;
                var removed = items.RemoveAll(t => t.Id == id) > 0;
                if (removed) SaveAsync(items).Wait();
                return removed;
            }
        }
    }
}
