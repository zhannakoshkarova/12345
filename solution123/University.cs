namespace solution123;

public class University
{
    private List<Course> availableCourses = new();
    private Dictionary<int, Student> students = new();
    private Queue<Student> waitingQueue = new();
    private Stack<string> changehistory = new();

    public void AddCourse(Course course) => availableCourses.Add(course);

    public void RegisterStudent(Student student) => students[student.Id] = student;

    public void EnrollStudentToCourse(int studentId, int courseId)
    {
        if (students.ContainsKey(studentId))
        {
            var student = students[studentId];
            var course = availableCourses.FirstOrDefault(x => x.Id == courseId);

            if (course != null)
            {
                student.Enroll(course);
                changehistory.Push($"Student{student.Name} enrolled to {course.Name}");
            }
        }
    }

    public void AddToQueue(Student student) => waitingQueue.Enqueue(student);

    public void RegisterNextFromQueue(int courseId)
    {
        if (waitingQueue.Count > 0)
        {
            var student = waitingQueue.Dequeue();
            EnrollStudentToCourse(student.Id, courseId);

        }
    }

    public void ShowAllCourses()
    {
        Console.WriteLine("--Courses--");
        foreach (var course in availableCourses)
        {
            Console.WriteLine(course.GetInfo());
        }
    }

    public void ShowStudentCourses(int studentId)
    {
        if(students.ContainsKey(studentId))
            Console.WriteLine(students[studentId].GetInfo());
    }

    public void ShowQueue()
    {
        Console.WriteLine("--Queue--");
        foreach (var student in waitingQueue)
        {
            Console.WriteLine($"{student}");
        }
    }

    public void ShowHistory()
    {
        Console.WriteLine("--History--");
        while(changehistory.Count > 0)
            Console.WriteLine(changehistory.Pop());
        {
            
        }
    }

}