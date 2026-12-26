using LearnApi.Common.Model;
using LearnApi.Dataaccess.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LearnApi.Dataaccess.Implementation
{
    public class CourseRepository : ICourseRepository
    {
        private readonly string _connectionString;

        public CourseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }

        public async Task<List<Course>> GetAllCourses()
        {
            var courses = new List<Course>();
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "SELECT CourseId, CourseName, Duration, Fees FROM Courses",
                connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                courses.Add(new Course
                {
                    CourseId = reader.GetInt32(0),
                    CourseName = reader.GetString(1),
                    Duration = reader.GetInt32(2),
                    Fees = reader.GetDecimal(3)
                });
            }

            return courses;
        }

        public async Task<Course?> GetCourseById(int courseId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "SELECT CourseId, CourseName, Duration, Fees FROM Courses WHERE CourseId = @CourseId",
                connection);
            command.Parameters.AddWithValue("@CourseId", courseId);
            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new Course
            {
                CourseId = reader.GetInt32(0),
                CourseName = reader.GetString(1),
                Duration = reader.GetInt32(2),
                Fees = reader.GetDecimal(3)
            };
        }

        public async Task<int> AddCourse(Course course)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "INSERT INTO Courses (CourseName, Duration, Fees) VALUES (@CourseName, @Duration, @Fees); SELECT SCOPE_IDENTITY();",
                connection);
            command.Parameters.AddWithValue("@CourseName", course.CourseName);
            command.Parameters.AddWithValue("@Duration", course.Duration);
            command.Parameters.AddWithValue("@Fees", course.Fees);

            var result = await command.ExecuteScalarAsync();
            if (result == null || result == DBNull.Value)
            {
                throw new InvalidOperationException("Could not create course.");
            }

            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateCourse(Course course)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "UPDATE Courses SET CourseName = @CourseName, Duration = @Duration, Fees = @Fees WHERE CourseId = @CourseId",
                connection);
            command.Parameters.AddWithValue("@CourseId", course.CourseId);
            command.Parameters.AddWithValue("@CourseName", course.CourseName);
            command.Parameters.AddWithValue("@Duration", course.Duration);
            command.Parameters.AddWithValue("@Fees", course.Fees);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteCourse(int courseId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "DELETE FROM Courses WHERE CourseId = @CourseId",
                connection);
            command.Parameters.AddWithValue("@CourseId", courseId);

            return await command.ExecuteNonQueryAsync() > 0;
        }
    }
}
