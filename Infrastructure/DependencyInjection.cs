using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server=.\\SQLEXPRESS; Database=CleanArchitectureDb; Trusted_Connection=true; TrustServerCertificate=true; MultipleActiveResultSets=true;");
            });

            services.AddScoped<IEmployeeRepoitory, EmployeeRepository>();

            return services;
        }
    }
}
