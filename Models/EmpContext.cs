using Microsoft.EntityFrameworkCore;

namespace CRUD_WebAPI_Jquery_CodeFirst_EFCore.Models
{
    public class EmpContext : DbContext
    {
        public EmpContext(DbContextOptions s) : base(s) { }

        public DbSet<EmpModel> Employee {get; set;}
    }
}
