using ParcialWebApi.Models;
using ParcialWebApi.Models.Dtos;
using Microsoft.EntityFrameworkCore;
using ParcialWebApi.Repositories;

namespace ParcialWebApi.Services
{
    public class ServicesCripto : ICritoServicecs
    {
        private readonly ICriptoRepository _criptoRepository;

        public ServicesCripto(ICriptoRepository critoRepository)
        {
            _criptoRepository = critoRepository;
        }

        public async Task<IEnumerable<CriptoDto>> ObtenerTodosCriptoAsync()
        {
            var criptomonedas = await _criptoRepository.ObtenerTodosCriptoAsync();
            return criptomonedas.Select(c => new CriptoDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Simbolo = c.Simbolo,
                ValorActual = c.ValorActual,
                UltimaActualizacion = c.UltimaActualizacion,
                CategoriaNavigation = c.CategoriaNavigation.Nombre,
                Estado = c.Estado
            }).ToList();
        }

        public async Task<IEnumerable<CategoriaCriptoDto>> OptenerCriptoPorCategoriaAsync(string Categoria)
        {
            var hoy = DateTime.UtcNow;
            var criptoCategoria = await _criptoRepository.OptenerCriptoPorCategoriaAsync(Categoria);
            var filtroCripto = criptoCategoria.Where(c => c.UltimaActualizacion >= hoy.AddDays(-1));
            if (criptoCategoria == null)
            {
                throw new Exception($"No se encontraron criptomonedas para la categoria {Categoria}.");
            }
            var criptoCategoriaDto = filtroCripto.Select(c => new CategoriaCriptoDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                UltimaActualizacion = c.UltimaActualizacion,
                CategoriaNavigation = c.CategoriaNavigation.Nombre,
                Estado = c.Estado
            }).ToList();

            return criptoCategoriaDto;
        }

        public async Task<bool> ActualizarValor(string simbolo, double nuevo_valor) { 
            var criptSimbo = await _criptoRepository.ObtenerCriptoPorSimboloAsync(simbolo);
            var hoy = DateTime.UtcNow;
            try
            {
                if (criptSimbo == null)
                {
                    throw new Exception("No se encontraron criptomonedas para actualizar.");
                }
                
                if (criptSimbo.UltimaActualizacion >= hoy.AddDays(-1))
                {
                    throw new Exception("No se puede actualizar por la fecha de actualizacion.");
                }

                criptSimbo.ValorActual = nuevo_valor;
                criptSimbo.UltimaActualizacion = DateTime.UtcNow;

                return await _criptoRepository.ActualizarValor(criptSimbo);
            }
            catch (Exception ex) {
                throw new Exception("Error al proceso de actualizar el valor");
            }
        }

        public async Task<bool> BorradoFisico(int id)
        {
            var criptoAborrar = await _criptoRepository.ObtenerCriptoID(id);

            if (criptoAborrar == null) {
                throw new Exception("No existe la cripto");
            }
            if (criptoAborrar.Estado == "H")
            {
                throw new Exception("No es posible borrar el registro");
            }

            return await _criptoRepository.BorradoFisico(criptoAborrar);

        }
    }
}
