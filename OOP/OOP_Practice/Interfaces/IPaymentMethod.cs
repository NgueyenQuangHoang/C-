using OOP_Practice.Models;

namespace OOP_Practice.Interfaces;

// Interface định nghĩa phương thức thanh toán
// Mọi hình thức thanh toán (COD, chuyển khoản...) đều phải implement interface này
//
// Đây là ví dụ về ABSTRACTION (trừu tượng) trong OOP:
// - Ta chỉ định nghĩa "cần làm gì" (Pay), không định nghĩa "làm như thế nào"
// - Mỗi class implement sẽ tự quyết định cách thanh toán
//
// Đây cũng là nền tảng cho POLYMORPHISM (đa hình):
// - Có thể gọi Pay() mà không cần biết đang dùng COD hay chuyển khoản
//
// Phương thức cần có:
//   Pay(decimal amount) -> trả về bool (true = thành công, false = thất bại)

public interface IPaymentMethod
{
    // TODO: Khai báo phương thức Pay ở đây
    bool Pay(decimal amount);
}
