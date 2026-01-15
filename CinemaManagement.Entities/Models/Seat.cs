using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaManagement.Entities.Models
{
    [Table("Seats")]
    public class Seat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SeatID { get; set; }

        [Required]
        public int RoomID { get; set; }

        [Required]
        [MaxLength(5)]
        public string SeatRow { get; set; } = string.Empty;

        [Required]
        public int SeatNumber { get; set; } 

        [Required]
        [MaxLength(20)]
        public string SeatType { get; set; } = "Normal";

        public bool IsActive { get; set; } = true;

        [ForeignKey("RoomID")]
        public virtual Room Room { get; set; } = null!;

        public virtual ICollection<TicketDetail> TicketDetails { get; set; } = new HashSet<TicketDetail>();
    }
}