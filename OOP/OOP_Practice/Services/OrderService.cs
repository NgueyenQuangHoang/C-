using OOP_Practice.Enums;
using OOP_Practice.Interfaces;
using OOP_Practice.Models;

namespace OOP_Practice.Services;

// Service quản lý đơn hàng và thanh toán
//
// Thuộc tính:
//   Orders (List<Order>) - private, danh sách tất cả đơn hàng
//
// Phương thức:
//   CreateOrder(Customer customer) -> Order?
//     - Validate: giỏ hàng không rỗng
//     - Tạo Order từ giỏ hàng của customer
//     - Trừ tồn kho của từng sản phẩm
//     - Xóa giỏ hàng sau khi tạo đơn
//     - Trả về Order vừa tạo
//
//   ProcessPayment(Order order, IPaymentMethod paymentMethod) -> bool
//     - Validate: đơn hàng chưa bị hủy
//     - Gọi paymentMethod.Pay(order.TotalAmount)
//     - Đây là ví dụ POLYMORPHISM: cùng gọi Pay() nhưng mỗi loại thanh toán xử lý khác
//     - Trả về kết quả thanh toán
//
//   UpdateOrderStatus(string orderId, OrderStatus status) - Cập nhật trạng thái
//   GetOrdersByCustomer(string customerId) -> List<Order> - Lấy đơn hàng của khách
//   ShowAllOrders()                                       - Hiển thị tất cả đơn hàng

public class OrderService
{
    // TODO: private List<Order>
    private List<Order> orders = new();
    public List<Order> Orders
    {
        get { return orders; }
        set { orders = value; }
    }

    // Tạo đơn hàng từ giỏ hàng của customer
    public Order? CreateOrder(Customer customer)
    {
        if (customer.Cart.Items.Count == 0)
        {
            Console.WriteLine("Cart is empty. Cannot create order.");
            return null;
        }

        Order order = new Order();
        order.OrderId = "ORD-" + Guid.NewGuid().ToString().Substring(0, 8);
        order.Customer = customer;
        order.Items = new List<CartItem>(customer.Cart.GetItems());
        order.TotalAmount = customer.Cart.GetTotal();

        // Trừ tồn kho
        foreach (var item in order.Items)
        {
            item.Product.UpdateStock(-item.Quantity);
        }

        // Xóa giỏ hàng sau khi tạo đơn
        customer.Cart.Clear();

        orders.Add(order);
        Console.WriteLine($"Order {order.OrderId} created successfully.");
        return order;
    }

    // Thanh toán đơn hàng - POLYMORPHISM: cùng gọi Pay() nhưng mỗi loại xử lý khác
    public bool ProcessPayment(Order order, IPaymentMethod paymentMethod)
    {
        if (order.Status == OrderStatus.Cancelled)
        {
            Console.WriteLine("Cannot process payment for a cancelled order.");
            return false;
        }

        bool result = paymentMethod.Pay(order.TotalAmount);
        if (result)
        {
            order.UpdateStatus(OrderStatus.Confirmed);
        }
        return result;
    }

    // Cập nhật trạng thái đơn hàng
    public void UpdateOrderStatus(string orderId, OrderStatus status)
    {
        var order = orders.Find(o => o.OrderId == orderId);
        if (order != null)
        {
            order.UpdateStatus(status);
        }
        else
        {
            Console.WriteLine($"Order {orderId} not found.");
        }
    }

    // Lấy danh sách đơn hàng theo khách hàng
    public List<Order> GetOrdersByCustomer(string customerId)
    {
        return orders.FindAll(o => o.Customer.Id == customerId);
    }

    // Hiển thị tất cả đơn hàng
    public void ShowAllOrders()
    {
        foreach (var order in orders)
        {
            order.ShowOrderInfo();
        }
    }
}
