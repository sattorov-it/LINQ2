// using StudentCrud.Models;
// namespace StudentCrud.Services;

// public class StudentService
// {
//     private List<Student1> students = new List<Student1>();
//     public void Add(Student1 student)
//     {
//         student.Id = students.Count + 1;
//         students.Add(student);
//     }

//     public List<Student1> GetAll()
//     {
//         return students;
//     }

//     public Student1 GetById(int id)
//     {
//         return students.FirstOrDefault(s => s.Id == id);
//     }

//     public bool Update(int id, Student1 newStudent)
//     {
//         var student = GetById(id);
//         if (student == null) return false;
//         student.Name = newStudent.Name;
//         student.Age = newStudent.Age;
//         student.Grade = newStudent.Grade;
//         return true;
//     }

//     public bool Delete(int id)
//     {
//         var student = GetById(id);
//         if (student == null) return false;
//         students.Remove(student);
//         return true;
//     }

//     public List<Student1> GetTopStudents(int count)
//     {
//         return students.OrderByDescending(s => s.Grade).Take(count).ToList();
//     }

//     public double GetAverageGrade()
//     {
//         if (students.Count == 0) return 0;
//         return Math.Round(students.Average(s => s.Grade), 2);
//     }
// }