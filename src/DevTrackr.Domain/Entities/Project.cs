using System;
using System.Collections.Generic;

namespace DevTrackr.Domain.Entities
{
	public class Project
	{
		public Guid Id { get; set; }

		public string Name { get; set; } = default!;
		public string? Description { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public DateTime? Deadline { get; set; }

		// Relación 1:N con TaskItem
		public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
	}
}
