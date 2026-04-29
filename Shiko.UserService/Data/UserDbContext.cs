using Microsoft.EntityFrameworkCore;
using Shiko.UserService.Models;

namespace Shiko.UserService.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } 
    }
}