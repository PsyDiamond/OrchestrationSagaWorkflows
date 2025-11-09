using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Orchestrator
{
    public class OrderSagaMap : IEntityTypeConfiguration<OrderSagaState>
    {
        public void Configure(EntityTypeBuilder<OrderSagaState> b)
        {
            b.ToTable("order_saga");
            b.HasKey(x => x.CorrelationId);
            b.Property(x => x.CurrentState);
            b.Property(x => x.OrderId);
            b.Property(x => x.Amount);
            b.Property(x => x.Currency);
            b.Property(x => x.InventoryReserved);
            b.Property(x => x.PaymentDone);
            b.Property(x => x.CreatedAt);
            b.Property(x => x.UpdatedAt);
        }
    }
}
