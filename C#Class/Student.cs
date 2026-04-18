using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C_Class
{
    public class Student
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string MiddleName { get; set; }
        public required string PhoneNumber { get; set; }


        public void PrintStudentDetails()
        {
            Console.WriteLine($"ID: {Id} | Fullname: {FirstName} {LastName} {MiddleName} | Phonenumber: {PhoneNumber}");
        }


    }
}