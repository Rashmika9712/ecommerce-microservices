namespace BuildingBlocks.Messaging
{
    public record ProductCreated(Guid ProductId, string Sku, string Name);
    public record OrderLine(Guid ProductId, int Quantity);
    public record OrderCreated(Guid OrderId, List<OrderLine> Lines);
    public record StockReserved(Guid OrderId);
    public record StockReservationFailed(Guid OrderId, string Reason);
}
