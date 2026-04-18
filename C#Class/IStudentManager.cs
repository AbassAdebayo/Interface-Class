using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C_Class
{
    public interface IStudentManager
    {
        public Student AddStudent(Student student);
        public void GetStudentById(Guid studentId);
        public void GetAllStudents();
    }
}