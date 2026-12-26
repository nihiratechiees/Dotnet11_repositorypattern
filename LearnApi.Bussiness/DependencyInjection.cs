using LearnApi.Bussiness.Implementation;
using LearnApi.Bussiness.Interface;
using LearnApi.Dataaccess;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnApi.Bussiness
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services)
        {
            services.AddDataAccess();
            services.AddScoped<ICourseService, CourseService>();
            return services;
        }
    }
}
