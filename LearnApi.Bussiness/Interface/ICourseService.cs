using LearnApi.Common.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnApi.Bussiness.Interface
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllCourses();
        Task<Course?> GetCourseById(int courseId);
        Task<int> AddCourse(Course course);
        Task<bool> UpdateCourse(Course course);
        Task<bool> DeleteCourse(int courseId);
    }
}
