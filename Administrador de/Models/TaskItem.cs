using System;
using System.ComponentModel.DataAnnotations;

namespace Administrador_de.Models
{
    public enum TaskPriority
    {
        Baja,
        Media,
        Alta
    }

    public enum TaskStatus
    {
        Pendiente,
        EnProgreso,
        Completada
    }

    public class TaskItem : IValidatableObject
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public TaskPriority Prioridad { get; set; }

        [Required]
        public TaskStatus Estado { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaLimite { get; set; }

        // Validación personalizada: FechaLimite >= FechaCreacion
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaLimite.HasValue && FechaLimite.Value < FechaCreacion)
            {
                yield return new ValidationResult(
                    "La fecha límite no puede ser anterior a la fecha de creación.",
                    new[] { nameof(FechaLimite) });
            }
        }
    }
}
