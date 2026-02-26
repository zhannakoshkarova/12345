namespace solution123;

class Program
{
    static void Main(string[] args)
    {
        var university = new University();

        var course1 = new Course(123, "Mathematics", "Mr.Something");
        var course2 = new Course(444, "Physics", "Ms.Something");

        university.AddCourse(course1);
        university.AddCourse(course2);

        var student1 = new Student(1010101, "Student1");
        var student2 = new Student(123456, "Student2");

        university.RegisterStudent(student1);
        university.RegisterStudent(student2);

        university.EnrollStudentToCourse(1010101, 123);

        university.AddToQueue(student2);
        university.RegisterNextFromQueue(444);

        university.ShowAllCourses();
        university.ShowStudentCourses(1010101);
        university.ShowHistory();

    }
}