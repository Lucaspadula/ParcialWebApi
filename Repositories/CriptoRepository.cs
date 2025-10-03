
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParcialWebApi.Models;
using ParcialWebApi.Models.Dtos;

namespace ParcialWebApi.Repositories
{
  
    public class CriptoRepository : ICriptoRepository
    {
        private readonly CriptoContext _context;
        public CriptoRepository(CriptoContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Criptomoneda>> ObtenerTodosCriptoAsync()
        {
            return await _context.Criptomonedas.Include(c => c.CategoriaNavigation).
                        ToListAsync();
        }



        public async Task<IEnumerable<Criptomoneda>> OptenerCriptoPorCategoriaAsync(string Categoria)
        {
            try
            {
                return await _context.Criptomonedas
                    .Include(c => c.CategoriaNavigation)
                    .Where(c => c.CategoriaNavigation.Nombre.ToUpper() == Categoria.ToLower())
                    .ToListAsync();
            }
            catch (Exception ex) {
                Console.WriteLine($"Error al momento de realizar la consulta {ex}");
                throw;
            }    
            
        }

        public async Task<Criptomoneda?> ObtenerCriptoPorSimboloAsync(string simbolo)
        {
            return await _context.Criptomonedas.
                FirstOrDefaultAsync(c => c.Simbolo == simbolo);
                
        }

        public async Task<bool> ActualizarValor(Criptomoneda simbolo)
        {
            _context.Criptomonedas.Update(simbolo);
            int ActualizarValor = await _context.SaveChangesAsync();
            return ActualizarValor > 0;
        }

        public async Task<bool> BorradoFisico(Criptomoneda cripto)
        {
            _context.Criptomonedas.Remove(cripto);
            int BorradoCripto = await _context.SaveChangesAsync();

            return BorradoCripto > 0;
        }

        public async Task<Criptomoneda> ObtenerCriptoID( int id)
        {
            return await _context.Criptomonedas.FindAsync(id);
        }

    }
}
