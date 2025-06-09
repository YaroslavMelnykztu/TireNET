using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireNet.data
{
    public enum UserType
    {
        User,
        Admin
    }
    public class Person
    {
        public string Name { get; protected set; }
        public string Email { get; protected set; }
        public string Password { get; protected set; }
        public UserType Role {  get; protected set; }
        public Person (string name, string email, string password, UserType role)
        {
            this.Name = name;
            this.Email = email;
            this.Password = password;
            this.Role = role;
        }
    }
}
