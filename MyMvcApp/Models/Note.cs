using System;
using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        [Required]
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Required]
        public PriorityLevel Priority { get; set; } = PriorityLevel.Low;
    }
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }
}