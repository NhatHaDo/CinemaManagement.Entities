using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaManagement.Entities.Models
{
    [Table("Showtimes")]
    public class Showtime
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShowtimeID { get; set; }

        [Required]
        public int MovieID { get; set; }

        [Required]
        public int RoomID { get; set; }

        [Required]
        public DateTime ShowDate { get; set; }

        [Required]
        public TimeSpan ShowTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Available";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("MovieID")]
        public virtual Movie Movie { get; set; } = null!;

        [ForeignKey("RoomID")]
        public virtual Room Room { get; set; } = null!;

        public virtual ICollection<Ticket> Tickets { get; set; } = new HashSet<Ticket>();
    }
}