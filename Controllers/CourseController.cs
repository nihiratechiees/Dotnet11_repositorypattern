using LearnApi.Bussiness.Interface;
using LearnApi.Common.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LearnAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await _courseService.GetAllCourses();
            return Ok(courses);
        }

        [HttpGet("{courseId}")]
        public async Task<IActionResult> GetCourseById(int courseId)
        {
            var course = await _courseService.GetCourseById(courseId);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpPost]
        public async Task<IActionResult> AddCourse([FromBody] Course course)
        {
            var courseId = await _courseService.AddCourse(course);
            return CreatedAtAction(nameof(GetCourseById), new { courseId }, course);
        }

        [HttpPut("{courseId}")] 
        public async Task<IActionResult> UpdateCourse(int courseId, [FromBody] Course course)
        {
            course.CourseId = courseId;
            var updated = await _courseService.UpdateCourse(course);
            if (!updated)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpDelete("{courseId}")]
        public async Task<IActionResult> DeleteCourse(int courseId)
        {
            var deleted = await _courseService.DeleteCourse(courseId);
            if (!deleted)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
