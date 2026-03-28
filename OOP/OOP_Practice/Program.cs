using OOP_Practice.Models;
using OOP_Practice.Services;
using OOP_Practice.Enums;
using OOP_Practice.Interfaces;

namespace OOP_Practice;

// FILE CHÍNH - Điểm vào của chương trình
// File này chỉ chứa menu và gọi các Service, KHÔNG chứa logic nghiệp vụ
//
// Luồng chương trình:
// 1. Khởi tạo các Service (UserService, ProductService, OrderService)
// 2. Tạo sẵn dữ liệu mẫu (Seller, Customer, Product)
// 3. Hiển thị menu chính, nhận lựa chọn từ người dùng
// 4. Gọi các phương thức tương ứng
//
// ===== MENU CHÍNH =====
// 1. Quản lý người dùng
//    1.1 Thêm khách hàng
//    1.2 Thêm người bán
//    1.3 Hiển thị danh sách người dùng
//
// 2. Quản lý sản phẩm
//    2.1 Thêm sản phẩm (chọn loại: Clothing/Phone/Food)
//    2.2 Xem danh sách sản phẩm
//    2.3 Tìm sản phẩm theo tên
//    2.4 Xóa sản phẩm
//    2.5 Cập nhật tồn kho
//
// 3. Giỏ hàng
//    3.1 Thêm sản phẩm vào giỏ
//    3.2 Xóa sản phẩm khỏi giỏ
//    3.3 Xem giỏ hàng
//
// 4. Đơn hàng & Thanh toán
//    4.1 Tạo đơn hàng
//    4.2 Xem đơn hàng
//    4.3 Thanh toán (chọn COD hoặc chuyển khoản)
//    4.4 Cập nhật trạng thái đơn hàng
//
// 0. Thoát

class Program
{
    static void Main(string[] args)
    {
        // Khởi tạo services
        UserService userService = new UserService();
        ProductService productService = new ProductService();
        OrderService orderService = new OrderService();

        // Tạo dữ liệu mẫu
        userService.AddSeller("S01", "Nguyen Van A", "seller_a@mail.com", "123456");
        userService.AddCustomer("C01", "Tran Van B", "customer_b@mail.com", "123456");

        Seller sampleSeller = userService.FindSellerById("S01")!;
        Customer sampleCustomer = userService.FindCustomerById("C01")!;

        PhoneProduct phone = new PhoneProduct("P01", "iPhone 15", 25000000m, 10, "S01", "Apple", 24);
        ClothingProduct shirt = new ClothingProduct("P02", "Ao Thun", 200000m, 50, "S01", "L", "White");
        FoodProduct cake = new FoodProduct("P03", "Banh Mi", 15000m, 100, "S01", DateTime.Now.AddDays(3));

        productService.AddProduct(phone);
        productService.AddProduct(shirt);
        productService.AddProduct(cake);

        sampleSeller.AddProduct(phone);
        sampleSeller.AddProduct(shirt);
        sampleSeller.AddProduct(cake);

        // Menu chính
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n===== MENU CHINH =====");
            Console.WriteLine("1. Quan ly nguoi dung");
            Console.WriteLine("2. Quan ly san pham");
            Console.WriteLine("3. Gio hang");
            Console.WriteLine("4. Don hang & Thanh toan");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    MenuUser(userService);
                    break;
                case "2":
                    MenuProduct(productService, userService);
                    break;
                case "3":
                    MenuCart(userService, productService);
                    break;
                case "4":
                    MenuOrder(orderService, userService);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Tam biet!");
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le.");
                    break;
            }
        }
    }

    // ===== 1. QUAN LY NGUOI DUNG =====
    static void MenuUser(UserService userService)
    {
        Console.WriteLine("\n--- Quan ly nguoi dung ---");
        Console.WriteLine("1. Them khach hang");
        Console.WriteLine("2. Them nguoi ban");
        Console.WriteLine("3. Hien thi danh sach nguoi dung");
        Console.Write("Chon: ");
        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("ID: "); string cId = Console.ReadLine() ?? "";
                Console.Write("Ten: "); string cName = Console.ReadLine() ?? "";
                Console.Write("Email: "); string cEmail = Console.ReadLine() ?? "";
                Console.Write("Password: "); string cPass = Console.ReadLine() ?? "";
                userService.AddCustomer(cId, cName, cEmail, cPass);
                Console.WriteLine("Da them khach hang.");
                break;
            case "2":
                Console.Write("ID: "); string sId = Console.ReadLine() ?? "";
                Console.Write("Ten: "); string sName = Console.ReadLine() ?? "";
                Console.Write("Email: "); string sEmail = Console.ReadLine() ?? "";
                Console.Write("Password: "); string sPass = Console.ReadLine() ?? "";
                userService.AddSeller(sId, sName, sEmail, sPass);
                Console.WriteLine("Da them nguoi ban.");
                break;
            case "3":
                foreach (var user in userService.GetAllUsers())
                {
                    user.DisplayInfo();
                }
                break;
        }
    }

    // ===== 2. QUAN LY SAN PHAM =====
    static void MenuProduct(ProductService productService, UserService userService)
    {
        Console.WriteLine("\n--- Quan ly san pham ---");
        Console.WriteLine("1. Them san pham");
        Console.WriteLine("2. Xem danh sach san pham");
        Console.WriteLine("3. Tim san pham theo ten");
        Console.WriteLine("4. Xoa san pham");
        Console.WriteLine("5. Cap nhat ton kho");
        Console.Write("Chon: ");
        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("Loai (1-Phone, 2-Clothing, 3-Food): ");
                string type = Console.ReadLine() ?? "";
                Console.Write("Product ID: "); string pId = Console.ReadLine() ?? "";
                Console.Write("Ten: "); string pName = Console.ReadLine() ?? "";
                Console.Write("Gia: "); decimal price = decimal.Parse(Console.ReadLine() ?? "0");
                Console.Write("Ton kho: "); int stock = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Seller ID: "); string sellerId = Console.ReadLine() ?? "";

                switch (type)
                {
                    case "1":
                        Console.Write("Brand: "); string brand = Console.ReadLine() ?? "";
                        Console.Write("Bao hanh (thang): "); int warranty = int.Parse(Console.ReadLine() ?? "0");
                        productService.AddProduct(new PhoneProduct(pId, pName, price, stock, sellerId, brand, warranty));
                        break;
                    case "2":
                        Console.Write("Size: "); string size = Console.ReadLine() ?? "";
                        Console.Write("Color: "); string color = Console.ReadLine() ?? "";
                        productService.AddProduct(new ClothingProduct(pId, pName, price, stock, sellerId, size, color));
                        break;
                    case "3":
                        Console.Write("Han su dung (dd/MM/yyyy): ");
                        DateTime expDate = DateTime.ParseExact(Console.ReadLine() ?? "", "dd/MM/yyyy", null);
                        productService.AddProduct(new FoodProduct(pId, pName, price, stock, sellerId, expDate));
                        break;
                }
                Console.WriteLine("Da them san pham.");
                break;
            case "2":
                foreach (var p in productService.GetAllProducts())
                {
                    p.DisplayInfo();
                }
                break;
            case "3":
                Console.Write("Nhap ten can tim: ");
                string keyword = Console.ReadLine() ?? "";
                var results = productService.FindByName(keyword);
                if (results.Count == 0)
                    Console.WriteLine("Khong tim thay.");
                else
                    foreach (var p in results) p.DisplayInfo();
                break;
            case "4":
                Console.Write("Nhap Product ID can xoa: ");
                string removeId = Console.ReadLine() ?? "";
                productService.RemoveProduct(removeId);
                Console.WriteLine("Da xoa.");
                break;
            case "5":
                Console.Write("Product ID: "); string upId = Console.ReadLine() ?? "";
                Console.Write("Ton kho moi: "); int newStock = int.Parse(Console.ReadLine() ?? "0");
                productService.UpdateStock(upId, newStock);
                Console.WriteLine("Da cap nhat ton kho.");
                break;
        }
    }

    // ===== 3. GIO HANG =====
    static void MenuCart(UserService userService, ProductService productService)
    {
        Console.WriteLine("\n--- Gio hang ---");
        Console.Write("Nhap Customer ID: ");
        string custId = Console.ReadLine() ?? "";
        Customer? customer = userService.FindCustomerById(custId);
        if (customer == null)
        {
            Console.WriteLine("Khong tim thay khach hang.");
            return;
        }

        Console.WriteLine("1. Them san pham vao gio");
        Console.WriteLine("2. Xoa san pham khoi gio");
        Console.WriteLine("3. Xem gio hang");
        Console.Write("Chon: ");
        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("Product ID: "); string pId = Console.ReadLine() ?? "";
                Product? product = productService.FindById(pId);
                if (product == null)
                {
                    Console.WriteLine("Khong tim thay san pham.");
                    return;
                }
                Console.Write("So luong: "); int qty = int.Parse(Console.ReadLine() ?? "0");
                customer.Cart.AddItem(product, qty);
                Console.WriteLine("Da them vao gio hang.");
                break;
            case "2":
                Console.Write("Product ID can xoa: "); string rmId = Console.ReadLine() ?? "";
                customer.Cart.RemoveItem(rmId);
                Console.WriteLine("Da xoa khoi gio hang.");
                break;
            case "3":
                customer.Cart.ShowCart();
                Console.WriteLine($"Tong tien: {customer.Cart.GetTotal()} VND");
                break;
        }
    }

    // ===== 4. DON HANG & THANH TOAN =====
    static void MenuOrder(OrderService orderService, UserService userService)
    {
        Console.WriteLine("\n--- Don hang & Thanh toan ---");
        Console.WriteLine("1. Tao don hang");
        Console.WriteLine("2. Xem don hang cua khach");
        Console.WriteLine("3. Thanh toan");
        Console.WriteLine("4. Cap nhat trang thai don hang");
        Console.Write("Chon: ");
        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("Customer ID: "); string cId = Console.ReadLine() ?? "";
                Customer? cust = userService.FindCustomerById(cId);
                if (cust == null)
                {
                    Console.WriteLine("Khong tim thay khach hang.");
                    return;
                }
                orderService.CreateOrder(cust);
                break;
            case "2":
                Console.Write("Customer ID: "); string viewId = Console.ReadLine() ?? "";
                var orders = orderService.GetOrdersByCustomer(viewId);
                if (orders.Count == 0)
                    Console.WriteLine("Khong co don hang.");
                else
                    foreach (var o in orders) o.ShowOrderInfo();
                break;
            case "3":
                Console.Write("Order ID: "); string oId = Console.ReadLine() ?? "";
                var order = orderService.Orders.Find(o => o.OrderId == oId);
                if (order == null)
                {
                    Console.WriteLine("Khong tim thay don hang.");
                    return;
                }
                Console.WriteLine("Phuong thuc thanh toan:");
                Console.WriteLine("1. COD");
                Console.WriteLine("2. Chuyen khoan");
                Console.Write("Chon: ");
                string payChoice = Console.ReadLine() ?? "";
                IPaymentMethod payment = payChoice == "2"
                    ? new BankTransferPayment()
                    : new CODPayment();
                bool success = orderService.ProcessPayment(order, payment);
                Console.WriteLine(success ? "Thanh toan thanh cong!" : "Thanh toan that bai.");
                break;
            case "4":
                Console.Write("Order ID: "); string upId = Console.ReadLine() ?? "";
                Console.WriteLine("Trang thai: 1-Confirmed, 2-Shipping, 3-Completed, 4-Cancelled");
                Console.Write("Chon: ");
                string stChoice = Console.ReadLine() ?? "";
                OrderStatus newStatus = stChoice switch
                {
                    "1" => OrderStatus.Confirmed,
                    "2" => OrderStatus.Shipping,
                    "3" => OrderStatus.Completed,
                    "4" => OrderStatus.Cancelled,
                    _ => OrderStatus.Pending
                };
                orderService.UpdateOrderStatus(upId, newStatus);
                Console.WriteLine("Da cap nhat trang thai.");
                break;
        }
    }
}
