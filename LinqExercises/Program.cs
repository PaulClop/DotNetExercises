using System.Dynamic;

namespace LinqExercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var roles = new List<Role>
            {
                new Role { RoleId = 1 , RoleDescription = "Leader"},
                new Role { RoleId = 2 , RoleDescription = "BA"},
                new Role { RoleId = 3 , RoleDescription = "QA"},
                new Role { RoleId = 4 , RoleDescription = "PM"},
                new Role { RoleId = 5 , RoleDescription = "Arhitect"},
            };

            var people = new List<Person>
            {
                new Person {PersonId = 1, FirstName = "FN1", LastName = "LN1", Age = 16, RoleId = 1},
                new Person {PersonId = 2, FirstName = "FN2", LastName = "LN2", Age = 31, RoleId = 2},
                new Person {PersonId = 3, FirstName = "FN3", LastName = "LN3", Age = 32, RoleId = 3},
                new Person {PersonId = 4, FirstName = "FN4", LastName = "LN4", Age = 15, RoleId = 4},
                new Person {PersonId = 5, FirstName = "FN5", LastName = "LN5", Age = 34, RoleId = 5},
            };

            // GetIndexBinder all the people with age > 18
            var result1 = people.Where(p => p.Age > 18).ToList();

            DisplayList(result1);

            // Get all the person`s name
            var result2 = people.Select(p => $"{p.FirstName} {p.LastName}").ToList();

            Console.WriteLine("--------------------------");
            foreach (var p in result2)
            {
                Console.WriteLine(p);
            }

            // Get all people with RoleId = 1
            var result3 = people.Where(p => p.RoleId == 1).ToList();

            DisplayList(result3);

            // Get the first 2 youngest people (take)
            var result4 = people.OrderBy(p => p.Age).Take(2).ToList();

            DisplayList(result4);

            // Get all but most two youngest people (skip)
            var result5 = people.OrderBy(p => p.Age).Skip(2).ToList();

            DisplayList(result5);

            // Get all people with their role
            var result6 = people.Join(roles, p => p.RoleId, r => r.RoleId, (p, r) => new { p.FirstName, p.Age, r.RoleDescription });

            Console.WriteLine("--------------------------");
            foreach (var p in result6)
            {
                Console.WriteLine(p);
            }
        }

        static void DisplayList(List<Person> people)
        {
            Console.WriteLine("--------------------------");
            foreach (var p in people)
            {
                Console.WriteLine($"{p.PersonId} - {p.FirstName} {p.LastName}");
            }
        }
    }
}
