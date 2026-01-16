using System;
using System.Threading.Tasks;

namespace DevTrackr.Domain.Entities
{
	public class TaskItem
	{
		public Guid Id { get; set; }

		public string Title { get; set; } = default!;
		public string? Description { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public DateTime? DueDate { get; set; }

		public TaskStatus Status { get; set; } = TaskStatus.Todo;

		// Relación con Project
		public Guid ProjectId { get; set; }
		public Project Project { get; set; } = default!;
	}
}
