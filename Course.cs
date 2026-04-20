public class Course
{
    public int Id {get; private set;}
    public string Name {get; set;}
    public string Teacher {get; set;}

    public Course (int id, string name, string teacher)
    {
        Id = id;
        Name = name; 
        Teacher = teacher;
    }
    public string GetInfo()
    {
        return $"{Id} {Name}, Teacher {Teacher}";
    }
}


