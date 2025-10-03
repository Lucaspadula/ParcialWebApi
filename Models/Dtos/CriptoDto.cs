namespace ParcialWebApi.Models.Dtos
{
    public class CriptoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Simbolo { get; set; } 
        public double ValorActual { get; set; }
        public DateTime UltimaActualizacion { get; set; }
        public string CategoriaNavigation { get; set; }
        public string Estado { get; set; }  
    }

    public class CategoriaCriptoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime UltimaActualizacion { get; set; }
        public string CategoriaNavigation { get; set; }
        public string Estado { get; set; }
    }

    public class ActualizarValorDto
    {
        public string Simbolo { get; set; }
        public double NuevoValor { get; set; }
    }
}
