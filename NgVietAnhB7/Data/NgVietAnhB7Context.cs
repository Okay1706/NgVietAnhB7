using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NgVietAnhB7.Models;

namespace NgVietAnhB7.Data
{
    public class NgVietAnhB7Context : DbContext
    {
        public NgVietAnhB7Context (DbContextOptions<NgVietAnhB7Context> options)
            : base(options)
        {
        }

        public DbSet<NgVietAnhB7.Models.Category> Category { get; set; } = default!;
        public DbSet<NgVietAnhB7.Models.Product> Product { get; set; } = default!;
    }
}
