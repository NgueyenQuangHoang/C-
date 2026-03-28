using OOP_Practice.Interfaces;

namespace OOP_Practice.Models;

// Thanh toán khi nhận hàng (Cash On Delivery)
//
// POLYMORPHISM: implement IPaymentMethod
// Khi gọi Pay(amount):
//   - In ra "Thanh toán COD: {amount} VND - Thanh toán khi nhận hàng"
//   - Luôn trả về true (vì trả tiền khi nhận)

public class CODPayment : IPaymentMethod
{
    // TODO: Implement Pay()
    public bool Pay(decimal amount)
    {
        Console.WriteLine($"Thanh toán COD: {amount} VND - Thanh toán khi nhận hàng");
        return true;
    }
}
