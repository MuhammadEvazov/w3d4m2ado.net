using System;
using Domain.Entities;
namespace Infrastructure.Infrastructures;

public interface IStudentService
{
    void AddStudent(Students student);
    List<Students> GetAllStudents();
    Students? GetStudentById(int id);
    void UpdateStudent(Students student);
    void DeleteStudent(int id);
}
