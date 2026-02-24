using System;
using System.Data;
using Domain.Entities;
using Infrastructure.Infrastructures;
using Npgsql;

namespace Infrastructure.Services;

public class EnrollmentService : IEnrollmentService
{
    private const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = enrollment_db;
                                            Username = postgres;
                                            Password = 654321";
    public void DeleteEnrollment(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"delete from enrollments
                    where id = @id";

        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    public void EnrollStudent(int studentId, int courseId)
{
    using var connection = new NpgsqlConnection(connectionString);
    connection.Open();

    var sql = @"insert into enrollments 
                (student_id, course_id, enrolled_at, id_paid)
                values (@studentId, @courseId, @date, @paid)";

    using var cmd = new NpgsqlCommand(sql, connection);
    cmd.Parameters.AddWithValue("@studentId", studentId);
    cmd.Parameters.AddWithValue("@courseId", courseId);
    cmd.Parameters.AddWithValue("@date", DateTime.Now);
    cmd.Parameters.AddWithValue("@paid", false);

    cmd.ExecuteNonQuery();
}

    public List<Enrollments> GetAllEnrollments()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select * from enrollments";
        var command = new NpgsqlCommand(sql, connection);

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);

        var enrollments = new List<Enrollments>();

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            enrollments.Add(new Enrollments
            {
                Id = row.Field<int>("id"),
                StudentId = row.Field<int>("student_id")!,
                CourseId = row.Field<int>("course_id")!,
                EnrolledAt = row.Field<DateTime>("enrolled_at"),
                IsPaid = row.Field<bool>("is_paid")
            });
        }
        return enrollments;
    }
}
