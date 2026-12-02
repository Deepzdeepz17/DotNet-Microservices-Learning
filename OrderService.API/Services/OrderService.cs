
using OrderService.API.DTOs;
using OrderService.API.Models;

namespace OrderService.API.Services;

public class OrderService : IOrderService
{
    private readonly object _lock = new();

    private readonly List<Order> _orders = [];

    private int _nextId = 1;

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

    public OrderResponse Create(CreateOrderRequest request)
    {
        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextId++,
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                UnitPrice = request.UnitPrice,
                Quantity = request.Quantity,
                TotalAmount = request.UnitPrice * request.Quantity,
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
