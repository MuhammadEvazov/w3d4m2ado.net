using System;
using System.Data;
using Domain.Entities;
using Npgsql;
using Npgsql.Internal.Postgres;

namespace Infrastructure.Services;

public class AnalysisService
{

    private const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = enrollment_db;
                                            Username = postgres;
                                            Password = 654321";

    // 1
    public void GetTheExpensiveCourse()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select * 
                    from courses
                    order by price desc
                    limit 1";

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        var course1 = new Courses();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            course1.Id = row.Field<int>("id");
            course1.Title = row.Field<string>("title")!;
            course1.Price = row.Field<decimal>("price")!;
            course1.DurationWeeks = row.Field<int>("duration_weeks");
        }

        Console.WriteLine($"{course1.Id}\t{course1.Title}\t{course1.Price}\t{course1.DurationWeeks}");
    }

    // 2
    public void GetTheCountOfStudentsForCourses()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select c.title, count(s.id) as cntStudents
                    from courses c
                    join enrollments e
                    on c.id = e.course_id
                    join students s
                    on s.id = e.student_id
                    group by c.title";

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string title = row.Field<string>("title")!;
            int cntStudents = Convert.ToInt32(row["cntStudents"]);

            Console.WriteLine($"{title}\t{cntStudents}");
        }
    }

    // 
    public void GetAvgCourses()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select avg(price) as avgPrice
                    from courses c
                    join enrollments e
                    on c.id = e.course_id
                    join students s
                    on s.id = e.student_id";

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            decimal avgPrice = Convert.ToDecimal(row["avgPrice"]);

            Console.WriteLine($"{avgPrice}");
        }
    }

    public void GetStudentsWithoutCourses()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select s.id, s.full_name, s.email, s.birth_date
                from students s
                left join enrollments e
                on s.id = e.student_id
                where e.student_id is null;";

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        var students = new List<Students>();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            students.Add(new Students
            {
                Id = row.Field<int>("id"),
                FullName = row.Field<string>("full_name")!,
                Email = row.Field<string>("email")!,
                BirthDate = row.Field<DateTime>("birth_date")
            });
        }
    }
}
