using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// Đơn hàng - được tạo từ giỏ hàng
//
// Thuộc tính:
//   OrderId     (string)          - Mã đơn hàng
//   Customer    (Customer)        - Khách hàng đặt hàng
//   Items       (List<CartItem>)  - Danh sách sản phẩm đã mua
//   TotalAmount (decimal)         - Tổng tiền
//   Status      (OrderStatus)     - Trạng thái đơn hàng (dùng enum)
//   OrderDate   (DateTime)        - Ngày đặt hàng
//
// Phương thức:
//   UpdateStatus(OrderStatus newStatus) - Cập nhật trạng thái
//     + Validate: không cho cập nhật nếu đã Cancelled
//   ShowOrderInfo()                     - Hiển thị thông tin đơn hàng

public class Order
{
    // TODO: Thuộc tính
    private string orderId = string.Empty;
    private Customer customer = null!;
    private List<CartItem> items = new List<CartItem>();
    private decimal totalAmount;
    private OrderStatus status;
    private DateTime orderDate;
    public string OrderId
    {
        get { return orderId; }
        set { orderId = value; }
    }
    public Customer Customer
    {
        get { return customer; }
        set { customer = value; }
    }
    public List<CartItem> Items
    {
        get { return items; }
        set { items = value; }
    }
    public decimal TotalAmount
    {
        get { return totalAmount; }
        set { totalAmount = value; }
    }
    public OrderStatus Status
    {
        get { return status; }
        set { status = value; }
    }
    public DateTime OrderDate
    {
        get { return orderDate; }
        set { orderDate = value; }
    }
    // TODO: Constructor - khởi tạo Status = Pending, OrderDate = DateTime.Now
    public Order()
    {
        Status = OrderStatus.Pending;
        OrderDate = DateTime.Now;
    }
    // TODO: UpdateStatus()
    public void UpdateStatus(OrderStatus newStatus)
    {
        if (Status == OrderStatus.Cancelled)
        {
            Console.WriteLine("Cannot update status of a cancelled order.");
            return;
        }
        Status = newStatus;
    }
    // TODO: ShowOrderInfo()
    public void ShowOrderInfo()
    {
        Console.WriteLine($"Order ID: {orderId}, Customer: {customer.Name}, Total Amount: {totalAmount}, Status: {status}, Order Date: {orderDate}");
        Console.WriteLine("Items:");
        foreach (var item in items)
        {
            Console.WriteLine($"Product: {item.Product.ProductName}, Quantity: {item.Quantity}, Subtotal: {item.GetSubTotal()}");
        }
    }
}
