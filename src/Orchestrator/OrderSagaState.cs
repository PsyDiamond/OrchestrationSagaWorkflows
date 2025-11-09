using MassTransit;
using static Orchestrator.OrderStateMachine;

namespace Orchestrator
{
    public class OrderSagaState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }
        public string CurrentState { get; set; } = default!;
        public string OrderId { get; set; } = default!;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        // флаги для компенсаций
        public bool InventoryReserved { get; set; }
        public bool PaymentDone { get; set; }
        // Именно это свойство хранит ссылку на запланированное сообщение
        public Guid? StepTimeoutTokenId { get; set; }
    }
}
