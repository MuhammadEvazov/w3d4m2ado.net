using System;
using System.Data;
using Domain.Entities;
using Infrastructure.Infrastructures;
using Npgsql;

namespace Infrastructure.Services;

public class CourseService : ICourseService
{
    private const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = enrollment_db;
                                            Username = postgres;
                                            Password = 654321";
    public void AddCourse(Courses course)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"insert into courses(title, price, duration_weeks)
        values (@title, @price, @duration_weeks)";

        var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("fullname", course.Title);
        command.Parameters.AddWithValue("email", course.Price);
        command.Parameters.AddWithValue("birthdate", course.DurationWeeks);
        command.ExecuteNonQuery();
    }

    public void DeleteCourse(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"delete from courses
                    where id = @id";

        var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    public List<Courses> GetAllCourses()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select * from courses";
        var command = new NpgsqlCommand(sql);

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        var courses = new List<Courses>();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            courses.Add(new Courses
            {
                Id = row.Field<int>("id"),
                Title = row.Field<string>("title")!,
                Price = row.Field<decimal>("price")!,
                DurationWeeks = row.Field<int>("duration_weeks")
            });
        }
        return courses;
    }

    public Courses? GetCourseById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select * 
                    from courses
                    where id = @id";
        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);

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
        return course1;
    }

    public void UpdateCourse(Courses courses)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"
        update courses
        set @title, @price, @duration_weeks)";
        var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("fullname", courses.Title);
        command.Parameters.AddWithValue("email", courses.Price);
        command.Parameters.AddWithValue("birthdate", courses.DurationWeeks);
        command.ExecuteNonQuery();
    }
}
