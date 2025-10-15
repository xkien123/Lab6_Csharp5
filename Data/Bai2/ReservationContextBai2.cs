using Microsoft.EntityFrameworkCore;
using Lab6.Models.Bai2;

namespace Lab6.Data.Bai2
{
    public class ReservationContextBai2 : DbContext
    {
        public ReservationContextBai2(DbContextOptions<ReservationContextBai2> options)
            : base(options)
        {
        }

        public DbSet<ReservationBai2> ReservationsBai2 { get; set; }
    }
}
