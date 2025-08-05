using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace TaskManagementApi2.Models.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<TaskItem> TaskItems { get; set; }

    }
}

