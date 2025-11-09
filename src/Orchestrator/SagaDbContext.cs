using Microsoft.EntityFrameworkCore;

namespace Orchestrator
{
    public class SagaDbContext(DbContextOptions<SagaDbContext> o) : DbContext(o)
    {
        public DbSet<OrderSagaState> OrderSagas => Set<OrderSagaState>();
        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.ApplyConfiguration(new OrderSagaMap());
    }
}
