using Microsoft.EntityFrameworkCore;
using MvcCoreEFDepartamentos.Models;

namespace MvcCoreEFDepartamentos.Data
{
    public class DepartamentosContext: DbContext
    {
        public DepartamentosContext(
            DbContextOptions<DepartamentosContext> options
            ):base(options) {}
        public DbSet<Departamento> Departamentos { get; set; }
    }
}
