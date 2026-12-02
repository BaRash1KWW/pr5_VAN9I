using PasswordHasherLibrary;
using pr5.models;
using System;
using System.Data;

namespace pr5
{
    class Program
    {

        private static Helper dbHelper = new Helper();

        static void Main(string[] args)
        {
            var context = Helper.GetContext();

            Console.WriteLine("=== Система Управляющей Компании ЖКХ ===");

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n1. Регистрация нового пользователя");
                Console.WriteLine("2. Авторизация (вход в систему)");
                Console.WriteLine("3. Список всех пользователей");
                Console.WriteLine("4. Поиск пользователей по роли");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterNewUser();
                        break;
                    case "2":
                        AuthenticateUser();
                        break;
                    case "3":
                        ShowAllUsers();
                        break;
                    case "4":
                        FilterByRole();
                        break;
                    case "5":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Некорректный ввод.");
                        break;
                }
            }
        }


        private static void RegisterNewUser()
        {
            Console.WriteLine("\n--- Регистрация нового пользователя ---");

            var employees = dbHelper.GetAllEmployees();
            if (employees.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("В таблице Employees нет ни одного сотрудника.");
                Console.WriteLine("Сначала добавьте сотрудника в БД, иначе создать пользователя нельзя.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\nДоступные сотрудники:");
            foreach (var emp in employees)
            {
                Console.WriteLine($"  ID: {emp.EmployeeId}");
            }

            int employeeId;
            while (true)
            {
                Console.Write("\nВведите ID сотрудника для привязки: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out employeeId))
                {
                    Console.WriteLine("Некорректный ввод. Введите целое число.");
                    continue;
                }

                if (!dbHelper.EmployeeExists(employeeId))
                {
                    Console.WriteLine("Сотрудника с таким ID не существует. Попробуйте снова.");
                    continue;
                }

                break;
            }

            Console.Write("Введите логин: ");
            string userLogin = Console.ReadLine();

            Console.Write("Введите пароль: ");
            string userPassword = Console.ReadLine();

            Console.Write("Введите роль (Диспетчер / Бухгалтер / Жилец): ");
            string userRole = Console.ReadLine();

            string hashedPassword = Sha256Hasher.GetPasswordHash(userPassword);

            Users newUser = null;

            try
            {
                newUser = new Users
                {
                    Login = userLogin,
                    PasswordHash = hashedPassword,
                    Role = userRole,
                    EmployeeId = employeeId,
                    CreatedDate = DateTime.Now
                };

                dbHelper.CreateUser(newUser);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Пользователь успешно зарегистрирован в базе данных!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка при сохранении в БД: {ex.Message}");

                if (ex.InnerException != null)
                    Console.WriteLine($"Детали: {ex.InnerException.Message}");
                if (ex.InnerException?.InnerException != null)
                    Console.WriteLine($"SQL: {ex.InnerException.InnerException.Message}");

                Console.ResetColor();

                if (newUser != null)
                {
                    Helper.GetContext().Entry(newUser).State = EntityState.Detached;
                }
            }
        }


        private static void AuthenticateUser()
        {
            Console.WriteLine("\n--- Авторизация ---");
            Console.Write("Введите логин: ");
            string inputLogin = Console.ReadLine();

            Console.Write("Введите пароль: ");
            string inputPassword = Console.ReadLine();

            string hashedInput = Sha256Hasher.GetPasswordHash(inputPassword);

            try
            {
                Users foundUser = dbHelper.AuthenticateUser(inputLogin, hashedInput);

                if (foundUser != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n[ Успешный вход в систему ]");
                    Console.WriteLine($"ID:    {foundUser.UserId}");
                    Console.WriteLine($"Логин: {foundUser.Login}");
                    Console.WriteLine($"Роль:  {dbHelper.GetUserRole(foundUser)}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nНеверный логин или пароль!");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static void ShowAllUsers()
        {
            Console.WriteLine("\n--- Список пользователей системы ---");
            var usersList = dbHelper.SortUsersByLogin();

            if (usersList.Count == 0)
            {
                Console.WriteLine("В базе данных нет пользователей.");
                return;
            }

            foreach (var user in usersList)
            {
                Console.WriteLine($"ID: {user.UserId} | Логин: {user.Login} | Роль: {user.Role}");
            }
        }

        private static void FilterByRole()
        {
            Console.Write("\nВведите часть названия роли для поиска: ");
            string roleQuery = Console.ReadLine();

            var filteredUsers = dbHelper.FilterUsersByRole(roleQuery);

            Console.WriteLine($"\n--- Найдено пользователей: {filteredUsers.Count} ---");
            foreach (var user in filteredUsers)
            {
                Console.WriteLine($"ID: {user.UserId} | Логин: {user.Login} | Роль: {user.Role}");
            }
        }
    }
}