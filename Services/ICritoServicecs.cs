using ParcialWebApi.Models;
using ParcialWebApi.Models.Dtos;

namespace ParcialWebApi.Services
{
    public interface ICritoServicecs 
    {
        public  Task<IEnumerable<CategoriaCriptoDto>> OptenerCriptoPorCategoriaAsync(string Categoria);
        public  Task<IEnumerable<CriptoDto>> ObtenerTodosCriptoAsync();
        public Task<bool> ActualizarValor(String simbolo, double nuevo_valor);
        public Task<bool> BorradoFisico(int id);
    }
}
