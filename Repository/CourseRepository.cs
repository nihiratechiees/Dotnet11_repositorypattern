using LearnAPI.Model;
using Microsoft.Data.SqlClient;

namespace LearnAPI.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly string _connectionString;

        public CourseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public async Task<List<Course>> GetAllCourses()
        {
            var courselist = new List<Course>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "SELECT CourseId, CourseName, Duration, Fees FROM Courses";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var course = new Course
                            {
                                CourseId = reader.GetInt32(0),
                                CourseName = reader.GetString(1),
                                Duration = reader.GetInt32(2),
                                Fees = reader.GetDecimal(3)
                            };
                            courselist.Add(course);
                        }
                    }
                }
            }
            return courselist;
        }

       public async Task<int> AddCourse(Course course)
        {
            int couirseId = 0;
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "INSERT INTO Courses (CourseName, Duration, Fees) VALUES (@CourseName, @Duration, @Fees); SELECT SCOPE_IDENTITY();";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@Duration", course.Duration);
                    command.Parameters.AddWithValue("@Fees", course.Fees);
                    var result = await command.ExecuteScalarAsync();
                    if (result != null && int.TryParse(result.ToString(), out int newCourseId))
                    {
                        couirseId = newCourseId;
                    }
                }
            }
            return couirseId;
        }

        public async Task<bool> DeleteCourse(int courseId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "DELETE FROM Courses WHERE CourseId = @CourseId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", courseId);
                    var rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

       public async Task<Course> GetCourseById(int courseId)
        {
            var course = new Course();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "SELECT CourseId, CourseName, Duration, Fees FROM Courses WHERE CourseId = @CourseId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", courseId);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            course.CourseId = reader.GetInt32(0);
                            course.CourseName = reader.GetString(1);
                            course.Duration = reader.GetInt32(2);
                            course.Fees = reader.GetDecimal(3);
                        }
                    }
                }
            }
            return course;
        }

       public async Task<bool> UpdateCourse(Course course)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "UPDATE Courses SET CourseName = @CourseName, Duration = @Duration, Fees = @Fees WHERE CourseId = @CourseId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", course.CourseId);
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@Duration", course.Duration);
                    command.Parameters.AddWithValue("@Fees", course.Fees);
                    var rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
