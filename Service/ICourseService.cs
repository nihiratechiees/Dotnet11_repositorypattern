using LearnAPI.Model;

namespace LearnAPI.Service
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
