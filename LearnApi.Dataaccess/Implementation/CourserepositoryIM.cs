using LearnApi.Common.Model;
using LearnApi.Dataaccess.Interface;

namespace LearnApi.Dataaccess.Implementation
{
    public class CourserepositoryIM : ICourseRepository
    {
        private static readonly List<Course> Courses = new()
        {
            new Course { CourseId = 1, CourseName = "C#", Duration = 30, Fees = 5000 },
            new Course { CourseId = 2, CourseName = "Java", Duration = 45, Fees = 6000 },
            new Course { CourseId = 3, CourseName = "Python", Duration = 25, Fees = 4000 }
        };

        public Task<List<Course>> GetAllCourses() => Task.FromResult(Courses.ToList());

        public Task<Course?> GetCourseById(int courseId) =>
            Task.FromResult(Courses.FirstOrDefault(course => course.CourseId == courseId));

        public Task<int> AddCourse(Course course)
        {
            Courses.Add(course);
            return Task.FromResult(course.CourseId);
        }

        public Task<bool> UpdateCourse(Course course)
        {
            var index = Courses.FindIndex(existing => existing.CourseId == course.CourseId);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            Courses[index] = course;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteCourse(int courseId)
        {
            var course = Courses.FirstOrDefault(existing => existing.CourseId == courseId);
            return Task.FromResult(course != null && Courses.Remove(course));
        }
    }
}
