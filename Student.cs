public class Student
{
    public int Id {get; private set;}
    public string Name {get; private set;}
    public List<Course> courses {get; private set;} = new List<Course>();

    public Student (int id, string name)
    {
        Id = id;
        Name = name;
    }
    public void Enroll (Course course)
    {
        courses.Add(course);
    }
    public void ShowMyCourses()
    {
        foreach (var course in courses)
        {
            Console.WriteLine($"{course.GetInfo()}");
        }
    }
    
    public string GetInfo()
    {
        return $"{Id} {Name}, Ammount of courses: {courses.Count}";
    }
}