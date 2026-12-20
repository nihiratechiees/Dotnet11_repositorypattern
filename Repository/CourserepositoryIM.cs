using LearnAPI.Model;

namespace LearnAPI.Repository
{
    public class CourserepositoryIM : ICourseRepository
    {
        private static readonly List<Course> _courses= new List<Course>
        {
            new Course { CourseId = 1, CourseName = "C#", Duration = 30, Fees = 5000 },
            new Course { CourseId = 2, CourseName = "Java", Duration = 45, Fees = 6000 },
            new Course { CourseId = 3, CourseName = "Python", Duration = 25, Fees = 4000 }
        };

        public async Task<int> AddCourse(Course course)
        {
            _courses.Add(course);
            return course.CourseId;
        }

        public async Task<bool> DeleteCourse(int courseId)
        {
            var course = _courses.FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                return false;
            }
            _courses.Remove(course);
            return true;
        }

        public async Task<List<Course>> GetAllCourses()
        {
            return await Task.FromResult(_courses);
        }

        public async Task<Course> GetCourseById(int courseId)
        { 
            return await Task.FromResult(_courses.FirstOrDefault(c => c.CourseId == courseId));
        }

        public async Task<bool> UpdateCourse(Course course)
        {
            var existingCourse = _courses.FirstOrDefault(c => c.CourseId == course.CourseId);
            if (existingCourse == null)
            {
                return false;
            }
            _courses.Remove(existingCourse);
            _courses.Add(course);
            return true;
        }
    }
}
