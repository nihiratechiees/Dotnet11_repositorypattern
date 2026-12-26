using LearnApi.Dataaccess.Implementation;
using LearnApi.Dataaccess.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace LearnApi.Dataaccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services)
        {
            services.AddScoped<ICourseRepository, CourserepositoryIM>();
            return services;
        }
    }
}
