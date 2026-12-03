
using OrderService.API.Clients;
using OrderService.API.DTOs;
using OrderService.API.Models;

namespace OrderService.API.Services;

public class OrderService : IOrderService
{
    private readonly object _lock = new();

    private readonly List<Order> _orders = [];

    private readonly ProductServiceClient _productServiceClient;

    private int _nextId = 1;

    public OrderService(ProductServiceClient productServiceClient)
    {
        _productServiceClient = productServiceClient;
    }

    public IReadOnlyCollection<OrderResponse> GetAll()
    {
        lock (_lock)
        {
            return _orders.Select(MapToResponse).ToList();
        }
    }

    public OrderResponse? GetById(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(order => order.Id == id);

            return order is null ? null : MapToResponse(order);
        }
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        // Step 1: Get product details from ProductService
        var product = await _productServiceClient.GetProductByIdAsync(request.ProductId);

        // Step 2: Check whether product exists
        if (product is null)
        {
            throw new KeyNotFoundException(
                $"Product with ID {request.ProductId} was not found.");
        }

        // Step 3: Check whether product is active
        if (!product.IsActive)
        {
            throw new InvalidOperationException(
                $"Product '{product.Name}' is currently inactive.");
        }

        // Step 4: Create order using trusted product details
        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextId++,
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = request.Quantity,
                TotalAmount = product.Price * request.Quantity,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            _orders.Add(order);

            return MapToResponse(order);
        }
    }

    public bool UpdateStatus(int id, UpdateOrderStatusRequest request)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(order => order.Id == id);

            if (order is null)
            {
                return false;
            }

            order.Status = request.Status;

            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(order => order.Id == id);

            return order is not null && _orders.Remove(order);
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            ProductId = order.ProductId,
            ProductName = order.ProductName,
            UnitPrice = order.UnitPrice,
            Quantity = order.Quantity,
            TotalAmount = order.TotalAmount,
            OrderDate = order.OrderDate,
            Status = order.Status
        };
    }
}
