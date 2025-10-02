using Employee.Domain.SeedWork;

namespace Employee.Domain.Users
{
    public class User
    {
        protected User() { }

        public User(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public long Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }

        public static User Create(string name, int age)
        {
            return new User(name, age);
        }
    }
}
