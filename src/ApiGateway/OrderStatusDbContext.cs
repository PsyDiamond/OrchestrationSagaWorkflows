using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ApiGateway
{
    public class OrderStatusDbContext(DbContextOptions<OrderStatusDbContext> options)
    : DbContext(options)
    {
        public DbSet<OrderStatusReadModel> Orders => Set<OrderStatusReadModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Мапимся на таблицу, которую использует сага (OrderSagaState)
            modelBuilder.Entity<OrderStatusReadModel>(b =>
            {
                b.ToTable("order_saga");
                b.HasKey(x => x.CorrelationId);

                b.Property(x => x.OrderId).HasColumnName("OrderId");
                b.Property(x => x.CurrentState).HasColumnName("CurrentState");
                b.Property(x => x.CreatedAt).HasColumnName("CreatedAt");
                b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt");
            });
        }
    }
}
