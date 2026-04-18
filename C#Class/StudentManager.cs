using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C_Class
{
    public class StudentManager : IStudentManager
    {
        private List<Student> studentDb = new();
        public Student AddStudent(Student student)
        {
            studentDb.Add(student);
            Console.WriteLine($"student added successfully");

            return student;
        }

        public void GetAllStudents()
        {
            var students = studentDb.ToList();

            if (students is null || !students.Any()) Console.WriteLine("No students in the db");

            foreach (var student in students ?? [])
            {
                Console.WriteLine($"ID: {student?.Id} | Fullname: {student?.FirstName} {student?.LastName} {student?.MiddleName} | Phonenumber: {student?.PhoneNumber}");
            }

        }

        public void GetStudentById(Guid studentId)
        {
            var student = studentDb.SingleOrDefault(s => s.Id == studentId);

            if (student == null) Console.WriteLine("Student cannot be found");

            Console.WriteLine($"ID: {student?.Id} | Fullname: {student?.FirstName} {student?.LastName} {student?.MiddleName} | Phonenumber: {student?.PhoneNumber}");
        }
    }
}