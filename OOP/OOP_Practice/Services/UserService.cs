using OOP_Practice.Models;
using OOP_Practice.Enums;
using OOP_Practice.Interfaces;

namespace OOP_Practice.Services;

// Service quản lý người dùng
// Chứa logic nghiệp vụ liên quan đến User (tách khỏi Model để code sạch hơn)
//
// Thuộc tính:
//   Users (List<User>) - private, danh sách tất cả người dùng
//
// Phương thức:
//   AddCustomer(string id, string name, string email)  - Thêm khách hàng mới
//   AddSeller(string id, string name, string email)    - Thêm người bán mới
//   GetAllUsers()                                      - Hiển thị danh sách người dùng
//   FindCustomerById(string id) -> Customer?           - Tìm khách hàng theo mã
//   FindSellerById(string id) -> Seller?               - Tìm người bán theo mã

public class UserService
{
    // TODO: private List<User>
    private List<User> users = new();
    public List<User> Users
    {
        get { return users; }
        set { users = value; }
    }
    // TODO: Các phương thức trên
    public void AddCustomer(string id, string name, string email, string password)
    {
        Customer customer = new Customer(id, name, email, password);
        users.Add(customer);
    }
    // TODO: AddSeller
    public void AddSeller(string id, string name, string email, string password)
    {
        Seller seller = new Seller(id, name, email, password);
        users.Add(seller);
    }

    public List<User> GetAllUsers()
    {
        return users;
    }

    public Customer? FindCustomerById(string id)
    {
        return users.OfType<Customer>().FirstOrDefault(c => c.Id == id);
    }

    public Seller? FindSellerById(string id)
    {
        return users.OfType<Seller>().FirstOrDefault(s => s.Id == id);
    }

}
