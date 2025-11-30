namespace Shared.Messages
{
    public record OrderCreatedEvent(Guid OrderId, Guid CustomerId, DateTime CreatedAt, IEnumerable<OrderCreatedItem> Items);
    public record OrderCreatedItem(Guid ProductId, int Quantity, decimal UnitPrice);
}
