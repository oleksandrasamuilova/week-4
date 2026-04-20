class Program
{
    static void Main()
    {
        var university = new University();

        university.AddCourse(new Course(1, "Python", "Pavlo Havrushenko"));
        university.AddCourse(new Course(2, "Calculus", "Anastasia Romanenko"));
        university.AddCourse(new Course(3, "Psychology", "Mariia Hutsulenko"));
        university.AddCourse(new Course(4, "Machine Learning", "Anton Kondratenko"));

        university.ShowAllCourses();


        var student1 = new Student(101, "Olena");
        var student2 = new Student(102, "Andrii");
        var student3 = new Student(103, "Mariia");

        university.RegisterStudent(student1);
        university.RegisterStudent(student2);
        university.RegisterStudent(student3);

        university.ShowAllStudents();


        university.EnrollStudent(student1, university.GetCourse(1));

        Console.WriteLine(student1.GetInfo());

        university.AddToQueue(student2);
        university.AddToQueue(student3);

        university.ProcessQueue(university.GetCourse(2));

        student1.ShowMyCourses();
        student2.ShowMyCourses();

        university.ShowHistory();
    }       
}    


