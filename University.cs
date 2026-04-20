public class University
{
    private List<Course> allCourses = new();
    private Dictionary<int, Student> students = new();
    private Queue<Student> queue = new();
    private Stack<string> returnHistory = new(); 

    public void AddCourse (Course course) => allCourses.Add(course);

    public void RegisterStudent (Student student) => students[student.Id] = student;

    public void EnrollStudent (Student student, Course course)
    {
        student.Enroll(course);
        returnHistory.Push($"Student {student.Name} added to course {course.Name}");
    }
    
    public void AddToQueue (Student student) => queue.Enqueue(student);

    public Student? GetNextFromQueue()
    => queue.Count > 0 ? queue.Dequeue() : null;

    public Student ? FindStudent(int id)
    => students.ContainsKey(id) ? students[id] : null;

    public void ShowAllCourses()
    {
        Console.WriteLine("All courses");
        foreach (var c in allCourses)
        {
            Console.WriteLine(c.GetInfo());
        }
    }

    public void ShowAllStudents()
    {
        Console.WriteLine("Students");
        foreach (var kvp in students)
            {
                Console.WriteLine($"ID {kvp.Key}: {kvp.Value.GetInfo()}");
            }
    }

    public void ShowHistory ()
    {
        while (returnHistory.Count > 0)
        {
            Console.WriteLine(returnHistory.Pop());
        }
    }

    public void ProcessQueue(Course course)
    {
        Console.WriteLine("Queue");
        while (queue.Count > 0)
        {
            var next = GetNextFromQueue();
            Console.WriteLine($"Next in queue: {next?.Name}");
        }
    }

    public Course GetCourse (int index)
    {
        return allCourses[index];
    }

}