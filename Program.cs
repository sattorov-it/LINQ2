// using System.Xml.Linq;
// using StudentCrud.Models;
// using StudentCrud.Services;

// List<Employee> employees = new List<Employee>
// {
//     new Employee { Name = "Alisher", Department = "IT", Salary = 5000m },
//     new Employee { Name = "Madina",  Department = "IT", Salary = 6500m },
//     new Employee { Name = "Farhod",  Department = "Finance", Salary = 4200m },
//     new Employee { Name = "Nigora",  Department = "Engineering", Salary = 5500m },
//     new Employee { Name = "Rustam",  Department = "Marketing", Salary = 3800m }
// };

//1
//Method syntax
// var result = employees
//     .Where(x => x.Department == "Engineering");
// foreach (var v in result)
// {
//     Console.WriteLine(v.Name + " - " + v.Department);
// }

// 1
// Query syntax
// var result = from v in employees
//              where v.Department == "Engineering"
//              select v;
// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Name + " - " + v.Department);
// }



//2
//Method syntax
// var result = employees
//     .GroupBy(x => x.Department)
//     .Select(g => new { Department = g.Key, Average = g.Average(x => x.Salary) });
// foreach (var v in result)
// {
//     Console.WriteLine(v.Department + " - " + v.Average);
// }

// 2
// Query syntax
// var result = from v in employees
//              group v by v.Department into g
//              select new { Department = g.Key, Average = g.Average(x => x.Salary) };
// foreach (var v in result)
// {
//     Console.WriteLine(v.Department + " - " + v.Average);
// }



//3
//Method syntax
// var result = employees
//     .GroupBy(x => x.Department)
//     .Select(g => new { Department = g.Key, Average = g.Average(x => x.Salary) })
//     .OrderByDescending(x => x.Average)
//     .First();
// Console.WriteLine(result.Department + " - " + result.Average);

// 3
// Query syntax
// var result = (from v in employees
//               group v by v.Department into g
//               select new { Department = g.Key, Average = g.Average(x => x.Salary) } into d
//               orderby d.Average descending
//               select d).First();
// Console.WriteLine(result.Department + " - " + result.Average);


// Tass2
// XDocument doc = new XDocument(
//     new XElement("books",
//         new XElement("book",
//             new XAttribute("title", "Harry Potter"),
//             new XAttribute("author", "J. K. Rowling"),
//             new XAttribute("year", 1997)),
//         new XElement("book",
//             new XAttribute("title", "The Hobbit"),
//             new XAttribute("author", "J. R. R. Tolkien"),
//             new XAttribute("year", 1937)),
//         new XElement("book",
//             new XAttribute("title", "1984"),
//             new XAttribute("author", "George Orwell"),
//             new XAttribute("year", 1949))
//     )
// );
// doc.Save("books.xml");
// System.Console.WriteLine("Файл books.xml сохранён");
// System.Console.WriteLine(doc);



// task3
// var orders = new List<Order>()
// {
//     new(){OrderId=1, CustomerId=1, OrderDate=new DateTime(2026,1,5), TotalAmount=100m},
//     new(){OrderId=2, CustomerId=2, OrderDate=new DateTime(2026,1,7), TotalAmount=200m},
//     new(){OrderId=3, CustomerId=1, OrderDate=new DateTime(2026,1,10), TotalAmount=150m},
//     new(){OrderId=4, CustomerId=3, OrderDate=new DateTime(2026,1,12), TotalAmount=300m},
//     new(){OrderId=5, CustomerId=4, OrderDate=new DateTime(2026,1,15), TotalAmount=50m},
//     new(){OrderId=6, CustomerId=2, OrderDate=new DateTime(2026,1,18), TotalAmount=130m},
//     new(){OrderId=7, CustomerId=5, OrderDate=new DateTime(2026,1,20), TotalAmount=400m},
//     new(){OrderId=8, CustomerId=6, OrderDate=new DateTime(2026,1,22), TotalAmount=80m},
//     new(){OrderId=9, CustomerId=3, OrderDate=new DateTime(2026,1,25), TotalAmount=90m},
//     new(){OrderId=10, CustomerId=7, OrderDate=new DateTime(2026,1,28), TotalAmount=60m},
// };

// method syntax
// var result = orders
// .GroupBy(o => o.CustomerId)
// .Select(g => new { CustomerId = g.Key, TotalAmount = g.Sum(x => x.TotalAmount) })
// .OrderByDescending(c => c.TotalAmount)
// .Take(5);
// foreach (var v in result)
// {
//     System.Console.WriteLine(v.CustomerId + " " + v.TotalAmount);
// }


// query syntax
// var result = (from o in orders
//               group o by o.CustomerId into g
//               select new { CustomerId = g.Key, TotalAmount = g.Sum(x => x.TotalAmount) } into c
//               orderby c.TotalAmount descending
//               select c).Take(5);
// foreach (var v in result)
// {
//     System.Console.WriteLine(v.CustomerId + " " + v.TotalAmount);
// }


// hometask1
// var groups = new List<Group>()
// {
//     new(){Id=1, Title="C#-1"},
//     new(){Id=2, Title="Java-1"},
//     new(){Id=3, Title="Python-1"},
//     new(){Id=4, Title="Design-1"}
// };

// var students = new List<Student>()
// {
//     new(){Id=1, Name="Ali", GroupId=1, Age=20, Grade=5},
//     new(){Id=2, Name="Vali", GroupId=1, Age=22, Grade=4},
//     new(){Id=3, Name="Sara", GroupId=2, Age=19, Grade=5},
//     new(){Id=4, Name="Nina", GroupId=2, Age=21, Grade=4},
//     new(){Id=5, Name="Omar", GroupId=3, Age=23, Grade=3},
//     new(){Id=6, Name="Rustam", GroupId=1, Age=25, Grade=5},
//     new(){Id=7, Name="Madina", GroupId=3, Age=20, Grade=4}
// };

// 1
// query syntax
// var result = from s in students
//              join g in groups on s.GroupId equals g.Id
//              orderby g.Title, s.Name
//              select new { s.Name, g.Title };

// method syntax
// var result = students.Join(
//     groups,
//     s => s.GroupId,
//     g => g.Id,
//     (s, g) => new { s.Name, g.Title }
// ).OrderBy(x => x.Title).ThenBy(x => x.Name);

// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Name + " " + v.Title);
// }


// 2
// query syntax
// var result = from g in groups
//              join s in students on g.Id equals s.GroupId into list
//              select new { g.Title, Count = list.Count(), AgeSum = list.Sum(x => x.Age) };

// method syntax
// var result = groups.GroupJoin(
//     students,
//     g => g.Id,
//     s => s.GroupId,
//     (g, list) => new { g.Title, Count = list.Count(), AgeSum = list.Sum(x => x.Age) }
// );

// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Title + " " + v.Count + " " + v.AgeSum);
// }


// 3
// query syntax
// var result = from s in students
//              group s by s.GroupId into g
//              where g.Average(x => x.Age) > 21
//              select new { GroupId = g.Key, AverageAge = Math.Round(g.Average(x => x.Age), 2) };

// method syntax
// var result = students.GroupBy(s => s.GroupId)
// .Where(g => g.Average(x => x.Age) > 21)
// .Select(g => new { GroupId = g.Key, AverageAge = Math.Round(g.Average(x => x.Age), 2) });

// foreach (var v in result)
// {
//     System.Console.WriteLine(v.GroupId + " " + v.AverageAge);
// }

// 4
// query syntax
// var result = from s in students
//              group s by s.Grade into g
//              orderby g.Key descending
//              select new { Grade = g.Key, Count = g.Count() };

// method syntax
// var result = students.GroupBy(s => s.Grade)
// .Select(g => new { Grade = g.Key, Count = g.Count() })
// .OrderByDescending(x => x.Grade);

// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Grade + " " + v.Count);
// }


// 5
// System.Console.WriteLine(students.Any(s=>s.Grade == 5));
// System.Console.WriteLine(students.All(s=>s.Age >= 18));
// System.Console.WriteLine(students.Any(s=>s.Grade == 2));


// 6
// query syntax
// var result = (from s in students
//               orderby s.Name
//               select s).Skip(3).Take(3);

// method syntax
// var result = students.OrderBy(s => s.Name).Skip(3).Take(3);

// foreach (var i in result)
// {
//     System.Console.WriteLine(i.Name + " " + i.Grade);
// }

// hometask2
// var service = new StudentService();
// service.Add(new Student1 { Name = "Ali", Age = 20, Grade = 5 });
// service.Add(new Student1 { Name = "Vali", Age = 23, Grade = 4 });
// service.Add(new Student1 { Name = "Sara", Age = 19, Grade = 5 });
// service.Add(new Student1 { Name = "Omar", Age = 23, Grade = 3 });

// System.Console.WriteLine("All students:");
// var result = service.GetAll();
// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Id + " " + v.Name + " " + v.Age + " " + v.Grade);
// }

// var student = service.GetById(2);
// System.Console.WriteLine("Student with Id=2: " + student.Name);

// service.Update(2, new Student1 { Name = "Valijon", Age = 21, Grade = 4 });

// service.Delete(4);

// System.Console.WriteLine("After Update and Delete:");
// result = service.GetAll();
// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Id + " " + v.Name + " " + v.Age + " " + v.Grade);
// }

// System.Console.WriteLine("Top 2 students:");
// result = service.GetTopStudents(2);
// foreach (var v in result)
// {
//     System.Console.WriteLine(v.Name + " " + v.Grade);
// }

// System.Console.WriteLine("Average grade: " + service.GetAverageGrade());


