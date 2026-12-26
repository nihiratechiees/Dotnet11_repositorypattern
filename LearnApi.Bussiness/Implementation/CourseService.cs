using LearnApi.Bussiness.Interface;
using LearnApi.Common.Model;
using LearnApi.Dataaccess.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnApi.Bussiness.Implementation
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<int> AddCourse(Course course)
        {
            if (string.IsNullOrWhiteSpace(course.CourseName))
            {
                throw new ArgumentException("Course name cannot be empty.");
            }
            if (course.Duration <= 0)
            {
                throw new ArgumentException("Course duration must be greater than zero.");
            }
            return await _courseRepository.AddCourse(course);

        }

        public async Task<bool> DeleteCourse(int courseId)
        {
            return await _courseRepository.DeleteCourse(courseId);
        }

        public async Task<List<Course>> GetAllCourses()
        {
            return await _courseRepository.GetAllCourses();
        }

        public async Task<Course?> GetCourseById(int courseId)
        {
            return await _courseRepository.GetCourseById(courseId);
        }

        public async Task<bool> UpdateCourse(Course course)
        {
            if (string.IsNullOrWhiteSpace(course.CourseName))
            {
                throw new ArgumentException("Course name cannot be empty.");
            }
            if (course.Duration <= 0)
            {
                throw new ArgumentException("Course duration must be greater than zero.");
            }
            return await _courseRepository.UpdateCourse(course);
        }
    }
}
