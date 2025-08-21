using System;
using System.ComponentModel.DataAnnotations;

namespace EventHub.Models
{
    public class EventModel
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Title { get; set; } = "";

        [Required]
        public DateTime Date { get; set; } = DateTime.Today.AddDays(7);

        [Required, StringLength(80)]
        public string Location { get; set; } = "";

        [StringLength(280)]
        public string? Description { get; set; }

        [Range(1, 10000)]
        public int Capacity { get; set; } = 100;
    }

    public class Registration
    {
        [Required, StringLength(60)]
        public string Name { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Range(1, 10)]
        public int Tickets { get; set; } = 1;
    }
}
