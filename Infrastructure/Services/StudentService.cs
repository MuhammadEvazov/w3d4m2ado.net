using System;
using System.Data;
using Domain.Entities;
using Infrastructure.Infrastructures;
using Npgsql;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = enrollment_db;
                                            Username = postgres;
                                            Password = 654321";

    public void AddStudent(Students student)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"insert into students(full_name, email, birth_date)
        values (@fullname, @email, @birthdate)";

        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("fullname", student.FullName);
        command.Parameters.AddWithValue("email", student.Email);
        command.Parameters.AddWithValue("birthdate", student.BirthDate);
        command.ExecuteNonQuery();
    }

    public void DeleteStudent(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"delete from students
                    where id = @id";

        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    public List<Students> GetAllStudents()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select * from students";
        var command = new NpgsqlCommand(sql, connection);

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        var students = ds.Tables[0];
        var studentList = new List<Students>();

        foreach (DataRow row in students.Rows)
        {
            studentList.Add(new Students
            {
                Id = row.Field<int>("id"),
                FullName = row.Field<string>("full_name")!,
                Email = row.Field<string>("email")!,
                BirthDate = row.Field<DateTime>("birth_date")
            });
        }
        return studentList;
    }

    public Students? GetStudentById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select * 
                    from students
                    where id = @id";
        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        var student1 = new Students();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            student1.Id = row.Field<int>("id");
            student1.FullName = row.Field<string>("full_name")!;
            student1.Email = row.Field<string>("email")!;
            student1.BirthDate = row.Field<DateTime>("birth_date");
        }
        return student1;
    }

    public void UpdateStudent(Students students)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"
        update students
        set @full_name, @email, @birth_date)";
        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("fullname", students.FullName);
        command.Parameters.AddWithValue("email", students.Email);
        command.Parameters.AddWithValue("birthdate", students.BirthDate);
        command.ExecuteNonQuery();
    }
}
