using OOP_Practice.Interfaces;

namespace OOP_Practice.Models;

// Thanh toán chuyển khoản ngân hàng
//
// POLYMORPHISM: implement IPaymentMethod
// Khi gọi Pay(amount):
//   - In ra "Chuyển khoản: {amount} VND"
//   - Mô phỏng: có thể random thành công/thất bại, hoặc luôn thành công
//   - Trả về true/false

public class BankTransferPayment : IPaymentMethod
{
    // TODO: Implement Pay()
    public bool Pay(decimal amount)
    {
        Console.WriteLine($"Chuyển khoản: {amount} VND");
        // Mô phỏng: luôn thành công
        return true;
    }
}
