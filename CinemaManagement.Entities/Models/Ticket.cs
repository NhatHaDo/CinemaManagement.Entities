using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaManagement.Entities.Models
{
    [Table("Tickets")]
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketID { get; set; }

        [Required]
        public int ShowtimeID { get; set; }

        [MaxLength(100)]
        public string? CustomerName { get; set; }

        [MaxLength(15)]
        public string? PhoneNumber { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? CustomerPhone { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalAmount { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        public int? UserID { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Paid";

        [ForeignKey("ShowtimeID")]
        public virtual Showtime Showtime { get; set; } = null!;

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }

        public virtual ICollection<TicketDetail> TicketDetails { get; set; } = new HashSet<TicketDetail>();
    }
}