namespace Shared.DTOs
{
    public class CreateProductDto { public string Name {get;set;} = null!; public string? Description {get;set;} public decimal Price {get;set;} public int Quantity {get;set;} }
    public class ProductDto { public Guid Id {get;set;} public string Name {get;set;} = null!; public string? Description {get;set;} public decimal Price {get;set;} public int Quantity {get;set;} }

    public class CreateOrderDto { public Guid CustomerId {get;set;} public List<CreateOrderItemDto> Items {get;set;} = new(); }
    public class CreateOrderItemDto { public Guid ProductId {get;set;} public int Quantity {get;set;} public decimal UnitPrice {get;set;} }
}
