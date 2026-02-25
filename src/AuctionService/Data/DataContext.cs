using AuctionService.Entites;
using MassTransit;
using Microsoft.EntityFrameworkCore;
namespace AuctionService.Data
{
    public class DataContext:DbContext
    {
        public DataContext(DbContextOptions option):base(option)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.AddInboxStateEntity();
            modelBuilder.AddOutboxMessageEntity();
            modelBuilder.AddOutboxStateEntity();
        }
        public DbSet<Auction> Auctions { get; set; }
    }
}