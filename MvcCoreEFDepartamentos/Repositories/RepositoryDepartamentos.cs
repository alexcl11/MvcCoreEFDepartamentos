using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using MvcCoreEFDepartamentos.Data;
using MvcCoreEFDepartamentos.Models;

namespace MvcCoreEFDepartamentos.Repositories
{
    public class RepositoryDepartamentos
    {
        private DepartamentosContext context;

        public RepositoryDepartamentos(DepartamentosContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            var consulta = from datos in this.context.Departamentos
                           select datos;
            return consulta.ToList();
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            var consulta = from datos in this.context.Departamentos
                           where datos.IDDepartamento == id
                           select datos;
            if (consulta.Count() == 0)
            {
                return null;
            }
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task CreateDepartamentoAsync
            (int id, string nombre, string localidad)
        {
            Departamento d = new Departamento();
            d.IDDepartamento = id;
            d.Nombre = nombre;
            d.Localidad = localidad;

            await this.context.Departamentos.AddAsync(d);
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteDepartamentoAsync(int id)
        {

            Departamento departamento = await this.FindDepartamentoAsync(id);

            this.context.Remove(departamento);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDepartamentoAsync
            (int id, string nombre, string localidad)
        {
            Departamento departamento = await this.FindDepartamentoAsync(id);
            departamento.Nombre = nombre;
            departamento.Localidad = localidad;
            await this.context.SaveChangesAsync();
        }
    }
}
