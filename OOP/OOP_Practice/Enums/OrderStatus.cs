namespace OOP_Practice.Enums;

// Enum chứa các trạng thái của đơn hàng
// Pending    -> Chờ xác nhận
// Confirmed  -> Đã xác nhận
// Shipping   -> Đang giao hàng
// Completed  -> Hoàn thành
// Cancelled  -> Đã hủy
//
// Cách dùng: OrderStatus status = OrderStatus.Pending;
public enum OrderStatus
{
    // TODO: Khai báo các giá trị enum ở đây
    Pending,
    Confirmed,
    Shipping,
    Completed,
    Cancelled
}
