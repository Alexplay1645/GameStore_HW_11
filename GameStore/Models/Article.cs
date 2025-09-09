using System;
using System.ComponentModel.DataAnnotations;

namespace GameStore.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime PublishedAt { get; set; } = DateTime.Now;
    }
}
