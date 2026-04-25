namespace ComisionesApp.Services
{
    public class TasaService : ITasaService
    {
        private readonly Dictionary<string, decimal> _tasas = new()
        {
            { "India", 0.05m },
            { "Estados Unidos", 0.08m },
            { "Reino Unido", 0.10m }
        };

        public decimal ObtenerTasa(string pais)
        {
            return _tasas.TryGetValue(pais, out var tasa) ? tasa : 0;
        }

        public IEnumerable<string> ObtenerPaises()
        {
            return _tasas.Keys;
        }

        public decimal CalcularComision(decimal montoVentas, string pais)
        {
            return montoVentas * ObtenerTasa(pais);
        }
    }
}
