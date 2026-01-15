using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaManagement.Entities.Models
{
    [Table("Movies")]
    public class Movie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovieID { get; set; }

        [Required]
        [MaxLength(200)]
        public string MovieName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Genre { get; set; }

        [MaxLength(100)]
        public string? Director { get; set; }

        [Required]
        [Range(1, 500)]
        public int Duration { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(255)]
        public string? PosterPath { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(100)]
        public string? Email { get; set; }

        public virtual ICollection<Showtime> Showtimes { get; set; } = new HashSet<Showtime>();
    }
}