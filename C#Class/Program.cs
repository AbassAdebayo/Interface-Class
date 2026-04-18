using C_Class;

// var student = new Student
// {
//     FirstName = "Adebayo",
//     LastName = "Sodiq",
//     MiddleName = "Ola",
//     PhoneNumber = "+23470685644"
// };

StudentManager studentManager = new StudentManager();


var student1 = new Student
{
    FirstName = "Ayo",
    LastName = "Dele",
    MiddleName = "Jide",
    PhoneNumber = "08055765543"
};

studentManager.AddStudent(student1);

var student2 = new Student
{
    FirstName = "Ayodele",
    LastName = "Mayowa",
    MiddleName = "Alade",
    PhoneNumber = "08023765543"
};

studentManager.AddStudent(student2);

studentManager.GetAllStudents();
