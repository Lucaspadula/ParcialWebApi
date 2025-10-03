using ParcialWebApi.Models;
using ParcialWebApi.Models.Dtos;

namespace ParcialWebApi.Repositories
{
    public interface ICriptoRepository 
    {
        public  Task<IEnumerable<Criptomoneda>> OptenerCriptoPorCategoriaAsync(string Categoria);
        public  Task<IEnumerable<Criptomoneda>> ObtenerTodosCriptoAsync();
        public Task<Criptomoneda> ObtenerCriptoPorSimboloAsync(string simbolo);
        public Task<bool> ActualizarValor(Criptomoneda simbolo);
        public Task<bool> BorradoFisico(Criptomoneda cripto);

        public Task<Criptomoneda> ObtenerCriptoID(int id);
    }

}
