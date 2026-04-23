using DigitalHubTask.Domain.Constants;
using DigitalHubTask.Domian.Models;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Domian.Models.Courses;
using DigitalHubTask.Domian.Models.Students;
using DigitalHubTask.Presistence.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DigitalHubTask.Presistence.DbInitializer
{
    internal static class DbInitialize
    {
        public static async Task InitializeCourses(ApplicationDbContext context)
        {
            if (await context.Courses.AnyAsync())
                return;

            var courses = new[]
            {
                new Course { Id = Guid.NewGuid(), Code = "CS101", Name = "Introduction to Computer Science", Description = "Fundamentals of programming and computational thinking." },
                new Course { Id = Guid.NewGuid(), Code = "DB201", Name = "Database Design", Description = "Relational databases, SQL, and normalization." },
                new Course { Id = Guid.NewGuid(), Code = "WD301", Name = "Web Development", Description = "Modern web technologies including HTML, CSS, and JavaScript." },
                new Course { Id = Guid.NewGuid(), Code = "AL401", Name = "Algorithms and Data Structures", Description = "Core algorithms, complexity analysis, and data structure design." },
                new Course { Id = Guid.NewGuid(), Code = "SA501", Name = "Software Architecture", Description = "Design patterns, Clean Architecture, and system design." },
            };

            await context.Courses.AddRangeAsync(courses);
            await context.SaveChangesAsync();
        }

        public static async Task InitializeRoles(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in RoleConstants.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task InitializeDefaultUsers(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            var email = configuration["DefaultAccount:Email"];
            var password = configuration["DefaultAccount:Password"];
            var username = configuration["DefaultAccount:Username"];
            var name = configuration["DefaultAccount:Name"];

            if (await userManager.FindByEmailAsync(email!) is not null)
                return;

            var student = new Student
            {
                UserName = username,
                Email = email,
                Name = name!,
            };

            var result = await userManager.CreateAsync(student, password!);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to seed platform admin: {errors}");
            }

            await userManager.AddToRoleAsync(student, RoleConstants.Student);
        }
    }
}
