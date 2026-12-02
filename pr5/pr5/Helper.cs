using pr5.models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;

namespace pr5
{
    internal class Helper
    {
        private static Bakery_bd1Entities _context;

        public static Bakery_bd1Entities GetContext()
        {
            if (_context == null)
            {
                _context = new Bakery_bd1Entities();
            }
            return _context;
        }

        public bool EmployeeExists(int employeeId)
        {
            return GetContext().Employees.Any(e => e.EmployeeId == employeeId);
        }

        public List<Employees> GetAllEmployees()
        {
            return GetContext().Employees.ToList();
        }

        public void CreateUser(Users user)
        {
            var context = GetContext();
            context.Users.Add(user);
            context.SaveChanges();
        }

        public void UpdateUser(Users user)
        {
            var context = GetContext();
            context.Entry(user).State = EntityState.Modified;
            context.SaveChanges();
        }

        public void RemoveUser(int idUser)
        {
            var context = GetContext();
            var user = context.Users.Find(idUser);
            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }

        public List<Users> FilterUsersByRole(string roleName)
        {
            return GetContext().Users.Where(x => x.Role.Contains(roleName)).ToList();
        }

        public List<Users> SortUsersByLogin()
        {
            return GetContext().Users.OrderBy(x => x.Login).ToList();
        }

        public string GetUserRole(Users user)
        {
            return user.Role.ToString();
        }

        public Users AuthenticateUser(string login, string passwordHash)
        {
            return GetContext().Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == passwordHash);
        }

        public List<Users> GetAllUsers()
        {
            return GetContext().Users.ToList();
        }
    }
}