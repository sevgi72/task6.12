using System.Text.Json;

namespace task6._12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileService fileService = new FileService();
            AuthService auth = new AuthService(fileService);
            ProductService productService = new ProductService(fileService);
            UserService userService = new UserService(fileService);

            User currentUser = null;

            while (currentUser == null)
            {
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.Write("Seçim: ");

                string sec = Console.ReadLine();

                if (sec == "1")
                    currentUser = auth.Login();
                else if (sec == "2")
                    currentUser = auth.Register();
            }

            while (true)
            {
                if (currentUser.IsAdmin)
                {
                    Console.WriteLine("\nAdmin menyusu:");
                    Console.WriteLine("1. Pizzalara bax");
                    Console.WriteLine("2. Pizza əlavə et");
                    Console.WriteLine("3. Userlərə bax");
                    Console.WriteLine("4. Useri admin et");
                }
                else
                {
                    Console.WriteLine("\nUser menyusu:");
                    Console.WriteLine("1. Pizzalara bax");
                }

                Console.Write("Seçim: ");
                string s = Console.ReadLine();

                if (s == "1")
                    productService.ShowAll();

                if (currentUser.IsAdmin)
                {
                    if (s == "2")
                        productService.Add();

                    if (s == "3")
                        userService.ShowAll();

                    if (s == "4")
                        userService.MakeAdmin();
                }
            }



        }
    }
    
    public static class Paths
    {
        public static string ProductsPath =
        @"C:\Users\PC\OneDrive\Desktop\task6.12\task6.12\Data\Products.json";

        public static string UsersPath =
            @"C:\Users\PC\OneDrive\Desktop\task6.12\task6.12\Data\Users.json";
    }
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }
    }
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> Ingredients { get; set; }
        public double Price { get; set; }
    }
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Count { get; set; }
    }
    public class FileService
    {
        private JsonSerializerOptions _opts = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        private List<T> Read<T>(string path)
        {
            if (!File.Exists(path))
                File.WriteAllText(path, "[]");

            string json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
                return new List<T>();

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        private void Write<T>(string path, List<T> data)
        {
            string json = JsonSerializer.Serialize(data, _opts);
            File.WriteAllText(path, json);
        }

        public List<User> GetUsers() => Read<User>(Paths.UsersPath);
        public void SaveUsers(List<User> users) => Write(Paths.UsersPath, users);

        public List<Product> GetProducts() => Read<Product>(Paths.ProductsPath);
        public void SaveProducts(List<Product> products) => Write(Paths.ProductsPath, products);
    }
    public class AuthService
    {
        private readonly FileService _fileService;

        public AuthService(FileService fs)
        {
            _fileService = fs;
        }

        public User Login()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            var users = _fileService.GetUsers();

            var user = users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user == null)
            {
                Console.WriteLine("Login və ya şifrə səhvdir");
                return null;
            }

            Console.WriteLine($"Xoş gəldiniz, {user.Name} {user.Surname}");
            return user;
        }

        public User Register()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Surname: ");
            string surname = Console.ReadLine();

            Console.Write("Login (3-16): ");
            string login = Console.ReadLine();

            if (login.Length < 3 || login.Length > 16)
            {
                Console.WriteLine("Login uzunluğu səhvdir");
                return null;
            }

            Console.Write("Password (6-16, böyük, kiçik, rəqəm): ");
            string password = Console.ReadLine();

            if (!IsPasswordValid(password))
            {
                Console.WriteLine("Şifrə tələblərə uyğun deyil.");
                return null;
            }

            var users = _fileService.GetUsers();

            var user = new User
            {
                Id = users.Count + 1,
                Name = name,
                Surname = surname,
                Login = login,
                Password = password,
                IsAdmin = users.Count == 0 // İlk qeydiyyat admin olur
            };

            users.Add(user);
            _fileService.SaveUsers(users);

            Console.WriteLine("Qeydiyyat uğurla tamamlandı.");
            return user;
        }

        private bool IsPasswordValid(string pass)
        {
            bool big = pass.Any(char.IsUpper);
            bool small = pass.Any(char.IsLower);
            bool digit = pass.Any(char.IsDigit);

            return pass.Length >= 6 && pass.Length <= 16 && big && small && digit;
        }
    }
    public class ProductService
    {
        private readonly FileService _fileService;

        public ProductService(FileService fs)
        {
            _fileService = fs;
        }

        public void ShowAll()
        {
            var products = _fileService.GetProducts();

            Console.WriteLine("Pizzalar:");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} AZN");
            }
        }

        public void Add()
        {
            var products = _fileService.GetProducts();

            Console.Write("Pizza adı: ");
            string name = Console.ReadLine();

            Console.Write("Qiymət: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Inqredientlər (vergüllə): ");
            var ingr = Console.ReadLine().Split(',').Select(x => x.Trim()).ToList();

            products.Add(new Product
            {
                Id = products.Count + 1,
                Name = name,
                Price = price,
                Ingredients = ingr
            });

            _fileService.SaveProducts(products);

            Console.WriteLine("Pizza əlavə olundu.");
        }
    }
    public class UserService
    {
        private readonly FileService _fileService;

        public UserService(FileService fs)
        {
            _fileService = fs;
        }

        public void ShowAll()
        {
            var users = _fileService.GetUsers();

            foreach (var u in users)
            {
                Console.WriteLine($"{u.Id}. {u.Name} {u.Surname} | Admin: {u.IsAdmin}");
            }
        }

        public void MakeAdmin()
        {
            ShowAll();

            Console.Write("Admin etmək istədiyiniz id: ");
            int id = int.Parse(Console.ReadLine());

            var users = _fileService.GetUsers();
            var u = users.FirstOrDefault(x => x.Id == id);

            if (u == null)
            {
                Console.WriteLine("User tapılmadı.");
                return;
            }

            u.IsAdmin = true;

            _fileService.SaveUsers(users);

            Console.WriteLine("User admin edildi.");
        }
    }



}
