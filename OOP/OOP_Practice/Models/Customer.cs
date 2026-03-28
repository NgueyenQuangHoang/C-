namespace OOP_Practice.Models;

// Lớp Khách hàng - kế thừa từ User
//
// INHERITANCE: Customer : User -> thừa hưởng Id, Name, Email từ User
// POLYMORPHISM: override DisplayInfo() để hiển thị thêm thông tin giỏ hàng
//
// Thuộc tính riêng:
//   Cart (Cart) - Giỏ hàng của khách (mỗi khách có 1 giỏ hàng)
//
// Phương thức:
//   override DisplayInfo() - Hiển thị info khách hàng + số sản phẩm trong giỏ

public class Customer : User
{
    // TODO: Thuộc tính Cart
    private Cart cart = new Cart();
    public Cart Cart
    {
        get { return cart; }
        set { cart = value; }
    }
    // TODO: Constructor (gọi base constructor của User bằng : base(...))
    public Customer(string id, string name, string email, string password) : base(id, name, email, password)
    {
        Role = Enums.Role.Customer;
    }
    // TODO: Override DisplayInfo()
    public override void DisplayInfo()
    {
        Console.WriteLine($"[Customer] ID: {Id}, Name: {Name}, Email: {Email}, Number of Items in Cart: {cart.Items.Count}");
    }
}
