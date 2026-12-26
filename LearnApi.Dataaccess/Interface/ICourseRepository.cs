using LearnApi.Common.Model;

namespace LearnApi.Dataaccess.Interface
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllCourses();
        Task<Course?> GetCourseById(int courseId);
        Task<int> AddCourse(Course course);
        Task<bool> UpdateCourse(Course course);
        Task<bool> DeleteCourse(int courseId);
    }
}
