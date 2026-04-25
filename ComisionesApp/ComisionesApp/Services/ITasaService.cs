namespace ComisionesApp.Services
{
    public interface ITasaService
    {
        decimal ObtenerTasa(string pais);
        IEnumerable<string> ObtenerPaises();
        decimal CalcularComision(decimal montoVentas, string pais);
    }
}
