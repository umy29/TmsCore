using System.Diagnostics;

var sw = Stopwatch.StartNew();

async Task<Student> FetchStudentAsync(string id)
{
    await Task.Delay(300);

    return new Student
    {
        Id = id,
        Name = $"Student-{id}",
        Age = 20,
        GPA = id switch
        {
            "S1" => 3.8m,
            "S2" => 2.4m,
            "S3" => 3.5m,
            "S4" => 1.9m,
            "S5" => 3.2m,
            _ => 2.5m
        }
    };
}

async Task<Course> FetchCourseAsync(string code)
{
    await Task.Delay(200);

    return new Course
    {
        Code = code,
        Title = $"Course-{code}",
        Capacity = code switch
        {
            "CRS-101" => 2,
            "CRS-201" => 30,
            "CRS-301" => 15,
            _ => 25
        }
    };
}

string[] studentIds =
[
    "S1","S2","S3","S4","S5"
];

string[] courseCodes =
[
    "CRS-101","CRS-201","CRS-301"
];

var studentTasks =
    studentIds.Select(id => FetchStudentAsync(id));

var courseTasks =
    courseCodes.Select(code => FetchCourseAsync(code));

Student[] students =
    await Task.WhenAll(studentTasks);

Course[] courses =
    await Task.WhenAll(courseTasks);

var enrollCourse = new Course
{
    Code = "CRS-101",
    Title = "C# Mastery",
    Capacity = 2
};

var enrollService = new EnrollmentService();

var enrollments = new List<EnrollmentRecord>();

var failures = new List<string>();

foreach (var student in students)
{
    try
    {
        var record =
            enrollService.ProcessRegistration(
                student,
                enrollCourse);

        enrollCourse.EnrolledCount++;

        enrollments.Add(record);

        Console.WriteLine($"Enrolled: {student.Name}");
    }
    catch (CapacityReachedException ex)
    {
        failures.Add(
            $"{student.Name}: {ex.Message}");

        Console.WriteLine(
            $"Rejected: {student.Name}");
    }
}

try
{
    var overflowCourse = new Course
{
    Code = "CRS-999",
    Title = "Overflow Test",
    Capacity = 1,
    EnrolledCount = 1
};

    enrollService.ProcessRegistration(
        new Student
        {
            Id = "S99",
            Name = "Test",
            Age = 20,
            GPA = 3.0m
        },
        overflowCourse);
}
catch (CapacityReachedException ex)
{
    Console.WriteLine($"Course: {ex.CourseCode}");
    Console.WriteLine(ex.Message);
}

sw.Stop();

decimal classAverage =
    students.Length > 0
        ? students.Average(s => s.GPA)
        : 0m;

Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");

Console.WriteLine($"Total students loaded: {students.Length}");

Console.WriteLine($"Successful enrollments: {enrollments.Count}");

Console.WriteLine($"Failed enrollments: {failures.Count}");

Console.WriteLine($"Class average GPA: {classAverage:F2}");

Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");

if (failures.Count > 0)
{
    Console.WriteLine("\n--- Failure Details ---");

    foreach (var failure in failures)
    {
        Console.WriteLine(failure);
    }
}

Console.WriteLine("========================================");