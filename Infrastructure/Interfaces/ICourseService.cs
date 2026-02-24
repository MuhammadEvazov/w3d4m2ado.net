using System;

using Domain.Entities;
namespace Infrastructure.Infrastructures;

public interface ICourseService
{
    void AddCourse(Courses courses);
    List<Courses> GetAllCourses();
    Courses? GetCourseById(int id);
    void UpdateCourse(Courses course);
    void DeleteCourse(int id);
}
