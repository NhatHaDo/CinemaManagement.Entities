using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaManagement.Entities.Models
{

    [Table("TicketDetails")]
    public class TicketDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketDetailID { get; set; }

        [Required]
        public int TicketID { get; set; }

        [Required]
        public int SeatID { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [ForeignKey("TicketID")]
        public virtual Ticket Ticket { get; set; } = null!;

        [ForeignKey("SeatID")]
        public virtual Seat Seat { get; set; } = null!;
        [MaxLength(10)]
        public string SeatNumber { get; set; } = string.Empty;
    }

}