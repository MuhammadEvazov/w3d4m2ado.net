
using Infrastructure.Services;
using Infrastructure.Infrastructures;
using Domain.Entities;

IStudentService studentService = new StudentService();
ICourseService courseService = new CourseService();
IEnrollmentService enrollmentService = new EnrollmentService();

AnalysisService tasks = new AnalysisService();

// // 1
// tasks.GetTheExpensiveCourse();

// // 2
// tasks.GetTheCountOfStudentsForCourses();

// // 3
// tasks.GetAvgCourses();

// // 4
// tasks.GetStudentsWithoutCourses();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU =====");
    Console.WriteLine("1. Students");
    Console.WriteLine("2. Courses");
    Console.WriteLine("3. Enrollments");
    Console.WriteLine("0. Exit");

    Console.Write("Enter number: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            StudentMenu(studentService);
            break;
        case "2":
            CourseMenu(courseService);
            break;
        case "3":
            EnrollmentMenu(enrollmentService);
            break;
        case "0":
            return;
    }
}

void StudentMenu(IStudentService service)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("===== MOVIES =====");
        Console.WriteLine("1. Get All");
        Console.WriteLine("2. Get By Id");
        Console.WriteLine("3. Add");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("0. Back");

        Console.Write("Enter number: ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                GetAllStudents();
                break;
            case "2":
                GetStudentsById();
                break;
            case "3":
                AddStudent();
                break;
            case "4":
                UpdateStudent();
                break;
            case "5":
                DeleteStudent();
                break;
            case "0":
                return;
            default:
                break;
        }
    }

    void GetAllStudents()
    {
        List<Students> movies = service.GetAllStudents();
        foreach (var item in movies)
        {
            Console.WriteLine($"Id: {item.Id}, FullName: {item.FullName}, Email: {item.Email}, BirthDate: {item.BirthDate}");
        }
    }

    void GetStudentsById()
    {
        Console.Write("Enter id: ");
        int id = int.Parse(Console.ReadLine()!);
        var student = service.GetStudentById(id);
        Console.WriteLine($"Id: {student!.Id}, FullName: {student!.FullName}, Email: {student!.Email}, BirthDate: {student!.BirthDate}");
    }

    void AddStudent()
    {
        Console.Write("FullName: ");
        string fullName = Console.ReadLine()!;

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        Console.Write("BirthDate: ");
        DateTime birthDate = Convert.ToDateTime(Console.ReadLine()!);

        var newStudent = new Students()
        {
            FullName = fullName,
            Email = email,
            BirthDate = birthDate,
        };
        service.AddStudent(newStudent);
    }

    void UpdateStudent()
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine()!);

        var student = service.GetStudentById(id)!;

        Console.Write("Title: ");
        student.FullName = Console.ReadLine()!;

        Console.Write("Director: ");
        student.Email = Console.ReadLine()!;

        Console.Write("Year: ");
        student.BirthDate = Convert.ToDateTime(Console.ReadLine()!);

        service.UpdateStudent(student);
    }

    void DeleteStudent()
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine()!);

        service.DeleteStudent(id);
    }
}

void CourseMenu(ICourseService service)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("===== Courses =====");
        Console.WriteLine("1. Get All");
        Console.WriteLine("2. Get By Id");
        Console.WriteLine("3. Add");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("0. Back");

        Console.Write("Enter number: ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                GetAllCourses();
                break;
            case "2":
                GetCourseById();
                break;
            case "3":
                AddCourse();
                break;
            case "4":
                UpdateCourse();
                break;
            case "5":
                DeleteCourse();
                break;
            case "0":
                return;
            default:
                break;
        }
    }

    void GetAllCourses()
    {
        List<Courses> courses = service.GetAllCourses();
        foreach (var item in courses)
        {
            Console.WriteLine($"Id: {item.Id}, Title: {item.Title}, Price: {item.Price}, Duration weeks:  {item.DurationWeeks}");
        }
    }

    void GetCourseById()
    {
        Console.Write("Enter id: ");
        int id = int.Parse(Console.ReadLine()!);
        var course = service.GetCourseById(id);
        Console.WriteLine($"Id: {course!.Id}, Title: {course!.Title}, Price: {course!.Price}, Duration weeks:  {course.DurationWeeks}");
    }

    void AddCourse()
    {
        Console.Write("Title: ");
        var title = Console.ReadLine()!;

        Console.Write("Price: ");
        decimal price = Convert.ToDecimal(Console.ReadLine())!;

        Console.Write("DurationWeeks: ");
        int durationWeeks = Convert.ToInt32(Console.ReadLine())!;

        var course = new Courses
        {
            Title = title,
            Price = price,
            DurationWeeks = durationWeeks
        };

        service.AddCourse(course);
    }

    void UpdateCourse()
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine()!);

        var course = service.GetCourseById(id)!;

        Console.Write("Title: ");
        course.Title = Console.ReadLine()!;

        Console.Write("Price: ");
        course.Price = Convert.ToDecimal(Console.ReadLine())!;

        Console.Write("DurationWeeks: ");
        course.DurationWeeks = Convert.ToInt32(Console.ReadLine())!;

        service.UpdateCourse(course);
    }

    void DeleteCourse()
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine()!);

        service.DeleteCourse(id);
    }
}

