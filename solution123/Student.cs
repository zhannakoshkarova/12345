namespace solution123;

public class Student
{
    public int Id { get; private set; }
    public string Name { get; set; }
    private List<Course> enrolledCourses = new();

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public string GetInfo()
    {
        var coursesNames = string.Join(", ", enrolledCourses.Select(x => x.Name));
        return $"{Id}:{Name}, Courses: {coursesNames}";
    }

    public void Enroll(Course course) => enrolledCourses.Add(course);

}