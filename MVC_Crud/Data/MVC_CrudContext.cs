using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVC_Crud.Models;

namespace MVC_Crud.Data
{
    public class MVC_CrudContext : DbContext
    {
        public MVC_CrudContext (DbContextOptions<MVC_CrudContext> options)
            : base(options)
        {
        }

        public DbSet<MVC_Crud.Models.Employee> Employee { get; set; } = default!;
    }
}
