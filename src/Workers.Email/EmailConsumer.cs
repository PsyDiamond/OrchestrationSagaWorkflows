using Contracts;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workers.Email
{
    internal class EmailConsumer(ILogger<EmailConsumer> log, ITopicProducer<IEmailSent> producer) : IConsumer<SendEmail>
    {
        public Task Consume(ConsumeContext<SendEmail> context)
        {
            return producer.Produce(new { context.Message.CorrelationId, context.Message.OrderId });
        }
    }
}
