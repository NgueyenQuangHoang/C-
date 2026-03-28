using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// Lớp Quản trị viên - kế thừa từ User
//
// INHERITANCE: Admin : User
// Admin có quyền quản lý toàn bộ hệ thống (xem tất cả user, sản phẩm, đơn hàng)
//
// Phương thức:
//   override DisplayInfo() - Hiển thị info admin

public class Admin : User
{
    // TODO: Constructor
    public Admin(string id, string name, string email, string password) : base(id, name, email, password)
    {
        Role = Enums.Role.Admin;
    }
    // TODO: Override DisplayInfo()
    public override void DisplayInfo()
    {
        Console.WriteLine($"[Admin] ID: {Id}, Name: {Name}, Email: {Email}");
    }
}
