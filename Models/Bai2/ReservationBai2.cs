using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab6.Models.Bai2
{
    public class ReservationBai2
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [StringLength(250)]
        public string? Name { get; set; }
        
        [StringLength(250)]
        public string? StartLocation { get; set; }
        
        [StringLength(250)]
        public string? EndLocation { get; set; }
    }
}
