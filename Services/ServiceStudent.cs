using EnrollmentPortalRazor.Models;
using System.Text.Json;

namespace EnrollmentPortalRazor.Services
{
    public class StudentService
    {
        private readonly string filePath = "Data/students.json";

        public List<Student> GetStudents()
        {
            if (!File.Exists(filePath))
            {
                return new List<Student>();
            }

            var json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }

        public void SaveStudent(Student student)
        {
            var students = GetStudents();

            students.Add(student);

            var json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }
    }
}