using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// LỚP CHA - Đại diện cho người dùng trong hệ thống
//
// Đây là ví dụ về ENCAPSULATION (đóng gói):
// - Thuộc tính để private/protected, truy cập qua property
//
// Đây cũng là lớp cha cho INHERITANCE (kế thừa):
// - Customer, Seller, Admin sẽ kế thừa từ User
//
// Thuộc tính:
//   Id    (string)  - Mã người dùng
//   Name  (string)  - Tên người dùng
//   Email (string)  - Email
//
// Phương thức:
//   DisplayInfo() - Hiển thị thông tin người dùng (nên dùng virtual để lớp con override)

public class User
{
    // TODO: Khai báo thuộc tính private + property
    private string id;
    private string name;
    private string email;
    private string password;
    private Role role;
    public string Id
    {
        get { return id; }
        set { id = value; }
    }
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public string Email
    {
        get { return email; }
        set { email = value; }
    }
    public string Password
    {
        get { return password; }
        set { password = value; }
    }
    public Role Role
    {
        get { return role; }
        protected set { role = value; }
    }
    // TODO: Constructor
    public User(string id, string name, string email, string password)
    {
        this.id = id;
        this.name = name;
        this.email = email;
        this.password = password;
    }
    // TODO: Phương thức DisplayInfo() - đánh dấu virtual để lớp con có thể override
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ID: {id}, Name: {name}, Email: {email}, Role: {role}");
    }

}
